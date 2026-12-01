using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.Cliente360.BindingModel;
using WSPlataforma.Entities.Graphql;
using WSPlataforma.Entities.PerfilamientoModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Campos del multipart de GenerateQuotation, ya leídos por el controlador (el CORE no depende de HttpContext).
    /// </summary>
    /// <remarks>
    /// Cada texto es null si el campo no vino, como HttpContext.Current.Request.Params.Get(...) en el legado.
    /// </remarks>
    public class VigpGenerateQuotationRequest
    {
        /// <summary>Campo "objeto": QuotationCabBM en JSON.</summary>
        public string Objeto { get; set; }
        /// <summary>Campo "objDes": validaTramaVM en JSON.</summary>
        public string ObjDes { get; set; }
        /// <summary>Campo "objFund": InsQuotationFundsBM en JSON.</summary>
        public string ObjFund { get; set; }
        /// <summary>Campo "origenPepContractor": InsUpdQOPep en JSON.</summary>
        public string OrigenPepContractor { get; set; }
        /// <summary>Campo "origenPepInsured": InsUpdQOPep en JSON.</summary>
        public string OrigenPepInsured { get; set; }
        /// <summary>Campo "searchScoring": PerfilamientoBM en JSON.</summary>
        public string SearchScoring { get; set; }
        /// <summary>Campo "perfilamientoData": PerfilamientoBM en JSON.</summary>
        public string PerfilamientoData { get; set; }
        /// <summary>Adjuntos del multipart (vigp-front hoy no envía ninguno).</summary>
        public List<IFormFile> Files { get; set; } = new List<IFormFile>();
    }

    /// <summary>
    /// Generación de la cotización VIGP (GenerateQuotation) y cambio de asegurado (ChangeInsuredPd).
    /// </summary>
    /// <remarks>
    /// Origen: shared-kuntur-backend. La orquestación estaba en el controlador
    /// (QuotationController.GenerateQuotation, InsertQuotation, insertObjDes, GenericValidationsQuotationVIGP,
    /// TariffProcessVigp, genericProcessPD/procesoGenericoVIGP, insertHistorial, ChangeInsuredPd) y en
    /// QuotationCORE.GenerateQuotation (origen PEP + perfilamiento); aquí queda toda en el CORE.
    /// <para>
    /// Solo se porta el camino de ramo 71 (vidaIndividualBranch) + producto 6 (vigpCodProduct). Los pasos del legado que
    /// no hacen nada para VIGP se omiten y se indica en un comentario dónde estaban y por qué no aplican.
    /// Se mantienen los mensajes, códigos y rarezas del legado (p. ej. seguir tras un error al grabar el origen PEP).
    /// </para>
    /// </remarks>
    public class VigpGenerateQuotationCORE
    {
        /// <summary>Cultura del legado (Web.config es-MX) para las conversiones de fecha que dependían de ella.</summary>
        private static readonly CultureInfo LegacyCulture = CultureInfo.GetCultureInfo("es-MX");

        private readonly VigpGenerateQuotationDA _generateDA;
        private readonly VigpQuotationDA _quotationDA;
        private readonly ComplianceDA _complianceDA;

        public VigpGenerateQuotationCORE(VigpGenerateQuotationDA generateDA, VigpQuotationDA quotationDA, ComplianceDA complianceDA)
        {
            _generateDA = generateDA;
            _quotationDA = quotationDA;
            _complianceDA = complianceDA;
        }

        // =====================================================================
        // GenerateQuotation
        // =====================================================================

        /// <summary>
        /// Crea la cotización VIGP: cotización genérica (InsertQuotation), origen PEP + perfilamiento y edad de beneficiarios.
        /// Origen: QuotationController.GenerateQuotation del legado.
        /// </summary>
        public async Task<QuotationResponseVM> GenerateQuotation(VigpGenerateQuotationRequest form)
        {
            var response = new QuotationResponseVM();
            Guid guid = Guid.NewGuid();

            LogControl.save("GenerateQuotation", $"Inicio de Proceso de Generación de cotización, guid: {guid}", "2");

            var insert_quotation_response = await InsertQuotation(form);
            LogControl.save("GenerateQuotation", $"Respuesta proceso genérico de cotizacion, guid: {guid}, respuesta {JsonHelper.Serialize(insert_quotation_response)}", "2");

            if (insert_quotation_response.P_COD_ERR != 0)
            {
                response.P_COD_ERR = insert_quotation_response.P_COD_ERR;
                response.P_MESSAGE = insert_quotation_response.P_MESSAGE;
                LogControl.save("GenerateQuotation", $"Error en proceso genérico de cotizacion, guid: {guid}, respuesta {response.P_MESSAGE}", "2");
                return response;
            }

            LogControl.save("GenerateQuotation", $"Inicio de Proceso de cotización vigp (perfilamiento), guid: {guid}, cotizacion: {insert_quotation_response.P_NID_COTIZACION}", "2");

            var generate_quotation_response = RegisterPepAndProfiling(insert_quotation_response.P_NID_COTIZACION, form);

            if (generate_quotation_response.P_COD_ERR == 1 || string.IsNullOrEmpty(insert_quotation_response.P_NID_COTIZACION))
            {
                // Paridad: si RegisterPepAndProfiling cayó en su catch, el texto quedó en P_SMESSAGE y aquí P_MESSAGE va null.
                response.P_COD_ERR = generate_quotation_response.P_COD_ERR;
                response.P_MESSAGE = generate_quotation_response.P_MESSAGE;

                LogControl.save("GenerateQuotation", $"Error en proceso de cotización vigp (perfilamiento), guid: {guid}, respuesta: {response.P_MESSAGE}", "2");

                return response;
            }

            // Registro de check mayor de edad (beneficiarios). Como el legado, se vuelve a leer "objeto" del form.
            // Paridad: sin try; si List_beneficiary viene null, la excepción sube (HTTP 500), igual que en el legado.
            var cotizacion = DeserializeLegacy<QuotationCabBM>(form.Objeto);

            foreach (var item in cotizacion.List_beneficiary)
            {
                var beneficiary = new ClientAgeStatusBM
                {
                    NidProc = insert_quotation_response.P_NIDPROC,
                    NidCotizacion = long.Parse(insert_quotation_response.P_NID_COTIZACION),
                    Sdoc = item.siddoc,
                    IsLegalAge = item.IsLegalAge,
                    Nrole = 16 // Beneficiarios
                };

                var clientAgeStatusRes = _generateDA.ClientAgeStatus(beneficiary);

                if (clientAgeStatusRes.p_NCODE == 1)
                {
                    response.P_COD_ERR = clientAgeStatusRes.p_NCODE;
                    response.P_MESSAGE = "Ocurrio un problema al registrar la información menor o mayor de edad del beneficiario.";
                    LogControl.save("GenerateQuotation", $"Error en registro menor o mayor de edad del beneficiario, guid: {guid}, respuesta: {clientAgeStatusRes.p_MESSAGE}", "2");
                    return response;
                }
            }

            response.P_NID_COTIZACION = insert_quotation_response.P_NID_COTIZACION;
            response.P_NIDPROC = insert_quotation_response.P_NIDPROC;
            response.P_SAPROBADO = insert_quotation_response.P_SAPROBADO;

            return response;
        }

        /// <summary>
        /// Parte genérica de la cotización, solo camino VIGP. Origen: QuotationController.InsertQuotation del legado.
        /// </summary>
        private async Task<QuotationResponseVM> InsertQuotation(VigpGenerateQuotationRequest form)
        {
            var response = new QuotationResponseVM();
            var cotizacion = new QuotationCabBM();

            try
            {
                var files = form.Files ?? new List<IFormFile>();

                ValidateFileFormatsOrThrow(files);

                var objQuotation = form.Objeto;
                LogControl.save("InsertQuotation", objQuotation, "2");
                cotizacion = DeserializeLegacy<QuotationCabBM>(objQuotation);
                LogControl.save(cotizacion.CodigoProceso, "InsertQuotation Ini: " + JsonHelper.Serialize(cotizacion), "2");

                // Omitido: lectura de "objeto_EPS" (solo se usa en SCTR: processQuotationSCTR / saveQuotationEps).

                // [MIGRACIÓN VIGP] Desviación intencional: este endpoint solo implementa VIGP. En el legado otros ramos/productos
                // seguían caminos que no se migran (VCF: CalcularPrima; SCTR; Vida Ley; etc.), así que se rechazan aquí.
                if (!IsVigp(cotizacion.P_NBRANCH, cotizacion.P_NPRODUCT))
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "GenerateQuotation solo está migrado para VIGP (ramo 71, producto 6).";
                    LogControl.save("InsertQuotation", response.P_MESSAGE, "3");
                    return response;
                }

                LogControl.save("InsertQuotation", form.ObjDes, "2");
                var precotiza = DeserializeLegacy<validaTramaVM>(form.ObjDes);
                NormalizeDynamics(precotiza);

                response = InsertObjDes(cotizacion, response, precotiza);

                if (response.P_COD_ERR == 1 || response.P_COD_ERR == -1) { return response; }

                precotiza.codProceso = cotizacion.CodigoProceso;

                var response_generic_validations_quotationVIGP = GenericValidationsQuotationVIGP(cotizacion, precotiza);

                if (response_generic_validations_quotationVIGP.P_COD_ERR == 1)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = response_generic_validations_quotationVIGP.P_MESSAGE;
                    return response;
                }

                List<QuotizacionComBM> comer_list = _generateDA.GetIntermedCotComerVigp(cotizacion.P_NUSERCODE);
                LogControl.save("Intermediarios-Vigp", "Intermediarios: " + JsonHelper.Serialize(comer_list) + ", Cod Proceso: " + precotiza.codProceso, "2");

                cotizacion.QuotationCom.AddRange(comer_list);

                TariffPlanVigpVM tariff_process_response = await TariffProcessVigp(precotiza, form.ObjFund);

                if (!tariff_process_response.IsSuccessful)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = tariff_process_response.Message;
                    return response;
                }

                cotizacion.P_NID_TARIFF = tariff_process_response.Data.NtariffId.ToString();
                cotizacion.P_NID_TARIFFPLAN = tariff_process_response.Data.nTariffPlanId.ToString();
                cotizacion.P_NID_TARIFFPLAN_VERSION = tariff_process_response.Data.nTariffPlanVersionId.ToString();
                cotizacion.P_SDESCRIPT_TARIFARIO = tariff_process_response.Data.Sdescription;
                cotizacion.P_NMODULEC_TARIFARIO = tariff_process_response.Data.Nmodulec;
                cotizacion.P_NUNIQUE_PREMIUM = tariff_process_response.Data.NuniquePremium;
                cotizacion.P_NMONTHLY_PREMIUM = tariff_process_response.Data.NmonthlyPremium;
                cotizacion.P_NEFFECTRATE = tariff_process_response.Data.NeffectRate;

                // ---- Cola genérica del legado (rama "else" del if de SCTR: ramo 71 no es sctrBranch). Pasos omitidos:
                // - getFlagCotizar: solo filtra Vida Ley (vidaLeyBranch); para ramo 71 devuelve true.
                // - changeInfoEcommerce: solo Vida Ley con P_NUSERCODE 3822.
                // - insertObjDes(ref cotizacion, response, null): con precotiza null no entra a ninguna rama (no hace nada).
                // - gestionarMapfre (antes y después de cotizar): solo si cotizacionMapfre != null; vigp-front no lo envía.
                // - objCambioPlan: vigp-front no envía "objetoValidaCambioPlan", así que vale el objeto por defecto
                //   (PlanPropuesto = PlanSeleccionado = "", TipoTransaccion = "EMISION").
                // - derivacionTecnica: solo si P_SAPROBADO == "A" y solo hace algo en Vida Ley / AP / Vida Grupo (VIGP queda en "S").
                // - saveQuotationEps: solo SCTR.

                // infoChangePlan con flagIsNull = true y planes vacíos no cambia la cotización, pero devuelve una respuesta
                // nueva (P_COD_ERR = 0) que reemplaza a la actual: se mantiene ese efecto.
                response = response.P_COD_ERR == 0 ? new QuotationResponseVM() : response;

                // procesarEndosos (TrxCode "EN") solo hace algo en Vida Ley; para ramo 71 devuelve una respuesta vacía.
                // vigp-front siempre envía TrxCode = "EM".
                response = response.P_COD_ERR == 0
                    ? (cotizacion.TrxCode == "EN" ? new QuotationResponseVM() : _generateDA.InsertQuotation(cotizacion, files))
                    : response;

                response = response.P_COD_ERR == 0 ? InsertHistorial(cotizacion, response) : response;
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("InsertQuotation", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("InsertQuotation", ex.ToString(), "3");
            }

            if (response.P_COD_ERR != 1)
            {
                response.P_MESSAGE = response.P_MESSAGE == "null" ? string.Empty : response.P_MESSAGE;
            }

            LogControl.save(cotizacion.CodigoProceso, "InsertQuotation Fin: " + JsonHelper.Serialize(response), "2");

            return response;
        }

        /// <summary>
        /// Validación de cotización existente y grabación de beneficiarios. Origen: insertObjDes del legado, rama VIGP
        /// (la rama VCF, que llamaba a CalcularPrima, no aplica).
        /// </summary>
        /// <remarks>
        /// Paridad: si falla el registro de beneficiarios en la trama, el legado devuelve el mensaje pero deja P_COD_ERR en 0,
        /// así que el flujo sigue (y CodigoProceso queda sin asignar). Se mantiene.
        /// </remarks>
        private QuotationResponseVM InsertObjDes(QuotationCabBM cotizacion, QuotationResponseVM response, validaTramaVM precotiza)
        {
            if (precotiza == null)
            {
                return response;
            }

            // VIGP-885: validación de cotización
            var response_validation_quotation = _generateDA.ValidateExistQuotation(cotizacion.NumeroCotizacion);

            if (!response_validation_quotation.IS_VALID)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = response_validation_quotation.P_SMESSAGE;
                return response;
            }

            if (long.TryParse(cotizacion.P_QUOTATIONNUMBER, out long P_QUOTATIONNUMBER))
            {
                var response_validation_quotation2 = _generateDA.ValidateExistQuotation(P_QUOTATIONNUMBER);
                if (!response_validation_quotation2.IS_VALID)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = response_validation_quotation2.P_SMESSAGE;
                    return response;
                }
            }

            // Beneficiarios de la cotización
            string codProceso = (cotizacion.P_NUSERCODE + GenerarCodigo() + DateTime.Now.ToString("yyyyMMddHHmmss")).PadLeft(30, '0');

            foreach (var item in cotizacion.List_beneficiary) // Código de sexo => letra
            {
                item.nid_proc = codProceso;
                if (item.ssexclien == "1")
                {
                    item.ssexclien = "M";
                }
                else if (item.ssexclien == "2")
                {
                    item.ssexclien = "F";
                }
            }

            if (cotizacion.List_beneficiary.Count > 0)
            {
                SalidaTramaBaseVM save_beneficiaries = _generateDA.InsertAseguradosBulk(cotizacion.List_beneficiary, 0); // TBL_PD_CARGA_MAS_SCTR

                if (save_beneficiaries.P_COD_ERR == "1")
                {
                    response.P_MESSAGE = "Ocurrió un problema al registrar los Beneficiarios.";
                    return response;
                }

                save_beneficiaries = _generateDA.InsertAseguradosBulk(cotizacion.List_beneficiary, 1); // TBL_PD_CARGA_MAS_SCTR_TRAMA

                if (save_beneficiaries.P_COD_ERR == "1")
                {
                    response.P_MESSAGE = "Ocurrió un problema al registrar los Beneficiarios";
                    return response;
                }

                var request_benefactors = new validaTramaVM
                {
                    codProceso = codProceso,
                    datosPoliza = new DatosPoliza { codTipoPerfil = cotizacion.P_NTYPE_PROFILE },
                    codUsuario = cotizacion.P_NUSERCODE.ToString(),
                    nroCotizacion = cotizacion.NumeroCotizacion,
                    nbranch = cotizacion.P_NBRANCH.ToString()
                };
                // Como el legado: por ahora el tipo de perfil se envía también como tipo de producto.
                request_benefactors.datosPoliza.codTipoProducto = cotizacion.P_NTYPE_PROFILE;

                var response_benefactors = _generateDA.InsGenBenefactors(request_benefactors);

                response.P_COD_ERR = int.Parse(response_benefactors.P_COD_ERR);
                response.P_MESSAGE = response_benefactors.P_MESSAGE;
            }

            if (response.P_COD_ERR == 1 || response.P_COD_ERR == -1)
            {
                response.P_MESSAGE = "Ocurrió un problema al registrar la informacion de los Beneficiarios";
                return response;
            }

            cotizacion.CodigoProceso = codProceso;

            return response;
        }

        /// <summary>
        /// Validaciones de negocio de la cotización VIGP (fecha de abono, existencia, montos mínimos, fin de vigencia).
        /// Origen: QuotationController.GenericValidationsQuotationVIGP del legado.
        /// </summary>
        private GenericValidationsQuotationVIGPVM GenericValidationsQuotationVIGP(QuotationCabBM cotizacion, validaTramaVM precotiza)
        {
            const decimal MIN = 30000m;

            var response = new GenericValidationsQuotationVIGPVM();

            try
            {
                var fun_date = new ValidateFundDateBM { P_FECHA_ABONO = Convert.ToDateTime(cotizacion.P_DDATE_FUND, LegacyCulture) };
                var response_validation_fund_date = _quotationDA.ValidateFundDate(fun_date);

                if (!response_validation_fund_date.IS_VALID)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = response_validation_fund_date.P_SMESSAGE;
                    return response;
                }

                // VIGP-885: validación de cotización
                var response_validation_quotation = _generateDA.ValidateExistQuotation(cotizacion.NumeroCotizacion);

                if (!response_validation_quotation.IS_VALID)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = response_validation_quotation.P_SMESSAGE;
                    return response;
                }

                var response_validation_quotation2 = _generateDA.ValidateExistQuotation(precotiza.nroCotizacion);

                if (!response_validation_quotation2.IS_VALID)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = response_validation_quotation2.P_SMESSAGE;
                    return response;
                }

                // Monto de la cotización
                if ((decimal)cotizacion.P_CONTRIBUTION < MIN)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo P_CONTRIBUTION no supera el monto mínimo.";
                    return response;
                }

                if (cotizacion.QuotationDet != null && cotizacion.QuotationDet.Count > 0)
                {
                    for (int i = 0; i < cotizacion.QuotationDet.Count; i++)
                    {
                        var det = cotizacion.QuotationDet[i];

                        if (det == null)
                        {
                            response.P_COD_ERR = 1;
                            response.P_MESSAGE = $"El campo QuotationDet[{i}] es nulo.";
                            return response;
                        }

                        if (!det.P_NAMO_AFEC.HasValue || det.P_NAMO_AFEC.Value < MIN)
                        {
                            response.P_COD_ERR = 1;
                            response.P_MESSAGE = $"El campo QuotationDet[{i}].P_NAMO_AFEC no supera el monto mínimo.";
                            return response;
                        }

                        if (!det.P_NAMOUNT.HasValue || det.P_NAMOUNT.Value < MIN)
                        {
                            response.P_COD_ERR = 1;
                            response.P_MESSAGE = $"El campo QuotationDet[{i}].P_NAMOUNT no supera el monto mínimo.";
                            return response;
                        }
                    }
                }

                // Fin de vigencia
                DateTime fechaFinVigencia;
                DateTime pDexpirdat;
                DateTime pDexpirdatAse;
                DateTime prDexpirdat;
                DateTime prDexpirdatAse;

                string fecha_fin_vig = _quotationDA.GetFechaFinVigenciaPoliza(new QuotationCabBM { P_SCLIENT = cotizacion.P_SCLIENT });

                if (string.IsNullOrWhiteSpace(fecha_fin_vig))
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "No se pudo obtener la fecha fin de vigencia de la póliza.";
                    return response;
                }

                try
                {
                    fechaFinVigencia = DateTime.ParseExact(fecha_fin_vig.Trim(), "dd/MM/yyyy", LegacyCulture);
                }
                catch
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "La fecha fin de vigencia retornada es inválida.";
                    return response;
                }

                try
                {
                    pDexpirdat = DateTime.ParseExact(cotizacion.P_DEXPIRDAT?.Trim(), "dd/MM/yyyy", LegacyCulture);
                }
                catch
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo P_DEXPIRDAT tiene una fecha inválida.";
                    return response;
                }

                try
                {
                    pDexpirdatAse = DateTime.ParseExact(cotizacion.P_DEXPIRDAT_ASE?.Trim(), "dd/MM/yyyy", LegacyCulture);
                }
                catch
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo P_DEXPIRDAT_ASE tiene una fecha inválida.";
                    return response;
                }

                try
                {
                    prDexpirdat = DateTime.ParseExact(precotiza.datosPoliza.FinVigPoliza?.Trim(), "dd/MM/yyyy", LegacyCulture);
                }
                catch
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo FinVigPoliza tiene una fecha inválida.";
                    return response;
                }

                try
                {
                    prDexpirdatAse = DateTime.ParseExact(precotiza.datosPoliza.FinVigAsegurado?.Trim(), "dd/MM/yyyy", LegacyCulture);
                }
                catch
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo FinVigAsegurado tiene una fecha inválida.";
                    return response;
                }

                if (pDexpirdat.Date > fechaFinVigencia.Date)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo P_DEXPIRDAT supera la fecha máxima de vigencia de la póliza.";
                    return response;
                }

                if (pDexpirdatAse.Date > fechaFinVigencia.Date)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo P_DEXPIRDAT_ASE supera la fecha máxima de vigencia de la póliza.";
                    return response;
                }

                if (prDexpirdat.Date > fechaFinVigencia.Date)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo FinVigPoliza supera la fecha máxima de vigencia de la póliza.";
                    return response;
                }

                if (prDexpirdatAse.Date > fechaFinVigencia.Date)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo FinVigAsegurado supera la fecha máxima de vigencia de la póliza.";
                    return response;
                }

                // Precotización
                if ((decimal)precotiza.contribution_decimal < MIN)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "El campo contribution_decimal no supera el monto mínimo.";
                    return response;
                }

                response.P_COD_ERR = 0;
                response.P_MESSAGE = "No hay error";
                return response;
            }
            catch (Exception)
            {
                // Paridad: el legado no registra el detalle en el log.
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Ocurrió un error en las validaciones de la cotización.";
                return response;
            }
        }

        /// <summary>
        /// Tarifa VIGP y carga de la trama (asegurado, contratante/beneficiarios, coberturas, reglas, costos, comisiones, fondo).
        /// Origen: QuotationController.TariffProcessVigp del legado.
        /// </summary>
        private async Task<TariffPlanVigpVM> TariffProcessVigp(validaTramaVM request, string objFund)
        {
            var response = new TariffPlanVigpVM();
            var response_processPD = new SalidaTramaBaseVM();

            try
            {
                DateTimeOffset.TryParse(request.datosAsegurado.fechaNacimiento, LegacyCulture, DateTimeStyles.None, out DateTimeOffset utcDate);
                var dateWithOffset = utcDate.ToOffset(new TimeSpan(-5, 0, 0));
                string formattedDate = dateWithOffset.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);

                var tarif_request = new TariffPlanVigpBM
                {
                    dClientBirthday = formattedDate,
                    nSexId = int.Parse(request.datosAsegurado.sexo),
                    nCurrencyId = int.Parse(request.datosPoliza.codMon),
                    nClientUniquePremium = request.contribution_decimal
                };

                TariffPlanVigpVM tarif_response = await _generateDA.GetTarifarioVigp(tarif_request);
                LogControl.save("TariffProcessVigp-Reponse", JsonHelper.Serialize(tarif_response), "2");

                if (!tarif_response.IsSuccessful)
                {
                    response.Message = "Ocurrió un error, no se pudo calcular una tarifa";
                    return response;
                }
                else
                {
                    response = tarif_response;
                }

                // Asegurado de VIGP en la trama
                var asegurados = new List<aseguradoMas> { BuildInsuredItem(request) };
                _generateDA.InsertAseguradosBulk(asegurados, 1); // TBL_PD_CARGA_MAS_SCTR_TRAMA

                var response_error = _generateDA.InsCargaMasVidInversion(request); // TBL_PD_CARGA_MAS_SCTR, TBL_PD_LOAD_INSURED_BENEFICIAR

                if (response_error.P_COD_ERR == 0)
                {
                    response_processPD = GenericProcessPD(request, response_processPD, tarif_response, objFund); // Gastos, reglas, coberturas
                    if (response_processPD.P_COD_ERR == "1")
                    {
                        response.IsSuccessful = false;
                        response.Message = response_processPD.P_MESSAGE;
                    }
                }
                else
                {
                    response.IsSuccessful = false;
                    response.Message = response_error.P_MESSAGE;
                    LogControl.save("TariffProcessVigp", JsonHelper.Serialize(response_processPD), "2");
                }
            }
            catch (Exception ex)
            {
                response.IsSuccessful = false;
                response.Message = ex.ToString();
                LogControl.save("TariffProcessVigp", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// Origen: QuotationController.genericProcessPD del legado (llamado con condicion 0). Solo se porta la rama
        /// ramo 71 + codProducto VIGP (procesoGenericoVIGP).
        /// </summary>
        private SalidaTramaBaseVM GenericProcessPD(validaTramaVM objValida, SalidaTramaBaseVM response, TariffPlanVigpVM tariff, string objFund)
        {
            if (objValida.datosPoliza.branch.ToString() == ELog.obtainConfig("vidaIndividualBranch")
                && objValida.codProducto == ELog.obtainConfig("vigpCodProduct"))
            {
                return ProcesoGenericoVIGP(objValida, response, tariff, objFund);
            }

            // [MIGRACIÓN VIGP] Desviación intencional: en el legado las otras ramas (AP/VG, VCF, Desgravamen) seguían otros
            // procesos que no se migran. vigp-front siempre envía codRamo/branch 71 y codProducto 6, así que aquí no debería
            // llegarse; si pasa, se corta con error en vez de dejar la cotización a medias.
            response.P_COD_ERR = "1";
            response.P_MESSAGE = "La precotización (objDes) no corresponde a VIGP (ramo 71, producto 6).";
            LogControl.save("procesoGenericoVIGP", response.P_MESSAGE, "3");
            return response;
        }

        /// <summary>
        /// Coberturas, reglas, costos, comisiones por año, fondo y cálculo de la trama.
        /// Origen: QuotationController.procesoGenericoVIGP del legado.
        /// </summary>
        private SalidaTramaBaseVM ProcesoGenericoVIGP(validaTramaVM objValida, SalidaTramaBaseVM response, TariffPlanVigpVM tariff, string objFund)
        {
            try
            {
                // Coberturas
                foreach (TariffPlanCoversVIGP cover in tariff.Data.Acovers)
                {
                    var item_cover = new CoverageDes
                    {
                        id = cover.nTariffCoverId.ToString(),
                        code = cover.nCover.ToString(),
                        description = cover.sDescription,
                        nCoverRate = cover.NcoverRate,
                        nMortalityRate = cover.NmortalityRate,
                        capital = new CoverageValue
                        {
                            min = cover.OcoverCapital.NinvestmenIni,
                            max = cover.OcoverCapital.NinvestmenFin,
                            @base = cover.OcoverCapital.Ncapital
                        },
                        entryAge = new CoverageValue
                        {
                            min = cover.OcoverProperty.NageMin,
                            max = cover.OcoverProperty.NageMax
                        },
                        stayAge = new CoverageValue
                        {
                            min = cover.OcoverProperty.NageMin,
                            max = cover.OcoverProperty.NageMax,
                            perm = cover.OcoverProperty.NagePerm
                        }
                    };

                    var responseCover = _generateDA.InsertCoverRequeridDes(objValida, item_cover);
                    if (responseCover.P_COD_ERR == 1)
                    {
                        throw new Exception(responseCover.P_MESSAGE);
                    }
                }

                // Reglas de negocio
                var res_rules = _generateDA.InsertRulesVigp(tariff.Data.ObussinessRules, objValida);
                if (res_rules.P_COD_ERR == "1")
                {
                    throw new Exception(res_rules.P_MESSAGE);
                }

                // Costos / gastos
                var res_costs = _generateDA.InsertCostsVigp(tariff.Data.Ocosts, objValida);
                if (res_costs.P_COD_ERR == "1")
                {
                    throw new Exception(res_costs.P_MESSAGE);
                }

                // Comisiones por año. Paridad: el resultado de la carga no se revisa (igual que el legado).
                var dt = BuildCommissionsByYearTable(objValida, tariff);
                _generateDA.SaveUsingOracleBulkCopy(dt, ProcedureName.tbl_ComisionesXAnio);

                // Fondo (campo "objFund" del front, completado con el fondo del tarifario)
                var request_fund = DeserializeLegacy<InsQuotationFundsBM>(objFund);

                request_fund.funds[0].P_SDESCRIPT = tariff.Data.Ofound.Description;
                request_fund.funds[0].P_NCOREFUND = tariff.Data.Ofound.Ncorefund;
                request_fund.funds[0].P_NSCENERY1 = tariff.Data.Ofound.Scenario1;
                request_fund.funds[0].P_NSCENERY2 = tariff.Data.Ofound.Scenario2;
                request_fund.funds[0].P_NSCENERY3 = tariff.Data.Ofound.Scenario3;
                response = _generateDA.InsQuotationFunds(request_fund.funds[0], objValida);
                if (response.P_COD_ERR == "1") { return response; }

                response = _generateDA.InsertReCotizaTrama(objValida); // TBL_PD_LOAD_QUOTATION_DETAIL, TBL_PD_LOAD_QUOTATION_HEADER
            }
            catch (Exception ex)
            {
                LogControl.save("procesoGenericoVIGP", ex.ToString(), "3");
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.ToString();
            }

            return response;
        }

        /// <summary>
        /// Registra el historial de la trama. Origen: QuotationController.insertHistorial del legado (ramo 71 está en su lista).
        /// </summary>
        private QuotationResponseVM InsertHistorial(QuotationCabBM cotizacion, QuotationResponseVM response)
        {
            bool condicionGeneral = cotizacion.P_NPOLIZA_MATRIZ != 1 && cotizacion.FlagCotEstado != 1;
            // Omitido: condicionEspecialVL (solo ramo Vida Ley con póliza matriz y FlagCotEstado = 1).

            if (condicionGeneral)
            {
                string typetransc = cotizacion.P_SPOL_ESTADO == 1 && cotizacion.TrxCode == "EM" ? "0" :
                                    cotizacion.NumeroCotizacion != 0 && cotizacion.NumeroCotizacion != null ? "10" : "0";

                var trama = new ValidaTramaBM
                {
                    NID_COTIZACION = int.Parse(response.P_NID_COTIZACION),
                    NTYPE_TRANSAC = typetransc,
                    NID_PROC = cotizacion.CodigoProceso
                };

                _generateDA.InsertHistTrama(trama);
            }

            return response;
        }

        /// <summary>
        /// Origen PEP (contratante y asegurado), scoring y respuestas del perfilamiento.
        /// Origen: QuotationCORE.GenerateQuotation del legado.
        /// </summary>
        /// <remarks>
        /// Paridad: un error al grabar el origen PEP marca P_COD_ERR = 1 pero el proceso sigue (scoring y perfilamiento);
        /// si algo lanza, el mensaje va en P_SMESSAGE (no en P_MESSAGE). En el legado era async; aquí no hace falta.
        /// </remarks>
        private QuotationResponseVM RegisterPepAndProfiling(string nid_cotizacion, VigpGenerateQuotationRequest form)
        {
            var response = new QuotationResponseVM();

            try
            {
                var origenPepContractor = form.OrigenPepContractor;
                var origenPepInsured = form.OrigenPepInsured;

                LogControl.save("GenerateQuotation", $"Cotizacion:{nid_cotizacion}, origenPepContractor: {JsonHelper.Serialize(origenPepContractor)}", "2");
                LogControl.save("GenerateQuotation", $"Cotizacion:{nid_cotizacion}, origenPepInsured: {JsonHelper.Serialize(origenPepInsured)}", "2");

                var origenPepContractorFormatter = DeserializeLegacy<InsUpdQOPep>(origenPepContractor);
                origenPepContractorFormatter.P_NID_COTIZACION = int.Parse(nid_cotizacion);

                var origenPepInsuredFormatter = DeserializeLegacy<InsUpdQOPep>(origenPepInsured);
                origenPepInsuredFormatter.P_NID_COTIZACION = int.Parse(nid_cotizacion);

                LogControl.save("GenerateQuotation", $"Inicio proceso de insercion de datos Pep contratante, cotizacion:{nid_cotizacion}", "2");
                var ins_upd_qo_pep_contractor = _complianceDA.InsUpdQOPep(origenPepContractorFormatter);
                LogControl.save("GenerateQuotation", $"Respuesta proceso de insercion de datos Pep contratante, cotizacion:{nid_cotizacion},respuesta: {JsonHelper.Serialize(ins_upd_qo_pep_contractor)}", "2");

                if (ins_upd_qo_pep_contractor.P_NCODE == 1)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "Ocurrió un error al registrar datos Pep del contratante.";
                    LogControl.save("GenerateQuotation", $"Error en proceso de insercion de datos Pep contratante, cotizacion:{nid_cotizacion},respuesta: {JsonHelper.Serialize(ins_upd_qo_pep_contractor.P_SMESSAGE)}", "2");
                }

                if (!string.IsNullOrEmpty(origenPepInsuredFormatter.P_SCLIENT))
                {
                    LogControl.save("GenerateQuotation", $"Inicio proceso de insercion de datos Pep asegurado, cotizacion:{nid_cotizacion}", "2");
                    var ins_upd_qo_pep_insured = _complianceDA.InsUpdQOPep(origenPepInsuredFormatter);
                    LogControl.save("GenerateQuotation", $"Respuesta proceso de insercion de datos Pep asegurado, cotizacion:{nid_cotizacion},respuesta: {JsonHelper.Serialize(ins_upd_qo_pep_insured)}", "2");

                    if (ins_upd_qo_pep_insured.P_NCODE == 1)
                    {
                        response.P_COD_ERR = 1;
                        response.P_MESSAGE = "Ocurrió un error al registrar datos Pep del asegurado.";
                        LogControl.save("GenerateQuotation", $"Error en proceso de insercion de datos Pep asegurado, cotizacion:{nid_cotizacion},respuesta: {JsonHelper.Serialize(ins_upd_qo_pep_insured.P_SMESSAGE)}", "2");
                    }
                }

                var searchScoring = form.SearchScoring;
                LogControl.save("GenerateQuotation", $"Cotizacion:{nid_cotizacion}, searchScoring: {JsonHelper.Serialize(searchScoring)}", "2");

                var searchScoringFormatter = DeserializeLegacy<PerfilamientoBM>(searchScoring);
                searchScoringFormatter.P_NID_COTIZACION = int.Parse(nid_cotizacion);

                var scoring_response = _generateDA.RequestScoring(searchScoringFormatter);
                LogControl.save("GenerateQuotation", $"Obtencion de resultado de Scoring, cotizacion:{nid_cotizacion}, respuesta : {JsonHelper.Serialize(scoring_response)}", "2");

                if (scoring_response.P_COD_ERR == 1)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "Ocurrió un error al obtener el Scoring de perfilamiento.";
                    LogControl.save("GenerateQuotation", $"Error al obtener el Scoring del perfilamiento, cotizacion:{nid_cotizacion}, respuesta: {scoring_response.P_SMESSAGE}", "2");
                    return response;
                }

                var perfilamientoData = form.PerfilamientoData;
                LogControl.save("GenerateQuotation", $"Cotizacion:{nid_cotizacion}, perfilamientoData: {JsonHelper.Serialize(perfilamientoData)}", "2");

                var perfilamientoDataFormatter = DeserializeLegacy<PerfilamientoBM>(perfilamientoData);
                perfilamientoDataFormatter.P_NID_COTIZACION = int.Parse(nid_cotizacion);

                // VIGP-885: al crear la cotización no debería existir perfilamiento previo, igual se borra antes de grabar.
                perfilamientoDataFormatter.P_UPDATE_PERFILAMIENTO = true;

                var ins_perfilamiento_response = _generateDA.InsPerfilamiento(perfilamientoDataFormatter);
                LogControl.save("GenerateQuotation", $"Respuesta de insercion de perfilamiento, cotizacion:{nid_cotizacion}, respuesta: {JsonHelper.Serialize(ins_perfilamiento_response)}", "2");

                if (ins_perfilamiento_response.P_COD_ERR == 1)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "Ocurrió un error al registra la respuesta de perfilamiento";
                    LogControl.save("GenerateQuotation", $"Error en respuesta de insercion de perfilamiento, cotizacion:{nid_cotizacion}, respuesta: {ins_perfilamiento_response.P_SMESSAGE}", "2");

                    return response;
                }

                return response;
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_SMESSAGE = "Ocurrió un problema al generar la cotización.";
                LogControl.save("GenerateQuotation", $"Excepcion, cotizacion:{nid_cotizacion}, error: {ex.Message}", "2");
            }

            return response;
        }

        // =====================================================================
        // ChangeInsuredPd
        // =====================================================================

        /// <summary>
        /// Reemplaza al asegurado en la trama de la cotización (DeletInsured + trama + carga Vida Inversión).
        /// Origen: QuotationController.ChangeInsuredPd del legado.
        /// </summary>
        /// <remarks>
        /// Paridad: siempre devuelve un SalidaErrorBaseVM vacío (no se revisan los resultados) y sin try: si la fecha de
        /// nacimiento no es válida la excepción sube (HTTP 500), como en el legado.
        /// </remarks>
        public SalidaErrorBaseVM ChangeInsuredPd(validaTramaVM request)
        {
            var response = new SalidaErrorBaseVM();

            _generateDA.DeletInsured(request);

            var asegurados = new List<aseguradoMas> { BuildInsuredItem(request) };
            _generateDA.InsertAseguradosBulk(asegurados, 1); // TBL_PD_CARGA_MAS_SCTR_TRAMA
            _generateDA.InsCargaMasVidInversion(request); // TBL_PD_CARGA_MAS_SCTR, TBL_PD_LOAD_INSURED_BENEFICIAR

            return response;
        }

        // =====================================================================
        // Privados
        // =====================================================================

        private static bool IsVigp(int branch, int product)
        {
            return branch.ToString() == ELog.obtainConfig("vidaIndividualBranch")
                && product == int.Parse(ELog.obtainConfig("vigpCodProduct"));
        }

        /// <summary>
        /// Registro del asegurado para la trama (SP_INSERT_TBL_PD_CARGA_MAS_SCTR_TRAMA). El legado repetía este armado
        /// en TariffProcessVigp y en ChangeInsuredPd; es idéntico en ambos.
        /// </summary>
        private static aseguradoMas BuildInsuredItem(validaTramaVM request)
        {
            return new aseguradoMas
            {
                nid_cotizacion = request.nroCotizacion.ToString(),
                nid_proc = request.codProceso,
                sfirstname = request.datosAsegurado.nombre,
                slastname = request.datosAsegurado.apePaterno,
                slastname2 = request.datosAsegurado.apeMaterno,
                nmodulec = "1",
                nnationality = request.datosAsegurado.nacionalidad,
                niiddoc_type = request.datosAsegurado.codDocumento,
                siddoc = request.datosAsegurado.documento,
                // Se trunca la fecha de nacimiento a dd/MM/yyyy (Convert.ToDateTime del legado, cultura es-MX).
                dbirthdat = Convert.ToDateTime(request.datosAsegurado.fechaNacimiento, LegacyCulture).ToString("dd/MM/yyyy", LegacyCulture),
                nremuneracion = null,
                nidclientlocation = null,
                ncod_neteo = null,
                nusercode = request.codUsuario,
                sstatregt = null,
                scomment = null,
                nid_reg = "1",
                ssexclien = request.datosAsegurado.sexo,
                naction = "0",
                srole = "Asegurado",
                scivilsta = null,
                sstreet = request.datosAsegurado.sstreet,
                sprovince = request.datosAsegurado.department.ToString(),
                slocal = request.datosAsegurado.province.ToString(),
                smunicipality = request.datosAsegurado.district.ToString(),
                se_mail = request.datosAsegurado.email,
                sphone_type = request.datosAsegurado.telefono,
                sphone = request.datosAsegurado.desTelefono,
                niddoc_type_beneficiary = null,
                siddoc_beneficiary = null,
                type_plan = null,
                percen_participation = null,
                srelation = null,
                niddoc_type_cont = null,
                siddoc_cont = null,
                ngrado = null
            };
        }

        /// <summary>DataTable para TBL_PD_COMMISSIONS_X_YEAR (columnas en el orden de la tabla: OracleBulkCopy mapea por posición).</summary>
        private static DataTable BuildCommissionsByYearTable(validaTramaVM objValida, TariffPlanVigpVM tariff)
        {
            var dt = new DataTable();

            dt.Columns.Add("NID_PROC");
            dt.Columns.Add("NID_COTIZACION", typeof(int));
            dt.Columns.Add("NBRANCH", typeof(int));
            dt.Columns.Add("NPRODUCT", typeof(int));
            dt.Columns.Add("DCOMPDATE", typeof(DateTime));
            dt.Columns.Add("NID");
            dt.Columns.Add("NDISTRIBUTIONFACTOR", typeof(decimal));
            dt.Columns.Add("NYEAR", typeof(int));
            dt.Columns.Add("NADVISORRATE", typeof(decimal));
            dt.Columns.Add("NSUPERVISORRATE", typeof(decimal));
            dt.Columns.Add("NBOSSRATE", typeof(decimal));
            dt.Columns.Add("NMONTH1", typeof(int));
            dt.Columns.Add("NMONTH2", typeof(int));
            dt.Columns.Add("NMONTH3", typeof(int));
            dt.Columns.Add("NMONTH4", typeof(int));
            dt.Columns.Add("NMONTH5", typeof(int));
            dt.Columns.Add("NMONTH6", typeof(int));
            dt.Columns.Add("NMONTH7", typeof(int));
            dt.Columns.Add("NMONTH8", typeof(int));
            dt.Columns.Add("NMONTH9", typeof(int));
            dt.Columns.Add("NMONTH10", typeof(int));
            dt.Columns.Add("NMONTH11", typeof(int));
            dt.Columns.Add("NMONTH12", typeof(int));
            dt.Columns.Add("NTYPE", typeof(int));
            dt.Columns.Add("NID_COMMISSION_TARIF", typeof(int));

            foreach (var category in tariff.Data.Ocomissions.Acategories)
            {
                foreach (var item in category.Adata)
                {
                    DataRow dr = dt.NewRow();

                    dr["NID_PROC"] = objValida.codProceso;
                    dr["NID_COTIZACION"] = DBNull.Value;
                    dr["NBRANCH"] = int.Parse(objValida.codRamo);
                    dr["NPRODUCT"] = int.Parse(objValida.codProducto);
                    dr["DCOMPDATE"] = DateTime.Now;
                    dr["NID"] = item.Nid;
                    dr["NDISTRIBUTIONFACTOR"] = item.NdistributionFactor;
                    dr["NYEAR"] = item.Nyear;
                    dr["NADVISORRATE"] = item.NadvisorRate;
                    dr["NSUPERVISORRATE"] = item.NsupervisorRate;
                    dr["NBOSSRATE"] = item.NbossRate;
                    dr["NMONTH1"] = item.Nmonth1;
                    dr["NMONTH2"] = item.Nmonth2;
                    dr["NMONTH3"] = item.Nmonth3;
                    dr["NMONTH4"] = item.Nmonth4;
                    dr["NMONTH5"] = item.Nmonth5;
                    dr["NMONTH6"] = item.Nmonth6;
                    dr["NMONTH7"] = item.Nmonth7;
                    dr["NMONTH8"] = item.Nmonth8;
                    dr["NMONTH9"] = item.Nmonth9;
                    dr["NMONTH10"] = item.Nmonth10;
                    dr["NMONTH11"] = item.Nmonth11;
                    dr["NMONTH12"] = item.Nmonth12;
                    dr["NTYPE"] = item.Ntype;
                    dr["NID_COMMISSION_TARIF"] = category.Id;
                    dt.Rows.Add(dr);
                }
            }

            return dt;
        }

        /// <summary>
        /// Valida formato y tamaño de los adjuntos. Copia de ValFiles.ValidateFileFormatsOrThrow, pero leyendo SIZE_IMG /
        /// SIZE_DOC del esquema VIGP: ValFiles de este repo usa Generic.GetParamConfig con cnxStringOracleTIMEP (= DBNCVL).
        /// </summary>
        private void ValidateFileFormatsOrThrow(List<IFormFile> files)
        {
            // Como el legado: los parámetros se leen siempre, aunque no haya archivos.
            var maxSizeIMG = _generateDA.ReadParamConfig("SIZE_IMG");
            var maxSizeDOC = _generateDA.ReadParamConfig("SIZE_DOC");

            long maxImgBytes = MbToBytesOrDefault(maxSizeIMG, defaultMb: 1);
            long maxDocBytes = MbToBytesOrDefault(maxSizeDOC, defaultMb: 1);

            if (files == null || files.Count == 0)
            {
                return;
            }

            foreach (var file in files)
            {
                if (file == null)
                {
                    throw new FileValidationException("Archivo inválido.");
                }

                var fileName = Path.GetFileName(file.FileName);
                var extension = Path.GetExtension(fileName);

                if (string.IsNullOrWhiteSpace(extension) || !ValFiles.AllowedExtensions.Contains(extension))
                {
                    throw new FileValidationException($"Formato de archivo no permitido: {extension}");
                }

                long sizeBytes = file.Length;

                if (ImageExtensions.Contains(extension))
                {
                    if (sizeBytes > maxImgBytes)
                        throw new FileValidationException(
                            $"Imagen demasiado pesada. Máximo permitido: {BytesToMb(maxImgBytes)} MB. " +
                            $"Archivo: {fileName} ({BytesToMb(sizeBytes)} MB).");
                }
                else if (DocumentExtensions.Contains(extension))
                {
                    if (sizeBytes > maxDocBytes)
                        throw new FileValidationException(
                            $"Documento demasiado pesado. Máximo permitido: {BytesToMb(maxDocBytes)} MB. " +
                            $"Archivo: {fileName} ({BytesToMb(sizeBytes)} MB).");
                }
                else
                {
                    throw new FileValidationException($"No se pudo clasificar el tipo de archivo: {extension}");
                }
            }
        }

        private static readonly HashSet<string> ImageExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".png", ".bmp", ".tif", ".tiff", ".jpeg", ".jpg" };

        private static readonly HashSet<string> DocumentExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".pdf", ".doc", ".docx", ".xls", ".xlsx" };

        private static long MbToBytesOrDefault(string mbValue, int defaultMb)
        {
            if (!decimal.TryParse((mbValue ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var mb))
            {
                decimal.TryParse((mbValue ?? "").Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out mb);
            }

            if (mb <= 0)
            {
                mb = defaultMb;
            }

            return (long)(mb * 1024m * 1024m);
        }

        private static string BytesToMb(long bytes)
        {
            decimal mb = bytes / (1024m * 1024m);
            return Math.Round(mb, 2).ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Código aleatorio de 8 caracteres para el id de proceso (GenerarCodigo del legado).</summary>
        private static string GenerarCodigo()
        {
            const string alfabeto = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            var token = new StringBuilder();
            var rnd = new Random();

            for (int i = 0; i < 8; i++)
            {
                token.Append(alfabeto[rnd.Next(alfabeto.Length)]);
            }

            return token.ToString();
        }

        /// <summary>
        /// Deserializa un campo del form como JsonConvert.DeserializeObject del legado: si el campo no vino (null) lanza
        /// ArgumentNullException; si vino vacío devuelve null.
        /// </summary>
        private static T DeserializeLegacy<T>(string json)
        {
            if (json == null)
            {
                throw new ArgumentNullException("value");
            }

            return JsonHelper.Deserialize<T>(json);
        }

        /// <summary>
        /// contribution_decimal y PolizaMatriz son dynamic: se dejan como los dejaba Newtonsoft (ver VigpLegacyJson).
        /// </summary>
        private static void NormalizeDynamics(validaTramaVM precotiza)
        {
            if (precotiza == null) return;

            precotiza.contribution_decimal = VigpLegacyJson.Normalize((object)precotiza.contribution_decimal);
            precotiza.PolizaMatriz = VigpLegacyJson.Normalize((object)precotiza.PolizaMatriz);
        }
    }
}
