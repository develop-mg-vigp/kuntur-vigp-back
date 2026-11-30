using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using WSPlataforma.Controllers;
using WSPlataforma.Core;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Model.Request;
using WSPlataforma.Util;

namespace WSPlataforma.ApiServiceClient
{
    /// <summary>
    /// Controlador que encapsula operaciones para enviar notificaciones al servicio técnico (Devmente).
    /// </summary>
    public class TecnicaServiceController
    {
        /// <summary>
        /// Envía la notificación técnica usando el servicio API.
        /// </summary>
        /// <param name="dataRequest">Datos de la notificación a enviar.</param>
        /// <returns>Respuesta devuelta por el servicio.</returns>
        public SendNotificationTecnicaResponse SendNotification(SendNotificationTecnicaRequest dataRequest)
        {
            var response = new ApiClient().SendNotification(dataRequest);
            return response;
        }
    }

    public partial class ApiClient
    {
        /// <summary>
        /// Envía la notificación técnica al endpoint correspondiente y devuelve la respuesta deserializada.
        /// </summary>
        /// <param name="dataRequest">Objeto con los datos de la notificación a enviar.</param>
        /// <returns>Respuesta del servicio como SendNotificationTecnicaResponse.</returns>
        public SendNotificationTecnicaResponse SendNotification(SendNotificationTecnicaRequest dataRequest)
        {
            var requestE2E_url = CreateRequestUri($"quotation-request/request/EMISION/{dataRequest.header.number}");
            var response = PostAsync<SendNotificationTecnicaRequest, SendNotificationTecnicaResponse>(requestE2E_url, dataRequest);
            return response.Result;
        }
    }

    /// <summary>
    /// Clase responsable de integrar cotizaciones con el servicio técnico (Devmente).
    /// Contiene métodos para enviar notificaciones, actualizar estados y procesar trámites.
    /// </summary>
    public class IntegrateToDevmente
    {
        private QuotationCORE quotationCORE = new QuotationCORE();

