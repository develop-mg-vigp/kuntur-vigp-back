using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Firma electrónica de la cotización VIGP (Api/QuotationManager/InsFirmaElectronicaVIGP): registra a los firmantes y
    /// el "file del cliente" en el proveedor de firma (TOC / davicloud) e inicia el proceso; el proveedor envía los correos
    /// de firma a cada firmante.
    /// </summary>
    /// <remarks>
    /// Origen: shared-kuntur-backend. QuotationController.InsFirmaElectronicaVIGP (logs de inicio/fin) →
    /// QuotationCORE.InsFirmaElectronicaVIGP → QuotationDA.InsFirmaElectronicaVIGP + GetFileConVIGP (todo el flujo estaba en el
    /// DA). Aquí el flujo y la lectura del NAS quedan en el CORE, los SPs en <see cref="VigpSignatureDA"/> /
    /// <see cref="VigpDocumentDA"/> (estado de firma) / <see cref="VigpWorkflowDA"/> (listo para emitir) y las llamadas
    /// HTTP en <see cref="VigpSignatureProviderClient"/>.
    /// <para>
    /// Flujo: conectividad → estado de firma 1 (incompleta) → token → firmantes (SP_SEL_INTERMED_VIGP) → registro de cada
    /// firmante → lectura del file del cliente en el NAS → registro del documento (TOC estado 1) → inicio del proceso de firma
    /// (TOC estado 2) → SP_VALIDAR_LISTO_PARA_EMITIR. Cualquier error marca el documento TOC en estado 4.
    /// </para>
    /// Paridad: mismos mensajes, códigos y rarezas del legado (comentadas donde aplica). Los pasos se registran en
    /// MONITORPKG con los mismos textos ("00-...", "01-...", ...) para que soporte pueda seguirlos igual que antes.
    /// Este endpoint no envía correos propios (los envía el proveedor) y no hay ramas de otros productos que quitar:
    /// en el legado ya era exclusivo de VIGP.
    /// </remarks>
    public class VigpSignatureCORE
    {
        private const string ApiName = "InsFirmaElectronicaVIGP";

        private readonly VigpSignatureDA _signatureDA;
        private readonly VigpDocumentDA _documentDA;
        private readonly VigpWorkflowDA _workflowDA;
        private readonly VigpSignatureProviderClient _provider;

        public VigpSignatureCORE(VigpSignatureDA signatureDA, VigpDocumentDA documentDA, VigpWorkflowDA workflowDA,
            VigpSignatureProviderClient provider)
        {
            _signatureDA = signatureDA;
            _documentDA = documentDA;
            _workflowDA = workflowDA;
            _provider = provider;
        }

        /// <summary>Envía la cotización a firma electrónica. P_NCODE 0 = enviada; 1 = error (detalle en P_SMESSAGE).</summary>
        /// <remarks>
        /// SPs (VISUALTIME7): PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS, SP_SEL_INTERMED_VIGP,
        /// SP_UPD_DOCUMENTO_TOC_VIGP, SP_VALIDAR_LISTO_PARA_EMITIR; MONITORPKG (log).
        /// </remarks>
        public async Task<FirmaElectronicaVIGPVM> InsFirmaElectronicaVIGP(FirmaElectronicaVIGPBM data)
        {
            // Logs que el legado hacía en el controlador.
            LogControl.save("InsFirmaElectronicaVIGP_CONTROLLER", "Inicio procesamiento: " + JsonHelper.Serialize(data), "1");
            var result = await ProcessSignature(data);
            LogControl.save("InsFirmaElectronicaVIGP_CONTROLLER", "Fin procesamiento - Resultado: " + JsonHelper.Serialize(result), "1");
            return result;
        }

        private async Task<FirmaElectronicaVIGPVM> ProcessSignature(FirmaElectronicaVIGPBM data)
        {
            var response = new FirmaElectronicaVIGPVM();
            var apiCodeId = _signatureDA.GetApiCode();

            // Paridad: en el legado cada log hacía long.Parse(data.P_NID_COT); con una cotización nula o no numérica el
            // primer log lanzaba, el del catch volvía a lanzar y la respuesta era 500. Aquí lanza aquí mismo (también 500).
            long entityId = long.Parse(data.P_NID_COT);
            var mon = new MonitorLog(_signatureDA, entityId, apiCodeId);

            try
            {
                mon.Info("00-Inicio de firma electronica.", "");
                mon.Info($"01-CONFIGURACION DE LOG VIGP: {VigpSignatureProviderClient.DescribeConfig()}", "");

                _provider.Initialize();
                mon.Info("02-DATA BUILDERS", "Se iniciaron correctamente...");
                mon.Info("03-URL Iniciar Proceso Firma", $"{_provider.StartSigningProcessUri}");

                /* VERIFICAR CONEXIÓN */
                mon.Info("04-HTTP_REQUEST_CONECTIVIDAD", $"URL: {_provider.ConnectivityUri}\nHeaders: {_provider.DescribeRequestHeaders()}");
                var connection = await _provider.CheckConnectivityAsync();
                mon.Info("05-HTTP_RESPONSE_CONECTIVIDAD", $"Status: {connection.StatusCode}\nResponse: {connection.Body}");

                var resConnection = VigpSignatureProviderClient.Deserialize<VerificarConectividadVIGPVM>(connection.Body);

                if (resConnection.error == false)
                {
                    UpdateSignatureStatusIncomplete(data, mon);

                    /* GENERAR TOKEN */
                    mon.Info("07-GENERAR TOKEN", $"Cotizacion: {data.P_NID_COT},  URL: {_provider.TokenUri}\nHeaders: {_provider.DescribeRequestHeaders()}");
                    var token = await _provider.RequestTokenAsync();
                    var resToken = VigpSignatureProviderClient.Deserialize<GenerarTokenVIGPVM>(token.Body);

                    // Diferencia: el token va enmascarado en los logs (el legado lo registraba completo).
                    string tokenBodyLog = resToken != null && !string.IsNullOrEmpty(resToken.access_token)
                        ? token.Body.Replace(resToken.access_token, VigpSignatureProviderClient.Mask(resToken.access_token))
                        : token.Body;
                    mon.Info("08-RESPONSE TOKEN", $"Cotizacion: {data.P_NID_COT}, Status: {token.StatusCode}\nResponse: {tokenBodyLog}");
                    // Paridad: ToString() del objeto (el nombre del tipo, como en el legado); si el body vino vacío lanza.
                    mon.Info("09-TOKEN PARSEADO", $"Token: {resToken.ToString()}");

                    if (resToken.error == false)
                    {
                        mon.Info("10-DEBUG ACCESS TOKEN", $"access_token: {VigpSignatureProviderClient.Mask(resToken.access_token)}");
                        _provider.UseBearerToken(resToken.access_token);

                        /* REGISTRO DE FIRMANTES */
                        var resContAsegFir = _signatureDA.GetIntermedsFirmasVIGP(data.P_NID_COT, data.P_IS_BOSS);
                        mon.Info("11-INTERMEDIARIOS FIRMANTES", $"Intermediarios: {JsonHelper.Serialize(resContAsegFir)}");

                        if (resContAsegFir.P_NCODE == 0)
                        {
                            int can = resContAsegFir.C_TABLE.Count;
                            mon.Info("12-FIRMANTES ENCONTRADOS", $"{can} Firmantes encontrados.");

                            if (can > 0)
                            {
                                var earlyReturn = await RegisterSignersAndStart(data, resContAsegFir.C_TABLE, mon, response, resToken.access_token);
                                if (earlyReturn) return response;
                            }
                            else
                            {
                                mon.Error("ERROR-FIRMANTES ENCONTRADOS", $"Firmantes encontrados: {can}");
                                MarkTocError(data, mon, "POR ERROR DE FIRMANTES ENCONTRADOS");
                                response.P_NCODE = 1;
                                response.P_SMESSAGE = "No se encontraron registros en la cotización.";
                            }
                        }
                        else
                        {
                            mon.Error("ERROR-OBTENER INTERMEDIARIOS FIRMANTES", $"Error: {resContAsegFir.P_SMESSAGE}");
                            MarkTocError(data, mon, "POR ERROR DE OBTENER INTERMEDIARIOS FIRMANTES");
                            response.P_NCODE = 1;
                            response.P_SMESSAGE = resContAsegFir.P_SMESSAGE;
                        }
                    }
                    else
                    {
                        mon.Error("ERROR OBTENER TOKEN DE TOC", $"Respuesta: {tokenBodyLog}");
                        MarkTocError(data, mon, "POR ERROR DE OBTENER TOKEN DE TOC");
                        response.P_NCODE = 1;
                        response.P_SMESSAGE = resToken.message;
                    }
                }
                else
                {
                    mon.Error("ERROR-CONEXION CON TOC", $"Respuesta de conexion: {connection.Body}");
                    MarkTocError(data, mon, "POR ERROR DE CONEXION CON TOC");
                    response.P_NCODE = 1;
                    response.P_SMESSAGE = resConnection.message;
                }
            }
            catch (Exception ex)
            {
                mon.Error("ERROR-PROCESO DE FIRMA ELECTRONICA", $"Error-exception: {ex.Message}");
                MarkTocError(data, mon, "POR ERROR DE PROCESO DE FIRMA ELECTRONICA");
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.Message;
            }

            return response;
        }

        /// <summary>
        /// Valida los tipos de firmante, registra cada uno en el proveedor, registra el documento e inicia el proceso de firma.
        /// Devuelve true cuando el legado hacía "return" en medio del flujo (sin marcar el TOC en error).
        /// </summary>
        private async Task<bool> RegisterSignersAndStart(FirmaElectronicaVIGPBM data, List<DatosFirmanteVIGPVM.DatosFirmanteVIGP> signers,
            MonitorLog mon, FirmaElectronicaVIGPVM response, string accessToken)
        {
            int can = signers.Count;
            bool asg = false;

            // Verificar qué tipos de firmantes tenemos
            bool hasTipoM = false; // Asesor
            bool hasTipoS = false; // Supervisor
            bool hasTipoC = false; // Contratante
            bool hasTipoA = false; // Asegurado

            for (int j = 0; j < can; j++)
            {
                var s = signers[j];
                string tipoFirmante = s.FIRMATIPO;
                string tipoFirmanteDesc = "NA";

                if (tipoFirmante == "A") tipoFirmanteDesc = "ASEGURADO";
                if (tipoFirmante == "M") tipoFirmanteDesc = "ASESOR";
                if (tipoFirmante == "S") tipoFirmanteDesc = "SUPERVISOR";
                if (tipoFirmante == "C") tipoFirmanteDesc = "CONTRATANTE";

                mon.Info($"13.{j + 1} - FIRMANTE {tipoFirmanteDesc}",
                    $"Firmante {j + 1}: Tipo={tipoFirmante}, TipoDocumento={s.TIPODOCUMENTO}, NumeroDocumento={s.NUMERODOCUMENTO}, " +
                    $"Nombres={s.NOMBRES}, Apellidos={s.APELLIDOS}, Correo={s.CORREO}, Celular={s.CELULAR}, Direccion={s.DIRECCION}, " +
                    $"Sexo={s.SEXO}, Nacionalidad={s.NACIONALIDAD}, Departamento={s.DEPARTAMENTO}, Provincia={s.PROVINCIA}, Distrito={s.DISTRITO}");

                if (tipoFirmante == "A")
                {
                    asg = true;
                    hasTipoA = true;
                }
                if (tipoFirmante == "M") hasTipoM = true;
                if (tipoFirmante == "S") hasTipoS = true;
                if (tipoFirmante == "C") hasTipoC = true;
            }

            var firmantesFaltantes = new List<string>();
            if (!hasTipoM) firmantesFaltantes.Add("Asesor (M)");
            if (!hasTipoS) firmantesFaltantes.Add("Supervisor (S)");
            if (!hasTipoC) firmantesFaltantes.Add("Contratante (C)");
            if (asg && !hasTipoA) firmantesFaltantes.Add("Asegurado (A)"); // Paridad: nunca se cumple (asg ⇔ hasTipoA)

            if (firmantesFaltantes.Count > 0)
            {
                mon.Error("ERROR FIRMANTES INCOMPLETOS", "No se encontraron los siguientes firmantes: " + string.Join(", ", firmantesFaltantes));
                // Paridad: "Cotizacion" pegado al mensaje, sin espacio. Sale sin marcar el TOC en error.
                response.P_NCODE = 1;
                response.P_SMESSAGE = "Cotizacion" + "No se encontraron todos los firmantes requeridos: " + string.Join(", ", firmantesFaltantes);
                return true;
            }

            // Paridad: el legado espera 4 s antes de registrar a los firmantes (pausa pedida por el proveedor tras el token).
            await Task.Delay(4000);

            var sendIniciarProcesoFirma = new IniciarProcesoFirmaVIGPBM { firmantes = new IniciarProcesoFirmaVIGPBM.Firmantes() };
            var sendIniciarProcesoFirmaAlt = new IniciarProcesoFirmaAltVIGPBM { firmantes = new IniciarProcesoFirmaAltVIGPBM.Firmantes() };
            string tipoFirma = ELog.obtainConfig("tipoFirmaVIGP");

            mon.Info("14-PREPARANDO FIRMANTES", $"Preparando datos de {can} Firmantes.");

            for (int i = 0; i < can; i++)
            {
                var s = signers[i];
                var sendRegistroFirmante = new RegistroFirmanteVIGPBM
                {
                    nacionalidad = s.NACIONALIDAD,
                    tipodocumento = s.TIPODOCUMENTO,
                    numerodocumento = s.NUMERODOCUMENTO,
                    nombre = s.NOMBRES,
                    apellidos = s.APELLIDOS,
                    correo = s.CORREO,
                    celular = s.CELULAR,
                    direccion = s.DIRECCION,
                    genero = s.SEXO,
                    departamento = s.DEPARTAMENTO,
                    provincia = s.PROVINCIA,
                    distrito = s.DISTRITO
                };

                // Paridad: el número del log es {can + 1} (no {i + 1}), como en el legado.
                mon.Info($"15.{can + 1} - DATOS DEL FIRMANTE {can + 1} - {s.FIRMATIPO}", $"Payload Firmante: {VigpSignatureProviderClient.ToJson(sendRegistroFirmante)}");
                var registro = await _provider.RegisterSignerAsync(sendRegistroFirmante);
                mon.Info($"15.{can + 1} - RESPONSE FIRMANTE", $"Status: {registro.StatusCode} || Response: {registro.Body}");

                var resRegistroFirmante = VigpSignatureProviderClient.Deserialize<RegistroFirmanteVIGPVM>(registro.Body);

                if (resRegistroFirmante.error == false)
                {
                    if (asg == true)
                    {
                        // Con asegurado: firmante1 = M (asesor), 2 = S (supervisor), 3 = A (asegurado), 4 = C (contratante).
                        var firmante = new IniciarProcesoFirmaVIGPBM.Firmantes.Firmante
                        {
                            idfirmante = resRegistroFirmante.idfirmante,
                            tipofirma = tipoFirma,
                            firmatipo = s.FIRMATIPO
                        };
                        if (s.FIRMATIPO == "M") sendIniciarProcesoFirma.firmantes.firmante1 = firmante;
                        if (s.FIRMATIPO == "S") sendIniciarProcesoFirma.firmantes.firmante2 = firmante;
                        if (s.FIRMATIPO == "A") sendIniciarProcesoFirma.firmantes.firmante3 = firmante;
                        if (s.FIRMATIPO == "C") sendIniciarProcesoFirma.firmantes.firmante4 = firmante;

                        mon.Info($"15.{can + 1} - FIRMANTES - ASEG = TRUE (TIPO = {s.FIRMATIPO})",
                            $"DATA: {VigpSignatureProviderClient.ToJson(sendIniciarProcesoFirma.firmantes)}");
                    }
                    else
                    {
                        // Sin asegurado: firmante1 = M (asesor), 2 = S (supervisor), 3 = C (contratante).
                        var firmante = new IniciarProcesoFirmaAltVIGPBM.Firmantes.Firmante
                        {
                            idfirmante = resRegistroFirmante.idfirmante,
                            tipofirma = tipoFirma,
                            firmatipo = s.FIRMATIPO
                        };
                        if (s.FIRMATIPO == "M") sendIniciarProcesoFirmaAlt.firmantes.firmante1 = firmante;
                        if (s.FIRMATIPO == "S") sendIniciarProcesoFirmaAlt.firmantes.firmante2 = firmante;
                        if (s.FIRMATIPO == "C") sendIniciarProcesoFirmaAlt.firmantes.firmante3 = firmante;

                        mon.Info($"15.{can + 1} - FIRMANTES - ASEG = FALSE (TIPO = {s.FIRMATIPO})",
                            $"DATA: {VigpSignatureProviderClient.ToJson(sendIniciarProcesoFirmaAlt.firmantes)}");
                    }
                }
                else
                {
                    response.P_NCODE = 1;
                    response.P_SMESSAGE = resRegistroFirmante.message;
                    mon.Error("ERROR - ENVIO FIRMANTE", $"Error de firma: {resRegistroFirmante.message}");
                    // Paridad: el legado solo sale del bucle; el flujo SIGUE (registra el documento en el proveedor y marca el
                    // TOC en 1) y luego responde "No se han inicializado todos los firmantes requeridos" al ver el firmante vacío.
                    break;
                }
            }

            // Paridad: Dictionary.Add lanza si dos firmantes tienen el mismo tipo (o dos tipos desconocidos → clave ""):
            // la excepción llega al catch general y marca el TOC en error, como en el legado.
            var correosResumen = new Dictionary<string, string>();
            for (int i = 0; i < can; i++)
            {
                string nombreTipo = "";
                switch (signers[i].FIRMATIPO)
                {
                    case "C": nombreTipo = "Contratante"; break;
                    case "A": nombreTipo = "Asegurado"; break;
                    case "M": nombreTipo = "Asesor"; break;
                    case "S": nombreTipo = "Supervisor"; break;
                }
                correosResumen.Add(nombreTipo, signers[i].CORREO);
            }
            mon.Info("16-RESUMEN DE CORREOS A ENVIAR", $"Correos: {JsonHelper.Serialize(correosResumen)}");

            /* REGISTRO DE DOCUMENTO */
            var resFileCon = GetFileConVIGP(data.P_NID_COT, mon);
            mon.Info("16.1-OBTENER FILE CON VIGP", $" CODE: {resFileCon.P_NCODE} | MESSAGE: {resFileCon.P_SMESSAGE} ");

            if (resFileCon.P_NCODE != 0)
            {
                // El log del legado incluía el JSON completo (con el PDF en base64); aquí se omite el contenido.
                mon.Error("ERROR - OBTENER FILE VIGP", $"Error: {JsonHelper.Serialize(new { resFileCon.P_NCODE, resFileCon.P_SMESSAGE })}", "GetFileConVIGP");
                MarkTocError(data, mon, "POR ERROR DE OBTENER FILE VIGP");
                response.P_NCODE = 1;
                response.P_SMESSAGE = resFileCon.P_SMESSAGE;
                return false;
            }

            // Paridad: si documentsNumbVIGP no tiene un "6", GetFileConVIGP devuelve P_NCODE 0 sin P_FILE y aquí lanza
            // NullReferenceException (catch general → TOC en error), igual que el legado.
            var sendRegistroDocumento = new RegistroDocumentoVIGPBM
            {
                documentotipo = resFileCon.P_FILE.DOCUMENTOTIPO,
                documentocreadorfirmacorreo = resFileCon.P_FILE.DOCUMENTOCREADORFIRMACORREO,
                documentodescripcion = resFileCon.P_FILE.DOCUMENTODESCRIPCION,
                documentonombre = resFileCon.P_FILE.DOCUMENTONOMBRE,
                documentonumcotizacion = resFileCon.P_FILE.DOCUMENTONUMCOTIZACION,
                documentoproducto = resFileCon.P_FILE.DOCUMENTOPRODUCTO,
                documentocontent = resFileCon.P_FILE.DOCUMENTOCONTENT
            };

            mon.Info("17-HTTP REGISTRO DOCUMENTO - PAYLOAD", $"documentocreadorfirmacorreo: {sendRegistroDocumento.documentocreadorfirmacorreo}");
            var documento = await _provider.RegisterDocumentAsync(sendRegistroDocumento);
            mon.Info("18-HTTP REGISTRO DOCUMENTO - RESPONSE", $"{documento.StatusCode}\nResponse: {documento.Body}");

            var resRegistroDocumento = VigpSignatureProviderClient.Deserialize<RegistroDocumentoVIGPVM>(documento.Body);

            if (resRegistroDocumento.error != false)
            {
                mon.Error("ERROR REGISTRO DOCUMENTO EN TOC", $"Error: {documento.Body}");
                MarkTocError(data, mon, "POR ERROR DE ENVIO A TOC");
                response.P_NCODE = 1;
                response.P_SMESSAGE = resRegistroDocumento.message;
                return false;
            }

            try
            {
                _signatureDA.UpdateDocumentoTocStatus(new UpdateDocumentoTocBM
                {
                    P_NID_COTIZACION = Convert.ToInt32(data.P_NID_COT),
                    P_NIDDOCUMENTO_TOC = resRegistroDocumento.iddocumento,
                    P_NSTATE_DOC_TOC = 1 // 1 = Registrado
                });
                mon.Info("19-STATUS TOC - UPDATE", $"ID: {resRegistroDocumento.iddocumento}, Estado: 1");
            }
            catch (Exception ex)
            {
                mon.Error("ERROR STATUS TOC - UPDATE", $"Error: {ex.Message}");
            }

            /* INICIAR PROCESO DE FIRMA */
            VigpSignatureProviderResponse inicio;
            if (asg == true)
            {
                mon.Info("20-DEBUG FIRMANTES ASEG = TRUE", $"Firmantes: {VigpSignatureProviderClient.ToJson(sendIniciarProcesoFirma.firmantes)}");

                var f = sendIniciarProcesoFirma.firmantes;
                if (f.firmante1 == null || f.firmante2 == null || f.firmante3 == null || f.firmante4 == null)
                {
                    response.P_NCODE = 1;
                    response.P_SMESSAGE = "No se han inicializado todos los firmantes requeridos";
                    mon.Error("DEBUG FIRMANTES ASEG = TRUE", "No se han iniciado todos los firmantes requeridos para el flujo con asegurado");
                    return true;
                }

                // Paridad: el log del payload sale antes de asignar iddocumento (va con "iddocumento": null).
                mon.Info("21-INICIANDO ENVIO FIRMA - PAYLOAD",
                    $"URL: {_provider.StartSigningProcessUri} || Payload: {VigpSignatureProviderClient.ToJson(sendIniciarProcesoFirma)} || Token: {VigpSignatureProviderClient.Mask(accessToken)}");
                sendIniciarProcesoFirma.iddocumento = resRegistroDocumento.iddocumento;
                inicio = await _provider.StartSigningProcessAsync(sendIniciarProcesoFirma);
            }
            else
            {
                mon.Info("20-DEBUG FIRMANTES ASEG = FALSE", $"Firmantes:  {VigpSignatureProviderClient.ToJson(sendIniciarProcesoFirmaAlt.firmantes)}");

                var f = sendIniciarProcesoFirmaAlt.firmantes;
                if (f.firmante1 == null || f.firmante2 == null || f.firmante3 == null)
                {
                    response.P_NCODE = 1;
                    response.P_SMESSAGE = "No se han inicializado todos los firmantes requeridos";
                    mon.Error("DEBUG FIRMANTES ASEG = FALSE", "No se han iniciado todos los firmantes requeridos para el flujo sin asegurado");
                    return true;
                }

                mon.Info("21-INICIANDO ENVIO FIRMA - PAYLOAD",
                    $"URL: {_provider.StartSigningProcessUri} || Payload: {VigpSignatureProviderClient.ToJson(sendIniciarProcesoFirmaAlt)} || Token: {VigpSignatureProviderClient.Mask(accessToken)}");
                sendIniciarProcesoFirmaAlt.iddocumento = resRegistroDocumento.iddocumento;
                inicio = await _provider.StartSigningProcessAsync(sendIniciarProcesoFirmaAlt);
            }

            mon.Info("22-INICIANDO ENVIO FIRMA - RESPONSE", $"Respuesta iniciar Firma: Status: {inicio.StatusCode} || Headers: {inicio.Headers}");
            if (inicio.SetCookies != null)
            {
                mon.Info("23-SET COOKIES", $"Cookies: {string.Join(", ", inicio.SetCookies)}");
            }

            var resIniciarProcesoFirma = VigpSignatureProviderClient.Deserialize<IniciarProcesoFirmaVIGPVM>(inicio.Body);
            mon.Info("24-INICIANDO ENVIO FIRMA - RESPONSE PARSE", $"Respuesta de iniciar proceso de firma: {inicio.Body}");

            if (resIniciarProcesoFirma.error == true)
            {
                // Paridad: aquí el legado NO marca el TOC en error (queda en 1 = registrado).
                mon.Error("ERROR INICIANDO ENVIO FIRMA", $"Error: {resIniciarProcesoFirma.message}");
                response.P_NCODE = 1;
                response.P_SMESSAGE = resIniciarProcesoFirma.message;
                return false;
            }

            try
            {
                var updateStateData = new UpdateDocumentoTocBM
                {
                    P_NID_COTIZACION = Convert.ToInt32(data.P_NID_COT),
                    P_NSTATE_DOC_TOC = 2, // 2 = En Proceso Firma
                    P_NADD_INTENTO = 1
                };
                _signatureDA.UpdateDocumentoTocStatus(updateStateData);
                mon.Info("25-STATUS TOC ACTUALIZADO", $"Datos de actualizacion estado TOC: {JsonHelper.Serialize(updateStateData)}");
            }
            catch (Exception ex)
            {
                mon.Error("ERROR STATUS TOC ACTUALIZADO", $"Error-exception: {ex.Message}");
            }

            // Verificar si la cotización está lista para emitir
            try
            {
                var validationResult = _workflowDA.ValidarListoParaEmitir(new ListoParaEmitirBM
                {
                    P_NID_COTIZACION = Convert.ToInt32(data.P_NID_COT)
                });
                mon.Info("26-VALIDACION LISTO PARA EMITIR", $"Respuesta de validacion: {JsonHelper.Serialize(validationResult)}");
            }
            catch (Exception ex)
            {
                mon.Error("ERROR VALIDACION LISTO PARA EMITIR", $"Error-exception: {ex.Message}");
            }

            return false;
        }

        /// <summary>Marca la firma de la cotización como incompleta (estado 1) al iniciar el proceso. Los errores no detienen el flujo.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS (vía VigpDocumentDA).</remarks>
        private void UpdateSignatureStatusIncomplete(FirmaElectronicaVIGPBM data, MonitorLog mon)
        {
            try
            {
                var updateResult = _documentDA.UpdateSignatureStatus(new SignatureStatusBM
                {
                    P_NID_COTIZACION = Convert.ToInt32(data.P_NID_COT),
                    P_NSTATE_SIGN = 1, // 1 = Incompleta
                });

                if (updateResult.ErrorCode != 0)
                    mon.Error("ERROR ACTUALIZAR ESTADO DE FIRMA", $"Error: {updateResult.MessageError}");
                else
                    mon.Info("06-ACTUALIZAR ESTADO DE FIRMA", "Actualizado correctamente...");
            }
            catch (Exception ex)
            {
                mon.Error("ERROR ACTUALIZAR ESTADO DE FIRMA", $"Error-catch: {ex.Message}");
            }
        }

        /// <summary>Marca el documento TOC en error (estado 4). Nunca lanza (el legado envolvía cada llamada en try/catch).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_DOCUMENTO_TOC_VIGP.</remarks>
        private void MarkTocError(FirmaElectronicaVIGPBM data, MonitorLog mon, string reason)
        {
            try
            {
                var updateErrorData = new UpdateDocumentoTocBM
                {
                    P_NID_COTIZACION = Convert.ToInt32(data.P_NID_COT),
                    P_NSTATE_DOC_TOC = 4 // 4 = Error
                };
                var resp = _signatureDA.UpdateDocumentoTocStatus(updateErrorData);

                mon.Info($"ACTUALIZAR ESTADO TOC - {reason}",
                    $"Payload-updateErrorData: {JsonHelper.Serialize(updateErrorData)}" +
                    $"\nRespuesta de actualizacion-respUpdateDocTocErr: {JsonHelper.Serialize(resp)}");
            }
            catch (Exception ex)
            {
                mon.Error($"ERROR - ACTUALIZAR ESTADO TOC - {reason}", $"Error-exception: {ex.Message}");
            }
        }

        /// <summary>
        /// Lee el "file del cliente" (documento con número 6 en documentsNumbVIGP) de
        /// {pathRutaDocumentosVIGP}{cotización}\{documento}\ y lo devuelve en base64 con los datos fijos del proveedor
        /// (documentotipoVIGP, documentocreadorfirmacorreoVIGP, documentoproductoVIGP).
        /// </summary>
        /// <remarks>
        /// Origen: QuotationDA.GetFileConVIGP del legado. Solo lectura del NAS.
        /// NAS: como el legado, no abre conexión (NetworkConnectionManager): depende de la identidad del proceso o de una
        /// conexión ya abierta (igual que Read/SaveDocumentsVIGP en VigpDocumentCORE).
        /// Paridad: carpeta inexistente → P_NCODE 1 "No existe el file del cliente."; carpeta vacía → P_NCODE 1 con el mensaje de
        /// la excepción (índice fuera de rango).
        /// </remarks>
        private static FileConVIGPVM GetFileConVIGP(string cot, MonitorLog mon)
        {
            var result = new FileConVIGPVM();
            mon.Info("00-Inicio de GetFileConVIGP.", "");

            try
            {
                string documents = ELog.obtainConfig("documentsListVIGP");
                string numbers = ELog.obtainConfig("documentsNumbVIGP");
                var carpeta = ELog.obtainConfig("pathRutaDocumentosVIGP");
                var rutaPrel = carpeta + cot + "\\";
                var temp = documents.Split(',');
                var _temp = numbers.Split(',');
                int canReg = Math.Min(temp.Length, _temp.Length);

                mon.Info("00-Inicio de GetFileConVIGP.", $"documents: {documents} \nnumbers: {numbers} \ncarpeta: {carpeta} \nrutaPrel : {rutaPrel}");

                for (int i = 0; i < canReg; i++)
                {
                    if (_temp[i] == "6")
                    {
                        var ruta = rutaPrel + temp[i] + "\\";
                        if (Directory.Exists(ruta))
                        {
                            var file = Directory.GetFiles(ruta)[0];
                            string base64String = Convert.ToBase64String(File.ReadAllBytes(file));

                            result.P_NCODE = 0;
                            result.P_SMESSAGE = null;
                            result.P_FILE = new FileConVIGPVM.FileConVIGP
                            {
                                DOCUMENTOTIPO = ELog.obtainConfig("documentotipoVIGP"),
                                DOCUMENTOCREADORFIRMACORREO = ELog.obtainConfig("documentocreadorfirmacorreoVIGP"),
                                DOCUMENTODESCRIPCION = temp[i].Replace("_", " ").ToUpper(),
                                DOCUMENTONOMBRE = Path.GetFileName(file),
                                DOCUMENTONUMCOTIZACION = cot,
                                DOCUMENTOPRODUCTO = ELog.obtainConfig("documentoproductoVIGP"),
                                DOCUMENTOCONTENT = base64String
                            };
                        }
                        else
                        {
                            result.P_NCODE = 1;
                            result.P_SMESSAGE = "No existe el file del cliente.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetFileConVIGP", ex.ToString(), "3");
                mon.Error("00-ERROR de GetFileConVIGP.", $"mensaje catch: {ex.Message}");
                result.P_NCODE = 1;
                result.P_SMESSAGE = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Registro de pasos en MONITORPKG con la cotización y el código de llamada fijos (equivale a las llamadas
        /// LogControl.SaveMonitor(..., entityId, apiCodeId, api: "InsFirmaElectronicaVIGP") del legado).
        /// </summary>
        private sealed class MonitorLog
        {
            private readonly VigpSignatureDA _da;
            private readonly long _entityId;
            private readonly int _apiCodeId;

            public MonitorLog(VigpSignatureDA da, long entityId, int apiCodeId)
            {
                _da = da;
                _entityId = entityId;
                _apiCodeId = apiCodeId;
            }

            public void Info(string message, string detail, string procedure = "") =>
                _da.SaveMonitor("Information", message, detail, _entityId, _apiCodeId, ApiName, procedure);

            public void Error(string message, string detail, string procedure = "") =>
                _da.SaveMonitor("Error", message, detail, _entityId, _apiCodeId, ApiName, procedure);
        }
    }
}
