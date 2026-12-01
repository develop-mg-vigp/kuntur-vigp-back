using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Campos del multipart de SaveDocumentsVIGP, ya leídos por el controlador (el CORE no depende de HttpContext).
    /// </summary>
    public class VigpSaveDocumentsRequest
    {
        /// <summary>Campo "objeto": DocumentsVIGPBM en JSON (null si no vino, como Request.Params.Get en el legado).</summary>
        public string Objeto { get; set; }
        /// <summary>Adjuntos del multipart (el front envía uno en el campo "dataFile").</summary>
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();
        /// <summary>IP del cliente, para el límite de intentos y el log (Request.UserHostAddress en el legado).</summary>
        public string ClientIp { get; set; }
        /// <summary>Usuario autenticado, si lo hay; se usa en el log cuando el objeto no trae P_USER.</summary>
        public string AuthenticatedUser { get; set; }
    }

    /// <summary>
    /// Documentos de la cotización VIGP en el NAS: lectura, carga, eliminación, regeneración y rutas de documentos PEP.
    /// </summary>
    /// <remarks>
    /// Origen: shared-kuntur-backend. QuotationDA.cs (ReadDocumentsVIGP, SaveDocumentsVIGP, DeleteDocumentsVIGP,
    /// ReGenDocumentsVIGP: la lógica de carpetas estaba en el DA) y QuotationController.cs (GetRoutesDocsPep: la lógica estaba
    /// en el controlador). Aquí la lógica de carpetas queda en el CORE y los SPs en <see cref="VigpDocumentDA"/>.
    /// <para>
    /// Carpetas: {pathRutaDocumentosVIGP}{cotización}\{documento}\ (un archivo por carpeta) y
    /// {pathRutaDocumentosVIGP}{cotización}\otros\{nombre}\ para los "otros" documentos.
    /// </para>
    /// <para>
    /// NAS: como en el legado, solo GetRoutesDocsPep abre conexión (\\Prtsrvnasapp\PRD con usrNAS/pwdNAS). Read/Save/
    /// Delete/ReGen acceden a la ruta directamente: dependen de la identidad del proceso o de una conexión persistente
    /// abierta antes por otro endpoint (NetworkConnectionManager con makePersistent).
    /// </para>
    /// Paridad: mismos mensajes, códigos y rarezas del legado (se comentan donde aplica).
    /// </remarks>
    public class VigpDocumentCORE
    {
        private const string SaveEndpointName = "SaveDocumentsVIGP";

        // Paridad: GetRoutesDocsPep del legado conecta siempre al recurso de producción del NAS, sin importar el ambiente.
        private const string NasSharePath = @"\\Prtsrvnasapp\PRD";

        // Documentos que se borran al regenerar, por tipo (P_NDOCUMENT 1 = slip, 2 = PEP, 3 = file del cliente).
        private static readonly string[] DocsSlip = { "Cotizacion_vigp_template" };
        private static readonly string[] DocsPep = { "informe_pep", "declaracion_de_fondos", "declaracion_jurada_de_antecedentes", "formato_pep" };
        private static readonly string[] DocsFile = { "solicitud_del_seguro", "informacion_complementaria", "constancia_de_pago", "declaracion_jurada_del_perfil_inversionista", "file_del_cliente" };

        // Documentos PEP que lista GetRoutesDocsPep (el índice se devuelve en P_TYPE).
        private static readonly string[] DocsPepRoutes = { "informe_pep", "declaracion_de_fondos", "declaracion_jurada_de_antecedentes" };

        private readonly VigpDocumentDA _documentDA;

        public VigpDocumentCORE(VigpDocumentDA documentDA)
        {
            _documentDA = documentDA;
        }

        // ---------------------------------------------------------------- Lectura

        /// <summary>
        /// Lista los documentos de la cotización según documentsListVIGP / documentsNumbVIGP (appConfig) y los "otros"
        /// cargados. P_STATUS 1 = la carpeta existe; P_FILE_NAME = ruta completa del primer archivo; P_TYPE = su nombre.
        /// </summary>
        /// <remarks>
        /// Paridad: si una carpeta existe pero está vacía, Directory.GetFiles(ruta)[0] lanza y se devuelve P_NCODE 1 con el
        /// mensaje de la excepción y la lista armada hasta ese punto (igual que el legado).
        /// </remarks>
        public ResponseDocumentsVIGPVM ReadDocumentsVIGP(DocumentsVIGPBM data)
        {
            var result = new ResponseDocumentsVIGPVM();

            try
            {
                result.P_DOCUMENTS = new List<ResponseDocumentsVIGPVM.Documents>();

                string documents = ELog.obtainConfig("documentsListVIGP");
                string numbers = ELog.obtainConfig("documentsNumbVIGP");
                var carpeta = ELog.obtainConfig("pathRutaDocumentosVIGP");
                var rutaPrel = carpeta + data.P_NID_COTIZACION + "\\";
                var rutaOther = rutaPrel + "otros\\";
                var temp = documents.Split(',');
                var _temp = numbers.Split(',');
                int canReg = Math.Min(temp.Length, _temp.Length);

                for (int i = 0; i < canReg; i++)
                {
                    if (_temp[i] != "3")  // Distinto a documentos tipo otros
                    {
                        // El slip de cotización se guarda en la carpeta Cotizacion_vigp_template.
                        var ruta = temp[i] == "cotizacion_oficial_de_firma"
                            ? rutaPrel + "Cotizacion_vigp_template" + "\\"
                            : rutaPrel + temp[i] + "\\";

                        var docu = new ResponseDocumentsVIGPVM.Documents
                        {
                            P_DESCRI = temp[i],
                            P_NAME = temp[i].Replace("_", " ").ToUpper(),
                            P_FLAG = int.Parse(_temp[i])
                        };
                        docu.P_TYPE = Directory.Exists(ruta) ? Path.GetFileName(Directory.GetFiles(ruta)[0]) : "";
                        docu.P_FILE_NAME = Directory.Exists(ruta) ? Directory.GetFiles(ruta)[0] : "";
                        docu.P_STATUS = Directory.Exists(ruta) ? 1 : 0;
                        result.P_DOCUMENTS.Add(docu);
                    }
                }

                if (Directory.Exists(rutaOther))
                {
                    string[] carpetas = Directory.GetDirectories(rutaOther);

                    foreach (var carpetaOther in carpetas)
                    {
                        var dirOther = Path.GetFileName(carpetaOther);
                        var _ruta = rutaOther + dirOther + "\\";
                        result.P_DOCUMENTS.Add(new ResponseDocumentsVIGPVM.Documents
                        {
                            P_DESCRI = dirOther,
                            P_NAME = dirOther.Replace("_", " ").ToUpper(),
                            P_FLAG = 4,
                            P_TYPE = Path.GetFileName(Directory.GetFiles(_ruta)[0]),
                            P_FILE_NAME = Directory.GetFiles(_ruta)[0],
                            P_STATUS = 1
                        });
                    }

                    // Hueco para un "otros" nuevo mientras haya menos de 5 cargados.
                    if (carpetas.Length < 5)
                    {
                        // Paridad: aquí P_NAME va null (el legado lo enviaba como "P_NAME": null; aquí se omite del JSON,
                        // y el front lo compara con == null, que también es true para undefined).
                        AddEmptyOtherSlots(result, temp, _temp, canReg, name: null);
                    }
                }
                else
                {
                    // Paridad: sin carpeta "otros" el hueco va con P_NAME "" (no null), como en el legado.
                    AddEmptyOtherSlots(result, temp, _temp, canReg, name: "");
                }
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_MESSAGE = ex.Message;
            }

            return result;
        }

        /// <summary>Agrega una fila vacía (P_STATUS 0) por cada documento de tipo 3 ("otros") de documentsNumbVIGP.</summary>
        private static void AddEmptyOtherSlots(ResponseDocumentsVIGPVM result, string[] temp, string[] _temp, int canReg, string name)
        {
            for (int i = 0; i < canReg; i++)
            {
                if (_temp[i] == "3")
                {
                    result.P_DOCUMENTS.Add(new ResponseDocumentsVIGPVM.Documents
                    {
                        P_DESCRI = temp[i],
                        P_NAME = name,
                        P_FLAG = int.Parse(_temp[i]),
                        P_TYPE = "",
                        P_FILE_NAME = "",
                        P_STATUS = 0
                    });
                }
            }
        }

        /// <summary>
        /// Rutas de los documentos PEP de la cotización (informe_pep, declaracion_de_fondos, declaracion_jurada_de_antecedentes).
        /// P_TYPE = índice (0, 1, 2), P_STATUS 1 si la carpeta existe, P_FILE_NAME = ruta del primer archivo.
        /// </summary>
        /// <remarks>
        /// NAS: conecta a \\Prtsrvnasapp\PRD con usrNAS/pwdNAS (como el legado). Sin try/catch, igual que el legado:
        /// una excepción (p. ej. carpeta vacía) llega al pipeline y responde 500.
        /// </remarks>
        public ResponseDocumentsVIGPVM GetRoutesDocsPep(string nidCotizacion)
        {
            var response = new ResponseDocumentsVIGPVM();

            using (NetworkConnectionManager.Instance.Connect(NasSharePath, ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true))
            {
                response.P_DOCUMENTS = new List<ResponseDocumentsVIGPVM.Documents>();
                var carpeta = ELog.obtainConfig("pathRutaDocumentosVIGP");
                var base_route = carpeta + nidCotizacion + "\\";

                for (int i = 0; i < DocsPepRoutes.Length; i++)
                {
                    var temp = DocsPepRoutes[i];
                    var ruta = base_route + temp;
                    response.P_DOCUMENTS.Add(new ResponseDocumentsVIGPVM.Documents
                    {
                        P_DESCRI = temp,
                        P_NAME = temp.Replace("_", " ").ToUpper(),
                        P_TYPE = i.ToString(), // Se está utilizando para un orden secuencial
                        P_FILE_NAME = Directory.Exists(ruta) ? Directory.GetFiles(ruta)[0] : "",
                        P_STATUS = Directory.Exists(ruta) ? 1 : 0
                    });
                }
            }

            return response;
        }

        // ---------------------------------------------------------------- Carga

        /// <summary>
        /// Valida y guarda el adjunto en {cotización}\{P_DESCRI}\ (o {cotización}\{P_DESCRI}\{P_NAME}\ para P_FLAG 3/4, "otros")
        /// y, salvo P_FLAG 2 (manual), actualiza el estado de firma.
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS; parámetros SIZE_IMG, SIZE_DOC y UPLOAD_RATE_LIMIT_* de
        /// SP_REA_PARAM_CONFIG (esquema VIGP).
        /// Si "objeto" no vino o no es JSON válido se lanza (500), como JsonConvert.DeserializeObject en el controlador legado.
        /// </remarks>
        public ResponseVIGPVM SaveDocumentsVIGP(VigpSaveDocumentsRequest request)
        {
            var data = DeserializeLegacy<DocumentsVIGPBM>(request.Objeto);
            var files = request.Files ?? new List<IFormFile>();

            var result = new ResponseVIGPVM();
            VigpUploadSecurityResult validationResult = null;

            try
            {
                var fileSecurityPolicy = new SaveDocumentsVIGPPolicy(_documentDA.ReadParamConfig);
                validationResult = VigpUploadSecurity.ValidateOrThrow(
                    files,
                    fileSecurityPolicy,
                    SaveEndpointName,
                    data != null ? data.P_USER : null,
                    data != null ? data.P_NID_COTIZACION : null,
                    request.ClientIp,
                    request.AuthenticatedUser);
                var secureFiles = validationResult.SecureFiles;

                // Paridad: ValidateOrThrow ya rechaza la lista vacía, así que el else no se alcanza (se deja como en el legado).
                if (files.Count > 0)
                {
                    var carpeta = ELog.obtainConfig("pathRutaDocumentosVIGP");
                    var otherFileName = data.P_NAME.Replace(" ", "_").ToLower();
                    var ruta = data.P_FLAG == 3 || data.P_FLAG == 4
                        ? carpeta + data.P_NID_COTIZACION + "\\" + data.P_DESCRI + "\\" + otherFileName + "\\"
                        : carpeta + data.P_NID_COTIZACION + "\\" + data.P_DESCRI + "\\";

                    if (Directory.Exists(ruta) && (data.P_FLAG == 3 || data.P_FLAG == 4))
                    {
                        var rutaTemp = carpeta + data.P_NID_COTIZACION + "\\" + data.P_DESCRI + "\\";
                        string[] carpetas = Directory.GetDirectories(rutaTemp);
                        if (carpetas.Any(c => otherFileName == Path.GetFileName(c)))
                        {
                            result.P_NCODE = 1;
                            result.P_MESSAGE = "Ya existe una carpeta con este nombre.";
                            return result;
                        }
                    }

                    if (Directory.Exists(ruta))
                    {
                        if (data.P_FLAG == 7)
                        {
                            Directory.Delete(ruta, true);
                        }
                        else
                        {
                            // Paridad: borrado NO recursivo, como el legado. Si la carpeta tiene archivos lanza IOException y
                            // se responde P_NCODE 1 con el mensaje de la excepción (el front borra antes de volver a cargar).
                            Directory.Delete(ruta); // borrar la carpeta para registrar los nuevos documentos file del cliente
                        }
                    }

                    Directory.CreateDirectory(ruta);

                    foreach (var secureFile in secureFiles)
                    {
                        // Equivalente a HttpPostedFile.SaveAs (sobrescribe si existe).
                        using (var stream = new FileStream(Path.Combine(ruta, secureFile.SafeFileName), FileMode.Create, FileAccess.Write))
                        {
                            secureFile.PostedFile.CopyTo(stream);
                        }
                    }

                    VigpUploadSecurity.LogAccepted(SaveEndpointName, validationResult);

                    if (data.P_FLAG != 2)
                    {
                        var signatureData = new SignatureStatusBM
                        {
                            P_NID_COTIZACION = Convert.ToInt32(data.P_NID_COTIZACION),
                            P_NSTATE_SIGN = data.P_SIGNATURE_TYPE == 2 ? 3 :  // Si es 2 (electrónica), estado 3
                                (data.P_IS_ONLY_REQUEST ? 1 : 2), // VALIDA SI ES MANUSCRITA
                            P_USER = data.P_USER
                        };

                        signatureData.P_NINSDOC_CHANGSIGN = signatureData.P_NSTATE_SIGN == 2 ? 1 : 0;
                        var updateResult = _documentDA.UpdateSignatureStatus(signatureData);

                        if (updateResult.ErrorCode != 0)
                        {
                            result.P_NCODE = updateResult.ErrorCode;
                            result.P_MESSAGE = updateResult.MessageError;
                            return result;
                        }
                    }
                }
                else
                {
                    result.P_NCODE = 1;
                    result.P_MESSAGE = "No se encontró el archivo.";
                }
            }
            catch (FileValidationException ex)
            {
                result.P_NCODE = 1;
                result.P_MESSAGE = ex.Message;
                VigpUploadSecurity.LogRejected(SaveEndpointName, validationResult, ex.Message);
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_MESSAGE = ex.Message;
                VigpUploadSecurity.LogRejected(SaveEndpointName, validationResult, ex.Message);
            }

            return result;
        }

        // ---------------------------------------------------------------- Eliminación

        /// <summary>
        /// Borra la carpeta del documento: {cotización}\{P_DESCRI}\ para P_FLAG 2, 7 y 9; {cotización}\otros\{P_DESCRI} para el resto.
        /// Al borrar file_del_cliente_firmado con P_OPCION 1 o 2 resetea el estado de firma.
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS (solo en el caso de file_del_cliente_firmado).
        /// Paridad: si la carpeta no existe responde P_NCODE 1 "No se encontró el archivo." pero igual sigue con el reseteo
        /// de firma (el resultado del SP pisa el mensaje solo si falla), como el legado.
        /// </remarks>
        public ResponseVIGPVM DeleteDocumentsVIGP(DocumentsVIGPBM data)
        {
            var result = new ResponseVIGPVM();

            try
            {
                var carpeta = ELog.obtainConfig("pathRutaDocumentosVIGP");

                if (data.P_FLAG == 2 || data.P_FLAG == 7 || data.P_FLAG == 9) // CAMBIO LINEA DE TIEMPO 19122024
                {
                    var ruta = carpeta + data.P_NID_COTIZACION + "\\" + data.P_DESCRI + "\\";

                    if (Directory.Exists(ruta))
                    {
                        Directory.Delete(ruta, true);
                    }
                    else
                    {
                        result.P_NCODE = 1;
                        result.P_MESSAGE = "No se encontró el archivo.";
                    }

                    // Resetear el estado de la firma manuscrita cuando se elimina el archivo firmado
                    if (data.P_DESCRI == "file_del_cliente_firmado" && (data.P_OPCION == 1 || data.P_OPCION == 2))
                    {
                        var signatureData = new SignatureStatusBM
                        {
                            P_NID_COTIZACION = Convert.ToInt32(data.P_NID_COTIZACION),
                            P_NSTATE_SIGN = 0, // Resetea el estado de la firma
                            P_NINSDOC_CHANGSIGN = 0,
                            P_OPCION = data.P_OPCION,
                            P_USER = data.P_USER
                        };

                        var updateResult = _documentDA.UpdateSignatureStatus(signatureData);
                        if (updateResult.ErrorCode != 0)
                        {
                            result.P_NCODE = updateResult.ErrorCode;
                            result.P_MESSAGE = updateResult.MessageError;
                            return result;
                        }
                    }
                }
                else
                {
                    var rutaOther = carpeta + data.P_NID_COTIZACION + "\\otros\\" + data.P_DESCRI;

                    if (Directory.Exists(rutaOther))
                    {
                        Directory.Delete(rutaOther, true);
                    }
                    else
                    {
                        result.P_NCODE = 1;
                        result.P_MESSAGE = "No se encontró el archivo.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_MESSAGE = ex.Message;
            }

            return result;
        }

        // ---------------------------------------------------------------- Regeneración

        /// <summary>
        /// Marca en BD los documentos para regenerarlos y, con P_APPLY_DELETE 1, borra sus carpetas del NAS
        /// (P_NDOCUMENT 1 = slip Cotizacion_vigp_template, 2 = documentos PEP, 3 = documentos del file del cliente).
        /// Devuelve 0 si todo fue bien y 1 si hubo error.
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROSPECTS.SP_REGEN_DOCUMENTOS_VIGP. La regeneración del PDF no ocurre aquí: el SP solo la deja pendiente.
        /// Paridad: si el SP falla no se borra nada y se devuelve 1. El legado no registraba el error; aquí se registra en el log.
        /// Nota: "cotizacion_oficial_de_firma" (el slip) está en documentsListVIGP, pero el borrado compara con
        /// "Cotizacion_vigp_template", así que con P_NDOCUMENT 1 no se borra ninguna carpeta (igual que el legado).
        /// </remarks>
        public int ReGenDocumentsVIGP(DatosReGenDocumentosVIGP data)
        {
            try
            {
                _documentDA.ReGenDocumentsVIGP(data);

                if (data.P_APPLY_DELETE == 1)
                {
                    string documents = ELog.obtainConfig("documentsListVIGP");
                    string numbers = ELog.obtainConfig("documentsNumbVIGP");
                    var temp = documents.Split(',');
                    var _temp = numbers.Split(',');
                    int canReg = Math.Min(temp.Length, _temp.Length);
                    var carpeta = ELog.obtainConfig("pathRutaDocumentosVIGP");

                    for (int i = 0; i < canReg; i++)
                    {
                        if (_temp[i] != "3")  // Distinto a documentos tipo otros
                        {
                            var isDelete =
                                (DocsSlip.Contains(temp[i]) && data.P_NDOCUMENT == 1) ||
                                (DocsPep.Contains(temp[i]) && data.P_NDOCUMENT == 2) ||
                                (DocsFile.Contains(temp[i]) && data.P_NDOCUMENT == 3);

                            if (isDelete)
                            {
                                var ruta = carpeta + data.P_NID_COTIZACION + "\\" + temp[i] + "\\";

                                if (Directory.Exists(ruta))
                                {
                                    Directory.Delete(ruta, true);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("ReGenDocumentsVIGP", ex.ToString(), "3");
                return 1;
            }

            return 0;
        }

        /// <summary>Como JsonConvert.DeserializeObject del legado: lanza si el texto es null.</summary>
        private static T DeserializeLegacy<T>(string json)
        {
            if (json == null)
            {
                throw new ArgumentNullException("value");
            }

            return JsonHelper.Deserialize<T>(json);
        }
    }
}