        /// <summary>
        /// Ejecuta el envío de la cotización a Devmente según el código de transacción.
        /// </summary>
        /// <param name="TrxCode">Código de transacción (p. ej. "EMISION").</param>
        /// <param name="NumeroCotizacion">Número de la cotización.</param>
        /// <param name="ruta">Ruta opcional para adjuntos.</param>
        /// <returns>Resultado genérico con información de éxito/error.</returns>
        public async Task<GenericResponseVM> Execute(string TrxCode, int? NumeroCotizacion, string ruta = "")
        {
            var responseVM = new GenericResponseVM();

            if (!NumeroCotizacion.HasValue || NumeroCotizacion.Value <= 0)
            {
                responseVM.ErrorCode = 1;
                responseVM.MessageError = "Número de cotización inválido.";
                return responseVM;
            }

            int nroCot = NumeroCotizacion.Value;
            quotationCORE.InsQuotationSendDevmente(nroCot, TrxCode);

            try
            {
                string tipoCotizacion = ObtenerTipoCotizacion(TrxCode);

                RegistrarTrazaDevmente(nroCot, "Inicia la recuperacion de data");
                var dataRequest = quotationCORE.ReadInfoQuotationDM(nroCot);
                RegistrarTrazaDevmente(nroCot, "Recupero correctamente la data");

                if (!string.IsNullOrEmpty(dataRequest?.Header?.DES_TIPO_COT))
                {
                    tipoCotizacion = dataRequest.Header.DES_TIPO_COT;
                }

                RegistrarTrazaDevmente(nroCot, $"Tipo de cotizacion => {tipoCotizacion}");

                if (dataRequest?.Header?.NUM_COTIZACION > 0)
                {
                    RegistrarTrazaDevmente(nroCot, "Valido que tenga información la data");

                    string dayAllowed = dataRequest.Header.DAY_ALLOWED != null ? this.GetSortableDateTime(Convert.ToDateTime(dataRequest.Header.DAY_ALLOWED, CultureInfo.InvariantCulture)) : string.Empty;

                    RegistrarTrazaDevmente(nroCot, $"Recupero el day_allowed => {dayAllowed}");

                    var requestNotification = ArmarRequestNotificacion(dataRequest, tipoCotizacion, dayAllowed);
                    RegistrarTrazaDevmente(nroCot, "Acaba de llenar el requestNotification");

                    var webServiceUtil = new WebServiceUtil();
                    var uriSendNotification = $"{ELog.obtainConfig("Devmente:SendNotification:Request")}{tipoCotizacion}/{requestNotification.header.number}";
                    string jsonNotification = JsonHelper.Serialize(requestNotification);

                    RegistrarTrazaDevmente(nroCot, $"Preparando Url y Obj para el envio => {uriSendNotification}");

                    var responseSendNotification = await webServiceUtil.CallApiService(jsonNotification, uriSendNotification).ConfigureAwait(false);

                    RegistrarTrazaDevmente(
                        nroCot: nroCot,
                        detalle: $"Envio al servicio Devmente => {responseSendNotification.Status}",
                        proceso: "Envío a Devmente",
                        url: uriSendNotification,
                        jsonParametros: jsonNotification,
                        respuesta: $"{responseSendNotification.Status} | {responseSendNotification.Body}");

                    if (responseSendNotification.Status != HttpStatusCode.OK)
                    {
                        RegistrarTrazaDevmente(nroCot, $"Fallo HTTP Devmente != OK ({responseSendNotification.Status})", statusDevmente: 2, tipoLog: "3");
                        responseVM.ErrorCode = 1;
                        responseVM.MessageError = ErrorGenericoTecnica;
                        return responseVM;
                    }

                    // Procesa y sube adjuntos si existen
                    bool adjuntosOk = await ProcesarAdjuntosDevmenteAsync(nroCot, dataRequest.Header, tipoCotizacion, ruta, webServiceUtil).ConfigureAwait(false);
                    if (!adjuntosOk)
                    {
                        responseVM.ErrorCode = 1;
                        responseVM.MessageError = ErrorGenericoTecnica;
                        return responseVM;
                    }
                }
            }
            catch (Exception ex)
            {
                RegistrarTrazaDevmente(
                    nroCot: nroCot,
                    detalle: $"Error al enviar la cotizacion => {ex.Message}",
                    statusDevmente: 2,
                    proceso: "Envío a Devmente - Exception",
                    respuesta: ex.ToString(),
                    tipoLog: "3",
                    ex: ex);

                responseVM.ErrorCode = 1;
                responseVM.MessageError = ErrorGenericoTecnica;
                return responseVM;
            }

            RegistrarTrazaDevmente(nroCot, "Finalizo", statusDevmente: 1);
            return responseVM;
        }

        private async Task<bool> ProcesarAdjuntosDevmenteAsync(int nroCot, dynamic header, string tipoCotizacion, string ruta, WebServiceUtil webServiceUtil)
        {
            var httpContext = new HttpContextAccessor().HttpContext;
            var requestFiles = httpContext?.Request?.HasFormContentType == true ? httpContext.Request.Form.Files : null;

            //if (string.IsNullOrEmpty(ruta) || requestFiles is not { Count: > 0 })
            //{
            //    return true;
            //}

            if (requestFiles is not { Count: > 0 })
            {
                return true;
            }

            RegistrarTrazaDevmente(nroCot, "Valida que tiene archivos y la ruta no esta vacia");

            foreach (IFormFile arch in requestFiles)
            {
                RegistrarTrazaDevmente(nroCot, $"Archivos encontrados => {arch.FileName}");

                var objGetUrlUploadFilesRequest = new GetUrlUploadFilesRequest
                {
                    number = header.NUM_COTIZACION.ToString(CultureInfo.InvariantCulture),
                    comment = header.COMENTARIO,
                    extension = Path.GetExtension(arch.FileName).TrimStart('.'),
                    quotationType = tipoCotizacion,
                    name = Path.GetFileNameWithoutExtension(arch.FileName)
                };

                var uriAttachment = ELog.obtainConfig("Devmente:SendNotification:Attachment");
                string jsonRequestFiles = JsonHelper.Serialize(objGetUrlUploadFilesRequest);

                RegistrarTrazaDevmente(nroCot, $"URL de envio de archivos => {uriAttachment}");
                var responseFiles = await webServiceUtil.CallApiService(jsonRequestFiles, uriAttachment).ConfigureAwait(false);

                RegistrarTrazaDevmente(
                    nroCot: nroCot,
                    detalle: $"Termino el llamado al servicio archivos respuesta => {JsonHelper.Serialize(responseFiles)}",
                    proceso: "Envío a Devmente (Files)",
                    url: uriAttachment,
                    jsonParametros: jsonRequestFiles,
                    respuesta: $"{responseFiles.Status} | {responseFiles.Body}");

                if (responseFiles.Status != HttpStatusCode.OK)
                {
                    RegistrarTrazaDevmente(nroCot, "Se cayó el servicio de pre-firmado de archivos", statusDevmente: 2, tipoLog: "3");
                    return false;
                }

                var respObjUrl = JsonHelper.Deserialize<GetUrlUploadFilesResponse>(responseFiles.Body);

                if (respObjUrl?.code == 200 && !string.IsNullOrWhiteSpace(respObjUrl.data))
                {
                    RegistrarTrazaDevmente(nroCot, "Estado 200 validado: invocando subida binaria de archivo");

                    string uploadResponse = await webServiceUtil.invocarServicioWithFiles(string.Empty, respObjUrl.data, arch, header.NUM_COTIZACION.ToString(CultureInfo.InvariantCulture), ruta).ConfigureAwait(false);

                    RegistrarTrazaDevmente(
                        nroCot: nroCot,
                        detalle: $"Invoco correctamente al servicio respuesta => {JsonHelper.Serialize(uploadResponse)}",
                        proceso: "Envío a Devmente (Files - pre signed)",
                        url: respObjUrl.data,
                        jsonParametros: arch.FileName,
                        respuesta: uploadResponse);
                }
                else
                {
                    RegistrarTrazaDevmente(nroCot, "Respuesta de URL upload no devolvió código 200 o URL vacía", statusDevmente: 2, tipoLog: "3");
                    return false;
                }
            }

            return true;
        }

        private const string ErrorGenericoTecnica = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";

        private static string ObtenerTipoCotizacion(string trxCode) => trxCode?.ToUpperInvariant() switch
        {
            "IN" or "I" or "INCLUSION" => "INCLUSION",
            "RE" or "R" or "RENOVACION" => "RENOVACION",
            "EMISION" or "E" or "EM" => "EMISION",
            "RECOTIZACION" => "RECOTIZACION",
            "DE" or "DECLARACION" => "DECLARACION",
            _ => string.Empty
        };

        private SendNotificationTecnicaRequest ArmarRequestNotificacion(dynamic dataRequest, string tipoCotizacion, string dayAllowed)
        {
            var h = dataRequest.Header;

            return new SendNotificationTecnicaRequest
            {
                header = new Header
                {
                    sourcePlatform = SourcePlatform.PD_V2,
                    number = h.NUM_COTIZACION.ToString(),
                    brokerCode = h.COD_BROKER.ToString(CultureInfo.InvariantCulture),
                    brokerName = h.DES_BROKER,
                    contractorCode = h.COD_CONTRATANTE.ToString(),
                    contractorName = h.DES_CONTRATANTE,
                    associatedEconomyActivityCode = h.COD_ACT_TEC_ASOC.ToString(),
                    associatedEconomyActivityName = h.DES_ACT_TEC_ASOC,
                    economicActivityCode = h.COD_ACT_TEC.ToString(),
                    economicActivityName = h.DES_ACT_TEC.ToString(),
                    endValidity = this.GetSortableDateTime(h.FIN_VIG),
                    initialValidity = this.GetSortableDateTime(h.INI_VIG),
                    plan = h.COD_PLAN.ToString(CultureInfo.InvariantCulture),
                    user = h.COD_USUARIO.ToString(CultureInfo.InvariantCulture),
                    quotationType = tipoCotizacion,
                    quotationRequestComment = h.COMENTARIO,
                    proposedComercialRate = dataRequest.DetailTasas != null
                        ? ((IEnumerable<dynamic>)dataRequest.DetailTasas).Select(item => new ProposedComercialRate
                        {
                            description = item.DES_MODULEC,
                            rate = (double)item.TASA_PROPUESTA,
                            rango_edad = item.RANGO_EDAD,
                            categoryId = item.CATEGORIA_ID,
                            option = item.NTYPE_PROCESO
                        }).ToList()
                        : [],
                    quotationRequestDate = this.GetSortableDateTime(DateTime.Today),
                    quotationSendedDate = this.GetSortableDateTime(DateTime.Today),
                    processType = h.PROC_TYPE,
                    rateType = h.RATE_TYPE,
                    maxDate = dayAllowed,
                    maxRem = h.TOPE_REM_EXC,
                    maxAge = h.TOPE_REM_AGE,
                    monthFrequency = h.MES_FREQ_PAGO,
                    minPremium = h.PRI_MIN,
                    policyNumber = h.NUM_POLICY,
                    endorsementBonus = h.PRI_PREV,
                    endorsementType = h.TIPO_ENDOSO,
                    endorsementDate = this.GetSortableDateTime(h.INI_VIG),
                    procedure = h.NUM_TRAMITE.ToString(CultureInfo.InvariantCulture),
                    segment = h.SEGMENTO,
                    sla = h.SLA,
                    commission = h.COMISION
                },
                detail = new Detail
                {
                    payroll = dataRequest.Detail != null
                        ? ((IEnumerable<dynamic>)dataRequest.Detail).Select(item => new Payroll
                        {
                            birthDate = this.GetSortableDateTime(item.FEC_NACIMIENTO),
                            documentNumber = item.NUM_DOCUMENTO,
                            documentType = item.TIPO_DOC,
                            gender = item.GENERO,
                            id = item.ID_REG,
                            name = item.NOMBRE,
                            surname1 = item.APE_PAT,
                            surname2 = item.APE_NAT,
                            salary = item.REMUNERACION,
                            workerType = new WorkerType
                            {
                                code_core = item.TIPO_TRABAJADOR.ToString(CultureInfo.InvariantCulture),
                                description = item.DES_TRABAJADOR
                            },
                            status = item.STATUS,
                            countryOfBirth = item.PAIS_NACIMIENTO
                        }).ToList()
                        : []
                }
            };
        }

        /// <summary>
        /// Centraliza la trazabilidad integral de integración con Devmente:
        /// Estado técnico Devmente (TBL_QUOTATION_SEND_DEVMENTE), Estado técnico Cotización (TBL_COTIZACION_TEQ),
        /// LogControl en disco y auditoría en TBL_PD_LOG_AUTH.
        /// </summary>
        private void RegistrarTrazaDevmente(int? nroCot, string detalle, int? statusDevmente = 5, int? statusTeq = null, string detalleTeq = null, string proceso = null, string url = null, string jsonParametros = null, string respuesta = null,
                                            string nidProc = null, string tipoLog = "1", Exception ex = null)
        {
            try
            {
                // 1. Estado técnico de la integración con Devmente
                if (nroCot.HasValue && statusDevmente.HasValue)
                {
                    quotationCORE.UpdQuotationSendDevmente(nroCot.Value, statusDevmente.Value, detalle);
                }

                // 2. Estado técnico general de la cotización en Oracle
                if (nroCot.HasValue && statusTeq.HasValue)
                {
                    quotationCORE.UpdStatusQuotationTeq(nroCot.Value.ToString(), statusTeq.Value, detalleTeq ?? detalle);
                }

                // 3. LogControl legacy en disco
                string logMsg = ex != null ? $"{detalle}{Environment.NewLine}{ex}" : detalle;
                LogControl.save("IntegrateToDevmente", logMsg, tipoLog);

                // 4. Auditoría en TBL_PD_LOG_AUTH
                if (!string.IsNullOrEmpty(proceso) && nroCot.HasValue)
                {
                    quotationCORE.InsertLog(
                        cotizacion: nroCot.Value,
                        proceso: proceso,
                        url: url ?? string.Empty,
                        parametros: jsonParametros ?? string.Empty,
                        resultados: respuesta ?? detalle,
                        nid_proc: nidProc ?? string.Empty);
                }
            }
            catch
            {
                // Failsafe: La auditoría jamás interrumpe la transacción del negocio
            }
        }

        /// <summary>
        /// Envía una actualización de estado a Devmente.
        /// </summary>
        /// <param name="data">Datos de actualización de estado.</param>
        /// <param name="codError">Código de error (0 = éxito).</param>
        /// <returns>True si la tarea se ejecutó (valor indicativo).</returns>
        public async Task<bool> ExecuteUpdate(Model.Request.UpdateStatusQuotationRequest data, int codError)
        {
            if (data == null) return false;

            int.TryParse(data.NroCotizacion?.ToString(), out int nroCot);
            var webServiceUtil = new WebServiceUtil();
            string uriSendUpdate = ELog.obtainConfig("Devmente:SendNotification:Update")?.ToString() ?? string.Empty;
            string nidProc = quotationCORE.GetProcessCodePD(data.NroCotizacion?.ToString());
            const string endpointLog = "Api/QuotationManager/UpdateStatusQuotationVidaLey";

            try
            {
                var request = new requestUpdate
                {
                    id = data.sort,
                    success = codError == 0
                };

                // Serialización única del payload
                string jsonRequest = JsonHelper.Serialize(request);

                // 1. Traza previa al envío
                RegistrarTrazaDevmente(nroCot: nroCot, detalle: $"Se envía respuesta a Devmente ExecuteUpdate = {jsonRequest} // url = {uriSendUpdate}", statusDevmente: null, statusTeq: 5, detalleTeq: $"Se envia respuesta a Devmente ExecuteUpdate =  {jsonRequest} // url = {uriSendUpdate}",
                                       proceso: "06 - ExecuteUpdate - Aprobación Devmente 01", url: endpointLog, jsonParametros: jsonRequest, respuesta: "Se envía respuesta a Devmente (Datos enviados)", nidProc: nidProc);

                // 2. Llamada HTTP asíncrona real
                var response = await webServiceUtil.CallApiService(jsonRequest, uriSendUpdate).ConfigureAwait(false);
                string jsonResponse = JsonHelper.Serialize(response);

                // 3. Traza posterior a la respuesta recibida
                RegistrarTrazaDevmente(nroCot: nroCot, detalle: $"Paso 7: Se ejecutó {uriSendUpdate}", statusDevmente: null,  statusTeq: 5, detalleTeq: $"Se recibe respuesta de Devmente ExecuteUpdate {jsonResponse}", proceso: "07 - ExecuteUpdate - Aprobación Devmente 02",
                                       url: endpointLog, jsonParametros: jsonResponse,  respuesta: "Se recibe respuesta a Devmente (Respuesta recibida)", nidProc: nidProc, tipoLog: "1");

                return response.Status == HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                RegistrarTrazaDevmente(nroCot: nroCot, detalle: $"Error de envío devmente: {ex}",  statusDevmente: null,  statusTeq: 2, detalleTeq: $"Error de envio a devmente  error => {ex} / url => {uriSendUpdate}", tipoLog: "3", ex: ex);
                return false;
            }
        }

        /// <summary>
        /// Ejecuta el envío para trámites con matriz (variación de EMISION).
        /// </summary>
        /// <param name="TrxCode">Código de transacción.</param>
        /// <param name="NumeroCotizacion">Número de la cotización.</param>
        /// <param name="ruta">Ruta opcional para adjuntos.</param>
        /// <param name="revaluarTecnica">Indica si se reevalúa técnica.</param>
        /// <param name="comentarioReevaluar">Comentario adicional si se reevalúa.</param>
        /// <returns>Resultado genérico con información de éxito/error.</returns>
        public async Task<GenericResponseVM> ExecuteTramitesMatriz(string TrxCode, int? NumeroCotizacion, string ruta = "", bool revaluarTecnica = false, string comentarioReevaluar = "")
        {
            GenericResponseVM responseVM = new GenericResponseVM();
            try
            {
                var tipoCotizacion = string.Empty;
                switch (TrxCode)
                {
                    case "IN":
                    case "I":
                    case "INCLUSION":
                        tipoCotizacion = "INCLUSION";
                        break;
                    case "RE":
                    case "R":
                        tipoCotizacion = "RENOVACION";
                        break;
                    case "EMISION":
                    case "E":
                    case "EM":
                        tipoCotizacion = "EMISION-MATRIZ";
                        break;
                    case "RECOTIZACION":
                        tipoCotizacion = "RECOTIZACION";
                        break;
                    case "DE":
                    case "DECLARACION":
                        tipoCotizacion = "DECLARACION";
                        break;
                    default:
                        break;
                }

                var data_request = new QuotationCORE().ReadInfoQuotationDM((int)NumeroCotizacion);

                if (data_request.Header.NUM_COTIZACION > 0)
                {
                    SendNotificationTecnicaRequest requestNotification = new SendNotificationTecnicaRequest();
                    requestNotification.detail = new Detail()
                    {
                        payroll = new List<Payroll>()
                    };

                    string day_allowed = data_request.Header.DAY_ALLOWED == null
                        ? string.Empty
                        : this.GetSortableDateTime(Convert.ToDateTime(data_request.Header.DAY_ALLOWED));

                    requestNotification.header = new Header
                    {
                        sourcePlatform = SourcePlatform.PD_V2,
                        number = data_request.Header.NUM_COTIZACION.ToString(),
                        brokerCode = data_request.Header.COD_BROKER.ToString(),
                        brokerName = data_request.Header.DES_BROKER,
                        contractorCode = data_request.Header.COD_CONTRATANTE.ToString(),
                        contractorName = data_request.Header.DES_CONTRATANTE,
                        associatedEconomyActivityCode = data_request.Header.COD_ACT_TEC_ASOC.ToString(),
                        associatedEconomyActivityName = data_request.Header.DES_ACT_TEC_ASOC,
                        economicActivityCode = data_request.Header.COD_ACT_TEC.ToString(),
                        economicActivityName = data_request.Header.DES_ACT_TEC.ToString(),
                        endValidity = this.GetSortableDateTime(data_request.Header.FIN_VIG),
                        initialValidity = this.GetSortableDateTime(data_request.Header.INI_VIG),
                        plan = data_request.Header.COD_PLAN.ToString(),
                        user = data_request.Header.COD_USUARIO.ToString(),
                        quotationType = tipoCotizacion,
                        quotationRequestComment = revaluarTecnica ? "/" + data_request.Header.COMENTARIO : data_request.Header.COMENTARIO,
                        proposedComercialRate = new List<ProposedComercialRate>(),
                        payrollAmount = data_request.Header.PAYROLLAMOUNT,
                        quotationRequestDate = this.GetSortableDateTime(DateTime.Now.Date),
                        quotationSendedDate = this.GetSortableDateTime(DateTime.Now.Date),
                        processType = data_request.Header.PROC_TYPE,
                        rateType = 1,
                        maxDate = day_allowed,
                        maxRem = data_request.Header.TOPE_REM_EXC,
                        maxAge = data_request.Header.TOPE_REM_AGE,
                        monthFrequency = data_request.Header.MES_FREQ_PAGO,
                        minPremium = data_request.Header.PRI_MIN,
                        policyNumber = data_request.Header.NUM_POLICY,
                        endorsementBonus = data_request.Header.PRI_PREV,
                        endorsementType = data_request.Header.TIPO_ENDOSO,
                        endorsementDate = this.GetSortableDateTime(data_request.Header.INI_VIG),
                        procedure = data_request.Header.NUM_TRAMITE.ToString(),
                        segment = data_request.Header.SEGMENTO,
                        sla = data_request.Header.SLA,
                        commission = data_request.Header.COMISION
                    };

                    foreach (var item in data_request.DetailTasas)
                    {
                        requestNotification.header.proposedComercialRate.Add(new ProposedComercialRate
                        {
                            description = item.DES_MODULEC,
                            rate = (double)item.TASA_PROPUESTA,
                            rango_edad = item.RANGO_EDAD,
                            categoryId = item.CATEGORIA_ID,
                            option = item.NTYPE_PROCESO
                        });
                    }

                    foreach (var item in data_request.Detail)
                    {
                        requestNotification.detail.payroll.Add(new Payroll
                        {
                            birthDate = this.GetSortableDateTime(item.FEC_NACIMIENTO),
                            documentNumber = item.NUM_DOCUMENTO,
                            documentType = item.TIPO_DOC,
                            gender = item.GENERO,
                            id = item.ID_REG,
                            name = item.NOMBRE,
                            surname1 = item.APE_PAT,
                            surname2 = item.APE_NAT,
                            salary = item.REMUNERACION,
                            workerType = new WorkerType
                            {
                                code_core = item.TIPO_TRABAJADOR.ToString(),
                                description = item.DES_TRABAJADOR,
                                rango_edad = item.RANGO_EDAD
                            },
                            status = item.STATUS,
                            countryOfBirth = item.PAIS_NACIMIENTO
                        });
                    }

                    WebServiceUtil webServiceUtil = new WebServiceUtil();
                    var URI_SendNotification = ELog.obtainConfig("Devmente:SendNotification:Request") + tipoCotizacion + "/" + requestNotification.header.number;
                    var response_SendNotification = await webServiceUtil.CallApiService(JsonHelper.Serialize(requestNotification), URI_SendNotification);

                    LogControl.save("IntegrateToDevmente", URI_SendNotification + Environment.NewLine + Environment.NewLine +
                        JsonHelper.Serialize(requestNotification) + Environment.NewLine + Environment.NewLine +
                        "Respuesta => " + response_SendNotification.Body, "1");

                    try
                    {
                        quotationCORE.InsertLog(data_request.Header.NUM_COTIZACION, "Envío a Devmente", URI_SendNotification, JsonHelper.Serialize(requestNotification).ToString(), response_SendNotification.Status + " | " + response_SendNotification.Body);
                    }
                    catch (Exception ex)
                    {
                        LogControl.save("IntegrateToDevmente", "Prueba error" + URI_SendNotification + Environment.NewLine + ex.ToString(), "3");
                    }

                    if (response_SendNotification.Status != HttpStatusCode.OK)
                    {
                        LogControl.save("IntegrateToDevmente", "Error: caida de integración con devmente. "
                            + Environment.NewLine
                            + "No se pudo establecer conexión con URL " + URI_SendNotification, "1");
                        responseVM.ErrorCode = 1;
                        responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";

                        return responseVM;
                    }

                    var httpContext = new HttpContextAccessor().HttpContext;
                    var requestFiles = httpContext?.Request?.HasFormContentType == true ? httpContext.Request.Form.Files : null;

                    if (!string.IsNullOrWhiteSpace(ruta) && requestFiles != null && requestFiles.Count > 0)
                    {
                        foreach (IFormFile arch in requestFiles)
                        {
                            var objGetUrlUploadFilesRequest = new GetUrlUploadFilesRequest
                            {
                                number = data_request.Header.NUM_COTIZACION.ToString(),
                                comment = data_request.Header.COMENTARIO,
                                extension = arch.FileName.Split('.').Last(),
                                quotationType = tipoCotizacion,
                                name = Path.GetFileNameWithoutExtension(arch.FileName)
                            };

                            var URI_GetUrlUploadFiles = ELog.obtainConfig("Devmente:SendNotification:Attachment");
                            var Response_GetUrlUploadFiles = await webServiceUtil.CallApiService(JsonHelper.Serialize(objGetUrlUploadFilesRequest), URI_GetUrlUploadFiles);

                            LogControl.save("IntegrateToDevmente", "Envío de archivos a Devmente - Envio: " + URI_GetUrlUploadFiles
                                + Environment.NewLine
                                + "Response:"
                                + Environment.NewLine
                                + Response_GetUrlUploadFiles.Body, "1");

                            try
                            {
                                quotationCORE.InsertLog(data_request.Header.NUM_COTIZACION, "Envío a Devmente (Files)", URI_GetUrlUploadFiles,
                                    JsonHelper.Serialize(objGetUrlUploadFilesRequest).ToString(),
                                    Response_GetUrlUploadFiles.Status + " | " + Response_GetUrlUploadFiles.Body);
                            }
                            catch (Exception ex)
                            {
                                LogControl.save("IntegrateToDevmente", "Prueba error files" + Environment.NewLine + ex.ToString(), "3");
                            }

                            if (Response_GetUrlUploadFiles.Status == HttpStatusCode.OK)
                            {
                                var _resp_obj_UrlUpload = JsonHelper.Deserialize<GetUrlUploadFilesResponse>(Response_GetUrlUploadFiles.Body);
                                if (_resp_obj_UrlUpload.code == 200 && !string.IsNullOrWhiteSpace(_resp_obj_UrlUpload.data))
                                {
                                    string response = await webServiceUtil.invocarServicioWithFiles(string.Empty, _resp_obj_UrlUpload.data, arch, data_request.Header.NUM_COTIZACION.ToString(), ruta);
                                    try
                                    {
                                        quotationCORE.InsertLog(Convert.ToInt32(data_request.Header.NUM_COTIZACION), "Envío a Devmente (Files - pre signed)",
                                            _resp_obj_UrlUpload.data,
                                            arch.FileName, response);
                                    }
                                    catch (Exception)
                                    {
                                    }
                                }
                                else
                                {
                                    responseVM.ErrorCode = 1;
                                    responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                                    return responseVM;
                                }
                            }
                            else
                            {
                                LogControl.save("IntegrateToDevmente", "Error: caida de integración con devmente. " + Environment.NewLine + "No se pudo establecer conexión con URL " + URI_GetUrlUploadFiles, "1");
                                responseVM.ErrorCode = 1;
                                responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                                return responseVM;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("IntegrateToDevmente", "Error: caida de integración con devmente. " + Environment.NewLine + ex.ToString(), "3");

                responseVM.ErrorCode = 1;
                responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                try
                {
                    quotationCORE.InsertLog(Convert.ToInt32(NumeroCotizacion), "Envío a Devmente - Exception", "", "", ex.ToString());
                }
                catch (Exception)
                {
                }
            }

            return responseVM;
        }

        /// <summary>
        /// Devuelve una representación ISO 8601 (sortable) de una fecha.
        /// </summary>
        /// <param name="dt">Fecha a formatear.</param>
        /// <returns>Cadena con formato "s".</returns>
        private string GetSortableDateTime(DateTime dt)
        {
            return dt.ToString("s", CultureInfo.InvariantCulture);
        }
    }
}