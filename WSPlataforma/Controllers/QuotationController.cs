using ExcelDataReader;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using WSPlataforma.ApiServiceClient;
using WSPlataforma.Core;
using WSPlataforma.DA;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;
using WSPlataforma.Entities.CalidadDatosModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel.QuotationModification;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.TechnicalTariffModel.ViewModel;
using WSPlataforma.Entities.TransactModel;
using WSPlataforma.Model.Request;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Others.Logging;
using WSPlataforma.Util;
using WSPlataforma.Util.Attributes;
using WSPlataforma.Util.Services;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/QuotationManager")]
    // config global Cors and Add Atrribute Security for PD
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    //[SecurityValidationAttribute]
    // config global Cors and Security for PD
    public class QuotationController : ControllerBase
    {
        private SharedMethods sharedMethods = new SharedMethods();
        private PolicyCORE policyCORE = new PolicyCORE();
        private QuotationCORE quotationCORE = new QuotationCORE();
        private QuotationDA quotationDA = new QuotationDA();
        private MapfreIntegrationController mapfreController = new MapfreIntegrationController();
        private static readonly HttpClient SharedClient = new HttpClient();

        /// <summary>
        /// Obtiene la información de una cotización que ha sido autorizada.
        /// </summary>
        /// <param name="infoAuth">Objeto con los parámetros de búsqueda de la cotización autorizada.</param>
        /// <returns>Retorna los datos principales de la cotización y su estado de autorización.</returns>
        [Route("GetInfoQuotationAuth")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public SalidaInfoAuthBaseVM GetInfoQuotationAuth([FromBody] InfoAuthBM infoAuth)
        {
            return quotationCORE.GetInfoQuotationAuth(infoAuth);
        }

        /// <summary>
        /// Obtiene el identificador único de proceso (NID_PROC) asociado a una cotización específica.
        /// </summary>
        /// <param name="numeroCotizacion">Número identificador de la cotización.</param>
        /// <returns>Retorna el código de proceso en formato cadena.</returns>
        [Route("GetProcessCode")]
        [HttpGet]
        //[SecurityValidationAttribute]
        public string GetProcessCode([FromQuery] int numeroCotizacion)
        {
            return quotationCORE.GetProcessCode(numeroCotizacion);
        }

        /// <summary>
        /// Obtiene la lista de trámites o cotizaciones para poblar la bandeja de entrada del usuario.
        /// </summary>
        /// <param name="bandejaBM">Objeto con los filtros de búsqueda (estado, fechas, usuario, etc.) para la bandeja.</param>
        /// <returns>Retorna el listado de trámites que coinciden con los criterios.</returns>
        [Route("GetBandejaList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<BandejaVM> GetBandejaList([FromBody] BandejaBM bandejaBM)
        {
            return quotationCORE.GetBandejaList(bandejaBM);
        }

        /// <summary>
        /// Realiza el cambio de estado de una cotización de Vida Ley (ej. Aprobación, Rechazo, etc.).
        /// </summary>
        /// <remarks>
        /// Este endpoint procesa la petición como Multipart/Form-Data para permitir adjuntar archivos y anula procesos de pago (CIP) pendientes si el nuevo método de pago es directo o voucher.
        /// </remarks>
        /// <returns>Retorna el resultado y estado de la operación de actualización.</returns>
        [Route("ChangeStatusVL")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public GenericResponseVM ChangeStatusVL()
        {
            try
            {
                List<IFormFile> fileList = new List<IFormFile>();
                foreach (var file in Request.Form.Files)
                {
                    fileList.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(fileList);

                var statusDataStr = Request.Form["statusChangeData"].ToString();
                var data = JsonHelper.Deserialize<StatusChangeBM>(statusDataStr);
                LogControl.save("ChangeStatusVL", JsonHelper.Serialize(data), "2");
                GenericResponseVM resp = quotationCORE.ChangeStatusVL(data, fileList);

                #region Eliminar registro de process payment
                if (resp.ErrorCode == 0)
                {
                    if (new string[] { "voucher", "directo" }.Contains(data.pagoElegido))
                    {
                        data.idProcess = new QuotationCORE().GetProcessCodePD(data.QuotationNumber.ToString());
                        quotationCORE.deleteProcess(data.idProcess);
                    }
                }
                #endregion

                return resp;
            }
            catch (FileValidationException ex)
            {
                GenericResponseVM resp = new GenericResponseVM();
                resp.StatusCode = 1;
                resp.ErrorMessageList = new List<string>(new string[] { ex.Message });
                LogControl.save("ChangeStatusVL", ex.ToString(), "3");
                return resp;
            }
            catch (Exception ex)
            {
                GenericResponseVM resp = new GenericResponseVM();
                resp.StatusCode = 1;
                resp.ErrorMessageList = new List<string>(new string[] { ex.Message });
                LogControl.save("ChangeStatusVL", ex.ToString(), "3");
                return resp;
            }
        }

        [NonAction]
        public string GenerarCodigo()
        {
            int longitud = 8;
            const string alfabeto = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            StringBuilder token = new StringBuilder();
            Random rnd = new Random();

            for (int i = 0; i < longitud; i++)
            {
                int indice = rnd.Next(alfabeto.Length);
                token.Append(alfabeto[indice]);
            }
            return token.ToString();
        }

        /// <summary>
        /// Obtiene el historial de seguimiento (tracking) de todos los estados y transiciones por los que ha pasado la cotización.
        /// </summary>
        /// <param name="data">Objeto con el número de cotización a consultar.</param>
        /// <returns>Retorna la lista de eventos y estados históricos, evaluando si la cotización es elegible para reverso.</returns>
        [Route("GetTrackingList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public GenericResponseVM GetTrackingList([FromBody] TrackingBM data)
        {
            var dataHist = quotationCORE.GetTrackingList(data);
            var listaHist = (List<QuotationTrackingVM>)dataHist.GenericResponse;

            if (listaHist.Count > 0)
            {
                listaHist = validarReverse(listaHist, listaHist[0].nbranch);
                dataHist.GenericResponse = listaHist;
            }

            return dataHist;
        }

        [NonAction]
        public List<QuotationTrackingVM> validarReverse(List<QuotationTrackingVM> list, string nbranch)
        {
            try
            {

                var reverse = list.SingleOrDefault(x => x.Status == "EMITIDO");
                if (reverse != null && list[0].Status != "EMITIDO")
                {
                    var statusList = new string[] { "CREADO", "APROBADO", "POR DECLARAR", "POR RENOVAR", "POR INCLUIR",
                    "POR ENDOSAR", "POR EXCLUIR", "RECHAZADO", "NO PROCEDE", "AP. POR TÉCNICA" };

                    if (statusList.Contains(list[0].Status))
                    {
                        var tramite = quotationCORE.tramitePendiente(list[0], 1);
                        if (Convert.ToInt64(tramite) == 0) // Valida que no haya tramites pendientes
                        {
                            if (list[0].Status == "APROBADO") // Evalua si está en la bandeja de operaciones
                            {
                                var modo = quotationCORE.tramitePendiente(list[0], 2);
                                var operacionesList = new string[] { "RENOVAR", "INCLUIR", "DECLARAR", "ENDOSAR", "EXCLUIR" };

                                if (!operacionesList.Contains(modo) && list[0].FilePathList.Count == 0)
                                {
                                    list[0].reverse = 1;
                                }
                            }
                            else
                            {
                                list[0].reverse = 1;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("validarReverse", ex.ToString(), "3");
            }

            return list;
        }

        /// <summary>
        /// Obtiene una lista paginada y filtrada de las cotizaciones registradas en el sistema.
        /// </summary>
        /// <param name="dataToSearch">Objeto con los filtros de búsqueda (fechas, contratante, estado, etc.).</param>
        /// <returns>Retorna el listado de cotizaciones que coinciden con la búsqueda.</returns>
        [Route("GetQuotationList")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public GenericResponseVM GetQuotationList([FromBody] QuotationSearchBM dataToSearch)
        {
            return quotationCORE.GetQuotationList(dataToSearch);
        }

        /// <summary>
        /// Obtiene una lista filtrada de las pólizas registradas y emitidas en el sistema.
        /// </summary>
        /// <param name="dataToSearch">Objeto con los parámetros y filtros de búsqueda de pólizas.</param>
        /// <returns>Retorna el listado de pólizas encontradas.</returns>
        [Route("GetPolicyList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public GenericResponseVM GetPolicyList([FromBody] QuotationSearchBM dataToSearch)
        {
            return quotationCORE.GetPolicyList(dataToSearch);
        }

        /// <summary>
        /// Envía una solicitud de evaluación al área técnica para una póliza matriz, adjuntando la documentación de sustento.
        /// </summary>
        /// <returns>Retorna el estado del envío, indicando si la solicitud fue derivada con éxito o requiere ajustes.</returns>
        [Route("envioTecnicaPolizaMatriz")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> envioTecnicaPolizaMatriz()
        {
            var response = new QuotationResponseVM();
            var responseSendNotificartionDevmente = new GenericResponseVM();
            EnvioPolizaMatriz envioPolizaMatriz = new EnvioPolizaMatriz();
            try
            {

                var quotationEnvioMarizStr = Request.Form["quotationEnvioMariz"].ToString();
                var quotationEnvioMariz = JsonHelper.Deserialize<QuotationCabBM>(quotationEnvioMarizStr);

                var objetoEnvioMarizStr = Request.Form["objetoEnvioMariz"].ToString();
                envioPolizaMatriz = JsonHelper.Deserialize<EnvioPolizaMatriz>(objetoEnvioMarizStr);

                List<IFormFile> files = new List<IFormFile>();
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                string folderPath = files.Count > 0 ? ELog.obtainConfig("pathCotizacion") + quotationEnvioMariz.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : String.Empty;
                quotationEnvioMariz.P_SRUTA = folderPath;
                response.P_COD_ERR = 0;


                var resultValidate = await quotationCORE.ValidateQuotationEstadoMatriz(quotationEnvioMariz, envioPolizaMatriz.P_NID_COTIZACION, envioPolizaMatriz.P_NUSERCODE, files);

                if (resultValidate.P_NCODE == 0)
                {

                    responseSendNotificartionDevmente = await SendDataQuotationToDevmenteTramitesMatriz(envioPolizaMatriz.P_NID_COTIZACION, 0, envioPolizaMatriz.TipoTransaccion, revaluarTecnica: envioPolizaMatriz.ReevaluarTecnica, comentarioReevaluar: quotationEnvioMariz.P_SCOMMENT, ruta: quotationEnvioMariz.P_SRUTA);

                    if (responseSendNotificartionDevmente.ErrorCode == 1)
                    {
                        response.P_SMESSAGE = response.P_SMESSAGE + Environment.NewLine + responseSendNotificartionDevmente.MessageError;
                    }
                    else
                    {
                        response.P_SAPROBADO = "S";
                        response.P_COD_ERR = 0;
                        response.P_MESSAGE = envioPolizaMatriz.ReevaluarTecnica ? "Se envió al área técnica para reevaluar el tramite Nro. " + quotationEnvioMariz.P_NID_TRAMITE : "Para emitir la póliza, la cotización necesita aprobación del área técnica";
                    }
                }
                else
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = resultValidate.P_MESSAGE;
                    LogControl.save("envioTecnicaPolizaMatriz", JsonHelper.Serialize(response), "2");
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("envioTecnicaPolizaMatriz", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Hubo un error al generar la cotización. Favor de comunicarse con sistemas";
                LogControl.save("envioTecnicaPolizaMatriz", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// Inserta, procesa y registra una nueva cotización en el sistema.
        /// </summary>
        /// <remarks>
        /// Valida la información enviada, procesa archivos adjuntos, ajusta cálculos si proviene de Ecommerce, guarda el historial y, de ser necesario, deriva la cotización a evaluación técnica.
        /// </remarks>
        /// <returns>Retorna el identificador de la cotización generada y su estado inicial.</returns>
        [Route("InsertQuotation")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> InsertQuotation()
        {
            var response = new QuotationResponseVM();
            var cotizacion = new QuotationCabBM();

            try
            {
                var files = new List<IFormFile>();
                processFiles(Request.Form.Files, ref files);

                ValFiles.ValidateFileFormatsOrThrow(files);

                var objQuotationStr = Request.Form["objeto"].ToString();
                LogControl.save("InsertQuotation", objQuotationStr, "2");
                // Deserializar objetos
                cotizacion = JsonHelper.Deserialize<QuotationCabBM>(objQuotationStr);
                LogControl.save(cotizacion.CodigoProceso, "InsertQuotation Ini: " + JsonHelper.Serialize(cotizacion), "2");

                var objEpsStr = Request.Form["objeto_EPS"].ToString();
                dataQuotation_EPS request_EPS = string.IsNullOrEmpty(objEpsStr) ? null : JsonHelper.Deserialize<dataQuotation_EPS>(objEpsStr);

                bool isValid = getFlagCotizar(cotizacion);

                if (isValid)
                {
                    cotizacion = changeInfoEcommerce(cotizacion);
                    var validaPlanStr = Request.Form["objetoValidaCambioPlan"].ToString();
                    var validaPlanSeleccionado = objCambioPlan(validaPlanStr);
                    bool flagIsNull = string.IsNullOrEmpty(validaPlanStr);
                    response = response.P_COD_ERR == 0 ? infoChangePlan(flagIsNull, validaPlanSeleccionado, ref cotizacion) : response;
                    response = response.P_COD_ERR == 0 ? cotizacion.TrxCode == "EN" ? procesarEndosos(cotizacion, files) : await procesarCotizacion(cotizacion, files, null) : response;
                    response = response.P_COD_ERR == 0 ? insertHistorial(cotizacion, ref response) : response;
                    response = response.P_COD_ERR == 0 && response.P_SAPROBADO == "A" ? await derivacionTecnica(cotizacion, validaPlanSeleccionado, response) : response;
                }
                else
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = "Debe validar trama para generar cotización";
                    LogControl.save("InsertQuotation", "QuotationDet // codigoProceso nulos o vacios", "3");
                }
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

        private void processFiles(IFormFileCollection files, ref List<IFormFile> result)
        {
            foreach (var file in files)
            {
                result.Add(file);
            }
        }

        private bool getFlagCotizar(QuotationCabBM cotizacion)
        {
            bool flag = true;

            if (cotizacion?.P_SISCLIENT_GBD != "1")
            {
                bool codProccess = !string.IsNullOrEmpty(cotizacion?.CodigoProceso);

                bool transacOperation = codProccess && cotizacion?.QuotationDet != null;

                bool cotizaDet = transacOperation && cotizacion.QuotationDet.Count > 0;

                flag = cotizaDet;
            }

            return flag;
        }

        private QuotationCabBM changeInfoEcommerce(QuotationCabBM data)
        {
            if (data.P_NUSERCODE == 3822)
            {
                var cantMeses = new QuotationCORE().cantidadMeses(Convert.ToInt32(data.P_NTIP_RENOV), data.P_NBRANCH);

                foreach (var item in data.QuotationDet)
                {
                    item.P_NSUM_PREMIUMN = item.P_NSUM_PREMIUMN / cantMeses;
                    item.P_NSUM_IGV = item.P_NSUM_IGV / cantMeses;
                    item.P_NSUM_PREMIUM = item.P_NSUM_PREMIUM / cantMeses;
                }
            }

            return data;
        }

        private async Task<QuotationResponseVM> derivacionTecnica(QuotationCabBM cotizacion, ValidaCambioPlanBM validaPlanSeleccionado, QuotationResponseVM response)
        {
            // Enviar notificacion
            var responseSendNotificartionDevmente = new GenericResponseVM();

            if (cotizacion.P_SPOL_ESTADO == 1 && cotizacion.P_SPOL_MATRIZ == 0 && cotizacion.TrxCode == "EM")
            {
                responseSendNotificartionDevmente = await SendDataQuotationToDevmente(response.P_NID_COTIZACION, 0, validaPlanSeleccionado.TipoTransaccion);

            }
            else if (cotizacion.P_SPOL_ESTADO == 1 && cotizacion.P_SPOL_MATRIZ == 1 && cotizacion.TrxCode == "EM")
            {
                responseSendNotificartionDevmente = await SendDataQuotationToDevmenteTramitesMatriz(Convert.ToInt32(response.P_NID_COTIZACION), 0, validaPlanSeleccionado.TipoTransaccion);
            }
            else
            {
                responseSendNotificartionDevmente = await SendDataQuotationToDevmente(response.P_NID_COTIZACION, cotizacion.NumeroCotizacion, validaPlanSeleccionado.TipoTransaccion);
            }
            if (responseSendNotificartionDevmente.ErrorCode == 1)
            {
                response.P_SMESSAGE = response.P_SMESSAGE + Environment.NewLine + responseSendNotificartionDevmente.MessageError;
            }

            return response;
        }

        private QuotationResponseVM insertHistorial(QuotationCabBM cotizacion, ref QuotationResponseVM response)
        {
            bool condicionGeneral = (cotizacion.P_NPOLIZA_MATRIZ != 1 && cotizacion.FlagCotEstado != 1);
            bool condicionEspecialVL = (cotizacion.P_SPOL_MATRIZ == 1 && cotizacion.FlagCotEstado == 1);

            if (condicionGeneral || condicionEspecialVL)
            {
                string typetransc = cotizacion.P_SPOL_ESTADO == 1 && cotizacion.TrxCode == "EM" ? "0" :
                                    cotizacion.NumeroCotizacion != 0 && cotizacion.NumeroCotizacion != null ? "10" : "0";

                var trama = new ValidaTramaBM()
                {
                    NID_COTIZACION = Int32.Parse(response.P_NID_COTIZACION),
                    NTYPE_TRANSAC = typetransc,
                    NID_PROC = cotizacion.CodigoProceso
                };

                quotationCORE.insertHistTrama(trama);
            }

            return response;
        }

        private async Task<QuotationResponseVM> procesarCotizacion(QuotationCabBM cotizacion, List<IFormFile> files, dataQuotation_EPS request_EPS)
        {
            var response = new QuotationResponseVM();

            response = await quotationCORE.InsertQuotation(cotizacion, files, request_EPS);

            return response;
        }

        private QuotationResponseVM procesarEndosos(QuotationCabBM cotizacion, List<IFormFile> files = null)
        {
            var response = new QuotationResponseVM();
            response = policyCORE.ProcesarEndosoVL(cotizacion, files);
            response.P_NID_COTIZACION = cotizacion.NumeroCotizacion.ToString();

            return response;
        }

        private QuotationResponseVM infoChangePlan(bool flagIsNull, ValidaCambioPlanBM validaPlanSeleccionado, ref QuotationCabBM cotizacion)
        {
            var response = new QuotationResponseVM();

            if (!flagIsNull)
            {
                PlanBM data = new PlanBM
                {
                    P_NBRANCH = cotizacion.P_NBRANCH,
                    P_NPRODUCT = cotizacion.P_NPRODUCT,
                    P_NTIP_RENOV = 0,
                    P_NCURRENCY = cotizacion.P_NCURRENCY,
                    P_NIDPLAN = 0
                };

                var planes = this.GetPlanList(data);
                var miPlan = planes.FirstOrDefault(m => m.SDESCRIPT.ToUpper().Trim() == validaPlanSeleccionado.PlanSeleccionado.Trim().ToUpper());

                cotizacion.planId = miPlan != null ? Convert.ToInt32(miPlan.NIDPLAN) : 0;
            }

            if (validaPlanSeleccionado.PlanPropuesto != validaPlanSeleccionado.PlanSeleccionado)
            {
                cotizacion.P_NCAMBIOPLAN = 1;
            }

            return response;
        }

        private ValidaCambioPlanBM objCambioPlan(string data)
        {
            var objPlan = new ValidaCambioPlanBM();

            if (string.IsNullOrEmpty(data))
            {
                objPlan = new ValidaCambioPlanBM
                {
                    PlanPropuesto = "",
                    PlanSeleccionado = "",
                    TipoTransaccion = "EMISION"
                };
            }
            else
            {
                objPlan = JsonHelper.Deserialize<ValidaCambioPlanBM>(data);
            }

            return objPlan;
        }

        private async Task<GenericResponseVM> SendDataQuotationToDevmente(string P_NID_COTIZACION_Generado, int? NumeroCotizacion_existente, string tipoTransaccion, int evaluar = 0)
        {
            GenericResponseVM responseVM = new GenericResponseVM();

            try
            {
                var _tipo_cotizacion = "EMISION";
                if (NumeroCotizacion_existente != null && NumeroCotizacion_existente.Value != 0)
                {
                    _tipo_cotizacion = "RECOTIZACION";
                }
                if (NumeroCotizacion_existente != null && NumeroCotizacion_existente.Value != 0 && tipoTransaccion == "Declaración")
                {
                    _tipo_cotizacion = "DECLARACION";
                }
                if (NumeroCotizacion_existente != null && NumeroCotizacion_existente.Value != 0 && tipoTransaccion == "INCLUSION")
                {
                    _tipo_cotizacion = "INCLUSION";
                }
                IntegrateToDevmente integrateToDevmente = new IntegrateToDevmente();
                responseVM = await integrateToDevmente.Execute(evaluar == 0 ? _tipo_cotizacion : tipoTransaccion, Convert.ToInt32(P_NID_COTIZACION_Generado));
            }
            catch (Exception ex)
            {
                LogControl.save("SendDataQuotationToDevmente", ex.ToString(), "3");
                responseVM.ErrorCode = 1;
                responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
            }

            return responseVM;
        }

        private async Task<GenericResponseVM> SendDataQuotationToDevmenteTramitesMatriz(int P_NID_COTIZACION_Generado, int? NumeroCotizacion_existente, string tipoTransaccion, int evaluar = 0, bool revaluarTecnica = false, string comentarioReevaluar = "", string ruta = "")
        {
            GenericResponseVM responseVM = new GenericResponseVM();

            try
            {
                //Invocar servicio de técnica
                var _tipo_cotizacion = "EMISION";
                if (NumeroCotizacion_existente != null && NumeroCotizacion_existente.Value != 0)
                {
                    _tipo_cotizacion = "RECOTIZACION";
                }
                if (NumeroCotizacion_existente != null && NumeroCotizacion_existente.Value != 0 && tipoTransaccion == "Declaración")
                {
                    _tipo_cotizacion = "DECLARACION";
                }
                if (NumeroCotizacion_existente != null && NumeroCotizacion_existente.Value != 0 && tipoTransaccion == "INCLUSION")
                {
                    _tipo_cotizacion = "INCLUSION";
                }
                IntegrateToDevmente integrateToDevmente = new IntegrateToDevmente();
                responseVM = await integrateToDevmente.ExecuteTramitesMatriz(evaluar == 0 ? _tipo_cotizacion : tipoTransaccion, P_NID_COTIZACION_Generado, ruta, revaluarTecnica: revaluarTecnica, comentarioReevaluar: comentarioReevaluar);

            }
            catch (Exception ex)
            {
                LogControl.save("SendDataQuotationToDevmenteTramitesMatriz", ex.ToString(), "3");
                responseVM.ErrorCode = 1;
                responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
            }

            return responseVM;
        }

        /// <summary>
        /// Realiza la validación técnica y comercial de las primas calculadas para una cotización.
        /// </summary>
        /// <param name="request">Objeto que contiene los datos y montos de pago a evaluar.</param>
        /// <returns>Retorna un código de respuesta (0 o 1) indicando si la prima es válida.</returns>
        [Route("ValidarPrima")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> ValidarPrima([FromBody] PaymentModel request)
        {
            var response = new QuotationResponseVM();
            response.P_NCODE = quotationCORE.getValidationPremium(request) ? 0 : 1;
            return response;
        }

        /// <summary>
        /// Evalúa y valida las reglas de negocio asociadas a los métodos y condiciones de pago elegidos.
        /// </summary>
        /// <param name="request">Objeto con los parámetros de la modalidad de pago de la cotización.</param>
        /// <returns>Retorna el resultado de la evaluación de las reglas de pago.</returns>
        [Route("ValidarReglasPago")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public async Task<QuotationResponseVM> ValidarReglasPago([FromBody] ValidarPagoBM request)
        {
            var response = new QuotationResponseVM();
            response = quotationCORE.ValidarReglasPago(request);
            return response;
        }

        /// <summary>
        /// Ejecuta el proceso de recotización o reprocesamiento de una cotización existente de Vida Ley.
        /// </summary>
        /// <remarks>
        /// Este endpoint gestiona validaciones de retroactividad y, de ser necesario, deriva automáticamente la recotización a la bandeja del área técnica a través de Devmente.
        /// </remarks>
        /// <param name="request">Objeto con los parámetros e indicadores (flags) para la recotización y retroactividad.</param>
        /// <returns>Retorna el estado del reproceso y los mensajes de derivación en caso aplique.</returns>
        [Route("ReQuotationVL")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> ReQuotationVL([FromBody] InfoPropBM request)
        {
            var response = new QuotationResponseVM();
            var responseSendNotificartionDevmente = new GenericResponseVM();
            try
            {
                if (request.Recotizar == 1)
                {
                    response = quotationCORE.UpdateReQuotation(request);
                }
                if (request.Retroactividad == 1)
                {
                    QuotationCabBM quotationCab = new QuotationCabBM()
                    {
                        P_NBRANCH = Convert.ToInt32(ELog.obtainConfig("vidaLeyBranch")),
                        P_NPRODUCT = Convert.ToInt32(ELog.obtainConfig("vidaLeyKey")),
                        NumeroCotizacion = request.QuotationNumber,
                        P_NUSERCODE = Convert.ToInt32(request.UserCode),
                        P_DSTARTDATE_ASE = request.DateEfect,
                        P_DSTARTDATE = request.DateEfect,
                        TrxCode = "IN",
                        RetOP = 2,
                        FlagCambioFecha = request.FlagCambioFecha
                    };
                    response = quotationCORE.ValidateRetroactivity(quotationCab);
                    if (response.P_NCODE == 4)
                    {
                        response.P_MESSAGE = "Se procede con la derivación al área técnica.";
                        //udpate fecha
                        quotationCORE.UpdateFechaEfectoAsegurado(quotationCab);
                    }
                }
                //--- Aquí solo se RECOTIZA una Inclusión
                responseSendNotificartionDevmente = await SendDataQuotationToDevmente(request.QuotationNumber.ToString(), request.QuotationNumber, "RECOTIZACION");
                if (responseSendNotificartionDevmente.ErrorCode == 1)
                {
                    response.P_MESSAGE = response.P_MESSAGE + Environment.NewLine + responseSendNotificartionDevmente.MessageError;
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message;
                LogControl.save("ReQuotationVL", ex.ToString(), "3");
            }
            return response;
        }

        /// <summary>
        /// Realiza la búsqueda de los datos de un comercializador o broker en el sistema.
        /// </summary>
        /// <param name="data">Objeto con los criterios de búsqueda (código, documento o nombre del broker).</param>
        /// <returns>Retorna la lista y los detalles de los brokers encontrados.</returns>
        [Route("SearchBroker")]
        [HttpPost]
        [SecurityValidationAttribute]
        public BrokerResponseVM SearchBroker([FromBody] BrokerSearchBM data)
        {
            return quotationCORE.SearchBroker(data);
        }

        /// <summary>
        /// Obtiene el catálogo de estados disponibles que puede tomar una cotización según el producto y tipo de certificado.
        /// </summary>
        /// <param name="certype">Tipo de certificado.</param>
        /// <param name="codProduct">Código del producto a consultar.</param>
        /// <returns>Retorna la lista de estados configurados aplicables.</returns>
        // [MIGRACIÓN VIGP] GetStatusList se movió al módulo Vida Inversión
        // (Controllers/VidaInversion/VigpQueryController.cs, misma ruta Api/QuotationManager/GetStatusList).
        // Aquí ejecutaba PKG_PV_COTIZACION.REA_EST_COTIZA con cnxStringOracleTIMEP (= DBNCVL); el módulo usa VISUALTIME7.
        // Se comenta para no duplicar la ruta (esta API será solo de VIGP).
        //[Route("GetStatusList")]
        //[HttpGet]
        //[SecurityValidationAttribute]
        //public List<StatusVM> GetStatusList([FromQuery] string certype, [FromQuery] string codProduct)
        //{
        //    return quotationCORE.GetStatusList(certype, codProduct);
        //}

        /// <summary>
        /// Obtiene la lista de motivos o razones tipificadas para la aprobación o rechazo de un trámite o cotización.
        /// </summary>
        /// <param name="statusCode">Código del estado (ej. código de rechazo) para filtrar los motivos.</param>
        /// <param name="branch">Código del ramo o línea de negocio.</param>
        /// <returns>Retorna el catálogo de motivos paramétricos.</returns>
        [Route("GetReasonList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ReasonVM> GetReasonList([FromQuery] Int32 statusCode, [FromQuery] string branch)
        {
            return quotationCORE.GetReasonList(statusCode, branch);
        }

        /// <summary>
        /// Modifica o actualiza la información técnica y comercial de una cotización existente.
        /// </summary>
        /// <remarks>
        /// Soporta recepción de formato Multipart/Form-Data para procesar la modificación junto con la subida de documentos o archivos de sustento requeridos en el cambio.
        /// </remarks>
        /// <returns>Retorna el estado resultante tras la modificación y la validación de archivos.</returns>
        [Route("ModifyQuotation")]
        [HttpPost]
        [SecurityValidationAttribute]
        public QuotationResponseVM ModifyQuotation()
        {
            var response = new QuotationResponseVM();
            try
            {
                List<IFormFile> files = new List<IFormFile>();
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                var modifStr = Request.Form["quotationModification"].ToString();
                var objeto = JsonHelper.Deserialize<QuotationModification>(modifStr);
                if (files.Count > 0)
                {
                    var folderPath = ELog.obtainConfig("pathCotizacion") + objeto.StatusChangeData.QuotationNumber + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<QuotationResponseVM>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                response = quotationCORE.ModifyQuotation(objeto, files);
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                response.P_SMESSAGE = ex.Message.ToString();
                LogControl.save("ModifyQuotation", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                LogControl.save("ModifyQuotation", ex.ToString(), "3");
            }
            return response;
        }

        /// <summary>
        /// Obtiene el código o descripción equivalente del ubigeo/municipalidad asociado a la cotización (Homologación).
        /// </summary>
        /// <param name="municipality">Código interno o ID de la municipalidad.</param>
        /// <returns>Retorna la cadena equivalente configurada en los maestros.</returns>
        [Route("EquivalentMunicipality")]
        [HttpGet]
        //[SecurityValidationAttribute]
        public String equivalentMunicipality([FromQuery] Int64 municipality)
        {
            return quotationCORE.equivalentMunicipality(municipality);
        }

        /// <summary>
        /// Obtiene el valor del Impuesto General a las Ventas (IGV) aplicable a la cotización.
        /// </summary>
        /// <param name="data">Objeto con los parámetros necesarios para ubicar el IGV correcto según fechas o reglas impositivas.</param>
        /// <returns>Retorna el porcentaje o valor del IGV en formato cadena.</returns>
        [Route("GetIgv")]
        [HttpPost]
        [SecurityValidationAttribute]
        public string GetIgv([FromBody] QuotationIGVBM data)
        {
            return quotationCORE.GetIgv(data);
        }

        /// <summary>
        /// Obtiene el detalle de la comisión registrada y aplicada a una cotización específica.
        /// </summary>
        /// <param name="nroCotizacion">Número identificador de la cotización.</param>
        /// <returns>Retorna la estructura y porcentajes de comisión del corredor o comercializador.</returns>
        [Route("ComisionGet")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ComisionVM> ComisionGet([FromQuery] int nroCotizacion)
        {
            return quotationCORE.ComisionGet(nroCotizacion);
        }

        /// <summary>
        /// Obtiene el catálogo de glosas o textos estándar informativos que acompañan la emisión de la póliza.
        /// </summary>
        /// <returns>Retorna la lista de textos descriptivos configurados en el sistema.</returns>
        [Route("GlossGet")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<GlossVM> GlossGet()
        {
            return quotationCORE.GlossGet();
        }

        private ValidaTramaBM generarObjTrama(ValidaTramaEcommerce request)
        {
            var validaTramaBM = new ValidaTramaBM()
            {
                NID_PROC = request.cod_proceso,
                NTYPE_COMMISSION = request.tip_comision,
                NTIP_RENOV = request.tip_renovacion,
                NPAYFREQ = request.freq_pago,
                NTYPE_TRANSAC = "1",
                NUSERCODE = request.cod_usuario,
                DEFFECDATE = request.fec_efecto,
                P_NTECHNICAL = request.cod_actividad,
                SFLAGCOT = request.flag_cotizacion,
                P_NBRANCH = request.cod_ramo,
                P_NPRODUCT = request.cod_producto,
                NFLAG_MINA = request.flag_mina

            };

            return validaTramaBM;
        }

        /// <summary>
        /// Procesa y ejecuta el motor de calidad de datos y reglas de validación sobre un archivo Excel (Trama) de asegurados de Vida Ley.
        /// </summary>
        /// <remarks>
        /// Lee el archivo adjunto, verifica los encabezados, cruza la información con la base de datos de Reniec y reporta inconsistencias o errores de formato.
        /// </remarks>
        /// <returns>Retorna el estado global de la trama y la lista detallada de errores por fila si existen.</returns>
        [Route("validarTramaVL")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<SalidaTramaBaseVM> validarTramaVL()
        {
            var response = new SalidaTramaBaseVM() { P_COD_ERR = "0" };

            try
            {
                var upload = Request.Form.Files["dataFile"];
                var objValidaStr = Request.Form["objValida"].ToString();
                var objValida = generateObjValida(objValidaStr);
                var validaTramaBM = generarValidaItem(objValida);
                bool tramaCab = (objValida != null && objValida.flagVal == 1);

                if (continueProcessValidate(upload, objValida, validaTramaBM))
                {
                    generateProcessCodeBranch(ref objValida, ref validaTramaBM);

                    var dataSet = tramaCab ? null : readExcelValidate(upload, objValida, ref response);

                    if (tramaCab || dataSet != null)
                    {
                        if (tramaCab || dataSet.Tables[0].Rows.Count > getRowsInitial(objValida.codRamo))
                        {
                            response = await validateExcelforBranch(dataSet, upload, objValida, validaTramaBM, tramaCab);
                        }
                        else
                        {
                            response.P_CALIDAD = 2;
                            response.P_COD_ERR = "1";
                            response.P_MESSAGE = "La cantidad mínima de asegurados debe ser de 1.";
                        }
                    }
                }
                else //Recotizacion
                {
                    if (objValida.type_mov == "8")
                    {
                        validaTramaBM.SFLAGCOT = objValida.flagCot;
                        quotationCORE.UpdCargaTramaEndoso(validaTramaBM);
                        quotationCORE.readInfoTramaEndoso(validaTramaBM, ref response);
                        response.P_COD_ERR = "0";
                    }
                    else if (objValida.type_mov == "3")
                    {
                        getDetailInfoTrame(validaTramaBM, objValida, ref response, 1);
                        response.P_COD_ERR = "0";
                    }
                    else
                    {
                        getDetailInfoTrame(validaTramaBM, objValida, ref response, 1);
                    }
                }

                response.NIDPROC = objValida.codProceso;

                if (!new string[] { "0", "3" }.Contains(response.P_COD_ERR))
                {
                    LogControl.save("validarTramaVL", JsonHelper.Serialize(response), "2");
                }
                else
                {
                    response.P_COD_ERR = response.P_COD_ERR == "3" ? "1" : "0";
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = "Hubo un error al validar los valores de la trama. Favor de comunicarse con sistemas";
                response.P_CALIDAD = 2;
                LogControl.save("validarTramaVL", ex.ToString(), "3");
            }

            return response;
        }

        private async Task<SalidaTramaBaseVM> validateExcelforBranch(DataSet dataSet, IFormFile upload, validaTramaVM objValida, ValidaTramaBM validaTramaBM, bool tramaCab)
        {
            LogControl.save("tramaVidaLey-juan", JsonHelper.Serialize(objValida), "2");
            var response = new SalidaTramaBaseVM();
            var maxTrama = new QuotationCORE().getMaxTrama("NASEG_MAX_TRAMA", objValida.codRamo);
            response = await tramaVidaLey(tramaCab ? null : dataSet.Tables[0], upload, objValida, validaTramaBM, maxTrama, tramaCab);

            return response;
        }

        private bool getApplicationPD(string applicationCode)
        {
            return applicationCode == "PD";
        }

        private int getRowsInitial(string branchCode)
        {
            return Convert.ToInt32(ELog.obtainConfig("rows" + branchCode));
        }

        [NonAction]
        public DataSet readExcelValidate(IFormFile upload, validaTramaVM objValida, ref SalidaTramaBaseVM response)
        {
            DataSet dataSet = null;

            try
            {
                #region Genera dataset segun extension de archivo
                if (upload.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
                {
                    using (var stream = upload.OpenReadStream())
                    {
                        dataSet = generateDataSetExcel(ExcelReaderFactory.CreateBinaryReader(stream));
                    }
                }
                else if (upload.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || upload.FileName.EndsWith(".xlsm", StringComparison.OrdinalIgnoreCase))
                {
                    using (var stream = upload.OpenReadStream())
                    {
                        dataSet = generateDataSetExcel(ExcelReaderFactory.CreateOpenXmlReader(stream));
                    }
                }
                #endregion

                if (!ValidarFormatoExcel(dataSet, objValida.codRamo, ref response))
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                response.P_CALIDAD = 2;
                response.P_COD_ERR = "1";
                response.P_MESSAGE = String.Format("Existe un error al leer el excel: {0}", ex.Message);
            }

            return dataSet;
        }

        [NonAction]
        public DataSet readExcelValidate(IFormFile upload, ref SalidaTramaEcommerce response)
        {
            DataSet dataSet = null;

            try
            {
                if (upload.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
                {
                    using (var stream = upload.OpenReadStream())
                    {
                        dataSet = generateDataSetExcel(ExcelReaderFactory.CreateBinaryReader(stream));
                    }
                }
                else if (upload.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || upload.FileName.EndsWith(".xlsm", StringComparison.OrdinalIgnoreCase))
                {
                    using (var stream = upload.OpenReadStream())
                    {
                        dataSet = generateDataSetExcel(ExcelReaderFactory.CreateOpenXmlReader(stream));
                    }
                }
            }
            catch (Exception ex)
            {
                response.cod_error = 1;
                response.mensaje = String.Format("Existe un error al leer el excel: {0}", ex.Message);
            }

            return dataSet;
        }

        [NonAction]
        public DataSet generateDataSetExcel(IExcelDataReader reader)
        {
            DataSet dataSet = null;

            if (reader != null)
            {
                dataSet = reader.AsDataSet();
                reader.Close();
            }

            return dataSet;
        }

        private void generateProcessCodeBranch(ref validaTramaVM objValida, ref ValidaTramaBM validaTramaBM)
        {
            if (getApplicationPD(objValida.codAplicacion)) // Plataforma Digital
            {
                if (objValida.flagPolizaEmision != 1 && objValida.flagCot != "1")
                {
                    objValida.codProceso = ELog.generarCodigo(objValida.codUsuario);
                }
            }

            objValida.codProceso = objValida.flagVal == 1 ? objValida.nidProcVal : objValida.codProceso;
            validaTramaBM.NID_PROC = objValida.flagVal == 1 ? objValida.nidProcVal : objValida.codProceso;
        }

        private bool continueProcessValidate(IFormFile upload, validaTramaVM objValida, ValidaTramaBM validaTramaBM)
        {
            if (objValida != null && objValida.flagVal == 1)
            {
                return true;
            }
            else
            {
                return upload != null && upload.Length > 0 && objValida != null && validaTramaBM != null;
            }
        }

        private ValidaTramaEcommerce generateObjValidaEcommerce(string data)
        {
            ValidaTramaEcommerce response = null;

            if (!string.IsNullOrEmpty(data))
            {
                response = new ValidaTramaEcommerce();
                response = JsonHelper.Deserialize<ValidaTramaEcommerce>(data);
                response.max_planilla = Convert.ToInt64(ELog.obtainConfig("planillaMax"));
                response.tope_ley = Convert.ToInt64(ELog.obtainConfig("topeLey"));
                response.fec_actual = DateTime.Now;
                response.cod_proceso = ELog.generarCodigo(response.cod_usuario, "5");
                response.cod_proceso_old = response.cod_proceso;
            }

            return response;
        }

        private validaTramaVM generateObjValida(string data)
        {
            validaTramaVM response = null;

            if (!string.IsNullOrEmpty(data))
            {
                response = new validaTramaVM();
                response = JsonHelper.Deserialize<validaTramaVM>(data);
                response.planillaMax = Convert.ToInt64(ELog.obtainConfig("planillaMax"));
                response.topeLey = Convert.ToInt64(ELog.obtainConfig("topeLey"));
                response.tipoCotizacion = String.IsNullOrEmpty(response.tipoCotizacion) ? "PRIME" : response.tipoCotizacion; //GCAA 20022024
                response.codAplicacion = String.IsNullOrEmpty(response.codAplicacion) ? "PD" : response.codAplicacion;
                response.fechaActual = DateTime.Now;
                response.codProcesoOld = response.flagCot == "1" ? response.codProceso : null;
            }

            return response;
        }

        private ValidaTramaBM generarValidaItem(validaTramaVM objValida)
        {
            ValidaTramaBM validaTramaBM = new ValidaTramaBM();
            validaTramaBM.NID_PROC = objValida.codProceso;
            validaTramaBM.NTYPE_COMMISSION = objValida.comision != null ? objValida.comision : 0;
            validaTramaBM.NTARIFA_COMMISSION = objValida.comision_porcentaje; // TASA X COMISION JRIOS
            validaTramaBM.NTIP_RENOV = objValida.tipoRenovacion;
            validaTramaBM.NPAYFREQ = objValida.freqPago;
            validaTramaBM.NTYPE_TRANSAC = objValida.type_mov ?? "1";
            validaTramaBM.NUSERCODE = int.Parse(objValida.codUsuario);
            validaTramaBM.DEFFECDATE = objValida.fechaEfecto;
            validaTramaBM.P_NTECHNICAL = objValida.codActividad; // MRC
            validaTramaBM.P_FLAG_PR = objValida.flagComisionPro; // MRC
            validaTramaBM.P_COMISSION_PR = objValida.comisionPro != null ? Convert.ToDouble(objValida.comisionPro) : 0; // MRC
            validaTramaBM.P_JTASAS = new List<CategoryRateBM>();

            var categoriasFiltradas = objValida.categoryList != null ? objValida.categoryList.Where(item => item.NTOTAL_PLANILLA > 0) : null; // GCAA 10012024

            if (objValida.categoryList != null)
            {
                foreach (var item in categoriasFiltradas)
                {
                    validaTramaBM.P_JTASAS.Add(new CategoryRateBM()
                    {
                        SDESCRIPT = item.SCATEGORIA,
                        P_TASA = item.ProposalRate,
                        NMODULEC = item.ModuleCode,
                        NCOUNT = item.NCOUNT, // GCAA 09012024
                        NTOTAL_PLANILLA = item.NTOTAL_PLANILLA, // GCAA 09012024
                        SRANGO_EDAD = item.SRANGO_EDAD // GCAA 09012024
                    });
                }
            }
            validaTramaBM.NID_COTIZACION = Convert.ToInt32(objValida.nroCotizacion); // MRC
            validaTramaBM.P_NPRODUCT = objValida.codProducto;
            validaTramaBM.P_NREM_EXC = Convert.ToInt32(objValida.remExc);
            validaTramaBM.P_DEXPIRDAT = objValida.fechaExpiracion;
            //endoso
            validaTramaBM.P_NCURRENCY = objValida.nCurrency;
            validaTramaBM.TYPE_ENDOSO = objValida.TYPE_ENDOSO;
            validaTramaBM.P_NBRANCH = !string.IsNullOrEmpty(objValida.codRamo) ? objValida.codRamo : objValida.nbranch; // ENDOSO TECNICA JTV 10042023
            validaTramaBM.P_NPOLICY = objValida.nroPoliza;
            validaTramaBM.SFLAGCOT = objValida.flagCot;
            validaTramaBM.SFLAGRECOT = objValida.flagRecotizacion; //AVS - TARIFICACION VL
            return validaTramaBM;
        }

        [NonAction]
        public async Task<SalidaTramaBaseVM> consulta360VLVariante(DataTable dt, ValidaTramaBM validaTramaBM = null, validaTramaVM objValida = null)
        {

            var response = new SalidaTramaBaseVM();
            response.baseError.P_COD_ERR = 0;
            response.P_COD_ERR = "0";
            var index = 1;

            if (validaTramaBM != null)
            {
                var respExclusion = quotationCORE.updateCargaExclusion(validaTramaBM);
                if (respExclusion.P_COD_ERR == 1)
                {
                    response.baseError.errorList.Add(new ErroresVM() { COD_ERROR = 0, REGISTRO = index.ToString(), DESCRIPCION = respExclusion.P_MESSAGE });
                }
            }

            return await Task.FromResult(response);
        }

        [NonAction]
        //INI MEJORAS VALIDACION VL 
        public async Task<SalidaTramaBaseVM> consultaAsegurados360(DataTable dt, ValidaTramaBM validaTramaBM = null, validaTramaVM objValida = null)
        {
            var response = new SalidaTramaBaseVM();
            var listAsegurados = (from DataRow dr in dt.Rows
                                  select new clientList()
                                  {
                                      P_SFIRSTNAME = dr["SFIRSTNAME"].ToString().Trim().ToUpper(),
                                      P_SLASTNAME = dr["SLASTNAME"].ToString().Trim().ToUpper(),
                                      P_SLASTNAME2 = dr["SLASTNAME2"].ToString().Trim().ToUpper(),
                                      P_NIDDOC_TYPE = String.IsNullOrEmpty(dr["NIDDOC_TYPE_BENEFICIARY"].ToString()) ? dr["NIDDOC_TYPE"].ToString() : dr["NIDDOC_TYPE_BENEFICIARY"].ToString(),
                                      P_SIDDOC = String.IsNullOrEmpty(dr["SIDDOC_BENEFICIARY"].ToString()) ? !String.IsNullOrEmpty(dr["SIDDOC"].ToString()) ? dr["SIDDOC"].ToString().Trim().PadLeft(8, '0') : null : dr["SIDDOC_BENEFICIARY"].ToString().Trim().PadLeft(8, '0'),
                                      P_NUSERCODE = dr["NUSERCODE"].ToString(),
                                      P_DBIRTHDAT = dr["DBIRTHDAT"].ToString(),
                                      P_SSEXCLIEN = dr["SSEXCLIEN"].ToString().Trim().ToUpper() == "F" ? "1" : dr["SSEXCLIEN"].ToString().Trim().ToUpper() == "M" ? "2" : "3",
                                      P_SSEXCLIEN_TRAMA = dr["SSEXCLIEN"].ToString().Trim().ToUpper(),
                                      P_SE_MAIL = dr["SE_MAIL"].ToString(),
                                      P_SPHONE = dr["SPHONE"].ToString(),
                                      P_SLEGALNAME = (dr["SLASTNAME"].ToString().Trim().ToUpper() + " " + dr["SLASTNAME2"].ToString().Trim().ToUpper()).Trim() + ", " + dr["SFIRSTNAME"].ToString().Trim().ToUpper(),
                                      P_TIPOPER = "CON",
                                      P_SMODULEC = dr["NMODULEC"].ToString(),
                                      //P_NRENTAMOUNT = String.IsNullOrEmpty(dr["NREMUNERACION"].ToString()) ? 0 : Convert.ToDouble(dr["NREMUNERACION"].ToString()), -- error de formato JTV
                                      P_NID_PROC = dr["NID_PROC"].ToString()
                                  }).ToList();

            var index = 1;
            if (validaTramaBM == null)
            {

                foreach (var item in listAsegurados)
                {
                    if (!string.IsNullOrEmpty(item.P_NIDDOC_TYPE) && !string.IsNullOrEmpty(item.P_SIDDOC))
                    {
                        var resultado = quotationDA.updateAsegReniecVL(item, objValida);

                        if (resultado.P_COD_ERR == 1)
                        {
                            response.baseError.errorList.Add(new ErroresVM() { COD_ERROR = 0, REGISTRO = index.ToString(), DESCRIPCION = resultado.P_MESSAGE });
                        }

                        index++;
                    }
                }
            }
            else
            {

                var respExclusion = quotationCORE.updateCargaExclusion(validaTramaBM);
                if (respExclusion.P_COD_ERR == 1)
                {
                    response.baseError.errorList.Add(new ErroresVM() { COD_ERROR = 0, REGISTRO = index.ToString(), DESCRIPCION = respExclusion.P_MESSAGE });
                }
            }

            response.baseError.P_COD_ERR = 0;
            response.P_COD_ERR = "0";

            return await Task.FromResult(response);
        }

        private async Task<SalidaTramaBaseVM> tramaVidaLey(DataTable dataTable, IFormFile upload, validaTramaVM objValida, ValidaTramaBM validaTramaBM, long maxTrama, bool tramaCab)
        {
            var response = new SalidaTramaBaseVM();
            var valTrama = "Error Validacion Trama VL";
            try
            {
                int count = 0;
                int cantidadTrabajadores = 0;
                bool variablePD = await new QuotationCORE().validateDataQuality(objValida.codRamo) == 1;
                var response1 = tramaCab ? await new QuotationDA().spGetTramaDtable(objValida.codProceso) : new QuotationCORE().prepareDataTable(upload, dataTable, objValida, ref cantidadTrabajadores, ref count, ref response);
                var respMasiva = variablePD ? new QuotationCORE().ObtenerValidacionTramaM(objValida.codProceso, Convert.ToInt32(objValida.codRamo), Convert.ToInt32(objValida.codProducto)) : new SalidaErrorBaseVM() { P_NVAL_TRAMA_MASIVA = 0 };

                if (maxTrama == -1 || count <= maxTrama)
                {
                    if (response1 != null)
                    {
                        //INI MEJORAS VALIDACION VL 
                        #region Validaciones Calidad de datos
                        var errorList = tramaCab && respMasiva.P_NVAL_TRAMA_MASIVA == 1 ? new InsuredDataQuality() : await validateDateQualityVL(objValida, validaTramaBM, response1, variablePD, respMasiva.P_NVAL_TRAMA_MASIVA);
                        tramaCab = objValida.flagNoCC == 1 ? true : tramaCab;
                        respMasiva.P_NVAL_TRAMA_MASIVA = objValida.flagNoCC == 1 ? 0 : respMasiva.P_NVAL_TRAMA_MASIVA;
                        if (tramaCab || variablePD)
                        {
                            validateInsured(validaTramaBM, ref errorList, variablePD, respMasiva.P_NVAL_TRAMA_MASIVA, tramaCab);
                            new QuotationDA().updateCatEdadVL(objValida);
                        }
                        #endregion

                        response.P_COD_ERR = errorList.P_NCOD_ERROR.ToString();
                        response.P_MESSAGE = errorList.P_SMESSAGE;
                        response.P_FLAG_EXC = errorList.P_FLAG_EXC; //recuperando flag de excedente
                        response.NIDPROC = objValida.codProceso;
                        response.P_FLAG_TOPE = errorList.P_FLAG_TOPE; //AVS - SVL-85 MEJORA VL
                        response.P_CALIDAD = variablePD && respMasiva.P_NVAL_TRAMA_MASIVA == 0 ? 2 : (tramaCab ? 2 : 0);

                        if (tramaCab || variablePD && respMasiva.P_NVAL_TRAMA_MASIVA == 0)
                        {
                            if (response.P_COD_ERR == "0")
                            {
                                if (errorList.insuredErrorList.Count == 0)
                                {
                                    getDetailInfoTrame(validaTramaBM, objValida, ref response, 1);

                                    if (validaTramaBM.NTYPE_TRANSAC == "8")
                                    {
                                        new CalidadDatosController().manageEndosoDataQuality(objValida, errorList, ref response);
                                    }
                                    LogControl.save("tramaVidaLey", JsonHelper.Serialize(response), "2");
                                }
                                else
                                {
                                    new CalidadDatosController().manageErrorDataQualityVL(response1, objValida, errorList, ref response);

                                    if (response.P_COD_ERR == "0")
                                    {
                                        new CalidadDatosController().generateExcelDataQuality(objValida, ref response);
                                    }
                                    else
                                    {
                                        new QuotationCORE().InsertLog(Convert.ToInt64(objValida.nroCotizacion), "01 - " + valTrama, "tramaVidaLey", null, JsonHelper.Serialize(response), objValida.codProceso);
                                    }
                                }
                            }
                            else
                            {
                                new QuotationCORE().InsertLog(Convert.ToInt64(objValida.nroCotizacion), "02 - " + valTrama, "tramaVidaLey", null, JsonHelper.Serialize(response), objValida.codProceso);
                            }
                        }
                    }
                    else
                    {
                        response.P_MESSAGE = response.P_COD_ERR == "3" ? response.P_MESSAGE : string.Format("Hubo un error al guardar los asegurados: {0}", response.P_MESSAGE);
                        response.P_COD_ERR = "1";
                        response.P_CALIDAD = 2;
                        new QuotationCORE().InsertLog(Convert.ToInt64(objValida.nroCotizacion), "03 - " + valTrama, "tramaVidaLey", null, JsonHelper.Serialize(response), objValida.codProceso);
                    }
                }
                else
                {
                    response.P_COD_ERR = "1";
                    response.P_MESSAGE = "La cantidad de asegurados enviada superar a máximo configurado -> " + maxTrama;
                    new QuotationCORE().InsertLog(Convert.ToInt64(objValida.nroCotizacion), "04 - " + valTrama, "tramaVidaLey", null, JsonHelper.Serialize(response), objValida.codProceso);
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.Message;
                LogControl.save("tramaVidaLey", ex.ToString(), "3");

                new QuotationCORE().InsertLog(Convert.ToInt64(objValida.nroCotizacion), "05 - " + valTrama, "tramaVidaLey", null, ex.ToString(), objValida.codProceso);
            }

            return response;
        }

        [NonAction]
        public async Task<InsuredDataQuality> validateDateQuality(validaTramaVM objValida, ValidaTramaBM validaTramaBM, DataTable dtable, bool variablePD = true, int validaTramaMasiva = 0)
        {
            var response = new InsuredDataQuality();
            var response360 = new SalidaTramaBaseVM();

            if (variablePD)
            {
                if (validaTramaBM.NTYPE_TRANSAC == "3")
                {
                    response = await updateCargaExclusion(validaTramaBM);
                }
                else
                {
                    if (validaTramaMasiva == 0)
                    {
                        response = await new CalidadDatosController().validateDataQuality(dtable, objValida);
                    }
                }
            }
            else
            {
                response360 = validaTramaBM.NTYPE_TRANSAC == "3" ? await consultaAsegurados360(dtable, validaTramaBM, objValida) : await consultaAsegurados360(dtable, objValida: objValida);
                response = await GetResponse360(response360);
            }

            LogControl.save("tramaVidaLey-juan", JsonHelper.Serialize(response), "2");
            return response;
        }

        [NonAction]
        public async Task<InsuredDataQuality> validateDateQualityVL(validaTramaVM objValida, ValidaTramaBM validaTramaBM, DataTable dtable, bool variablePD = true, int validaTramaMasiva = 0)
        {
            var response = new InsuredDataQuality();
            var response360 = new SalidaTramaBaseVM();
            response.P_NCOD_ERROR = 0;

            if (variablePD)
            {
                if (validaTramaBM.NTYPE_TRANSAC == "3")
                {
                    response = await updateCargaExclusion(validaTramaBM);
                    objValida.flagNoCC = response.P_NCOD_ERROR == 1 ? 1 : objValida.flagNoCC;
                }

                if (response.P_NCOD_ERROR == 0)
                {
                    if (validaTramaMasiva == 1)
                    {
                        var table = JsonHelper.Serialize(dtable);
                        var resp = await new QuotationDA().InsertTramaAsegurados(objValida.codProceso, Convert.ToInt32(objValida.codRamo), "Plataforma-DEV", Convert.ToInt32(objValida.codUsuario), table, 1, 1);

                        if (resp.P_COD_ERR == 1)
                        {
                            LogControl.save("spInsCabAsegurados", JsonHelper.Serialize(resp), "3");
                        }
                    }
                    else if (validaTramaMasiva == 0)
                    {
                        response = await new CalidadDatosController().validateDataQuality(dtable, objValida);
                    }
                }
            }
            else
            {
                response360 = validaTramaBM.NTYPE_TRANSAC == "3" ? await consulta360VLVariante(dtable, validaTramaBM, objValida) : await consulta360VLVariante(dtable, objValida: objValida);
                response = await GetResponse360(response360);

                var reniecStatus = await new QuotationDA().GetReniecStatus(Convert.ToInt32(objValida.codRamo));
                reniecStatus.P_RESPUESTA = objValida.flagVal == 1 ? 0 : reniecStatus.P_RESPUESTA;

                if (reniecStatus.P_RESPUESTA == 1)
                {
                    var table = JsonHelper.Serialize(dtable);
                    var asegCab = await new QuotationDA().InsertTramaAsegurados(objValida.codProceso, Convert.ToInt32(objValida.codRamo), "Plataforma-DEV", Convert.ToInt32(objValida.codUsuario), table, 2, 8);

                    if (asegCab.P_COD_ERR == 1)
                    {
                        LogControl.save("spInsCabAsegurados", JsonHelper.Serialize(asegCab), "3");
                    }
                }
                else
                {
                    response.flagReniec = 1;
                    objValida.flagVal = 1;
                    objValida.flagNoCC = 1;
                }

                if (objValida.flagVal == 1)
                {
                    var obj = new ReniecUdp
                    {
                        P_NIDPROC = objValida.codProceso,
                        P_NBRANCH = objValida.codRamo,
                        P_NPRODUCT = objValida.codProducto,
                        P_NUSERCODE = objValida.codUsuario
                    };

                    await new QuotationDA().UdpReniecCliente(obj);
                }
            }

            LogControl.save("tramaVidaLey-juan", JsonHelper.Serialize(response), "2");
            return response;
        }

        private async Task<InsuredDataQuality> GetResponse360(SalidaTramaBaseVM response360)
        {
            var response = new InsuredDataQuality();

            response.P_NCOD_ERROR = Convert.ToInt32(response360.P_COD_ERR.ToString());
            response.P_SMESSAGE = response360.P_MESSAGE;
            response.P_FLAG_EXC = response360.P_FLAG_EXC;
            response.changeList = response360.baseError.changeList;

            foreach (var item in response360.baseError.errorList)
            {
                //if (new string[] { "1", "2", "3" }.Contains(response360.baseError.P_COD_ERR.ToString()))
                //{
                var error = new ErrorDataQuality();
                error.NID_REG = string.Empty;
                error.SERROR_TYPE = "ERROR";
                error.SERROR_MESSAGE = item.SMENSAJE;
                error.SFIRSTNAME_FIX = string.Empty;
                error.SLASTNAME_FIX = string.Empty;
                error.SLASTNAME2_FIX = string.Empty;
                error.SSEXCLIEN_FIX = string.Empty;
                error.DBIRTHDAT_FIX = string.Empty;
                response.insuredErrorList.Add(error);
                //}
            }

            return await Task.FromResult(response);
        }

        private void getDetailInfoTrame(ValidaTramaBM validaTramaBM, validaTramaVM objValida, ref SalidaTramaBaseVM response, int FlagPD = 0)
        {
            bool newTarifario = false;
            int isRateProposal = 0;
            bool flagRMV = false;

            SharedDA sharedDA = new SharedDA();

            newTarifario = quotationCORE.ValidateCotizador(validaTramaBM.NID_COTIZACION, Convert.ToInt32(validaTramaBM.P_NBRANCH), Convert.ToInt32(validaTramaBM.P_NPRODUCT), Convert.ToInt32(validaTramaBM.NTYPE_TRANSAC));
            flagRMV = quotationCORE.GetFlagRMV();

            if (newTarifario && FlagPD == 1)
            {
                var TasaPropuesta = validaTramaBM.P_JTASAS;

                if (TasaPropuesta.Count > 0 && TasaPropuesta.Any(item => item.P_TASA != 0))
                {
                    isRateProposal = 1;
                }

                quotationCORE.getCalculosPrima(validaTramaBM, ref response, isRateProposal);
            }
            else
            {
                if (validaTramaBM.NTYPE_TRANSAC == "3")
                {
                    quotationCORE.getDetail(objValida, ref response);
                    quotationCORE.getDetailAmount(objValida, ref response);
                }
                else
                {
                    if (validaTramaBM.NTYPE_TRANSAC == "8")
                    {
                        quotationCORE.readInfoTramaEndoso(validaTramaBM, ref response);
                    }
                    else
                    {
                        quotationCORE.readInfoTrama(validaTramaBM, ref response);
                        quotationCORE.readInfoTramaDetail(validaTramaBM, ref response);
                        quotationCORE.readInfoPlanVL(validaTramaBM, response, ref response);
                    }
                }
            }

            response.RMV.FlagRMV = 0;
            if (flagRMV)
            {
                int profile = int.TryParse(objValida.profile, out int result) ? result : 0;
                if (profile == 0 && objValida.datosPoliza != null)
                {
                    profile = int.TryParse(objValida.datosPoliza.codTipoPerfil, out result) ? result : 0;
                }
                RMVBM request = new RMVBM
                {
                    NBRANCH = Convert.ToInt32(validaTramaBM.P_NBRANCH),
                    NPRODUCT = Convert.ToInt32(validaTramaBM.P_NPRODUCT),
                    NIDPROFILE = profile,
                    NTIP_RENOV = Convert.ToInt32(validaTramaBM.NTIP_RENOV),
                    NPAYFREQ = Convert.ToInt32(validaTramaBM.NPAYFREQ),
                    NID_PROC = validaTramaBM.NID_PROC
                    //--INI <SD-85936 - 12/06/2026>--
                    ,
                    SCLIENT_CONTR = objValida.SCLIENT_CONTR
                   ,
                    SJSONAMOUNT = JsonHelper.Serialize(response.amountDetailTotalList),
                    NPOLICY = validaTramaBM.P_NPOLICY,
                    NID_COTIZACION = validaTramaBM.NID_COTIZACION,
                    NTYPE_TRANSAC = validaTramaBM.NTYPE_TRANSAC,
                    NTYPE_END = validaTramaBM.TYPE_ENDOSO
                    //--FIN <SD-85936 - 12/06/2026>--
                };
                // Obtener flagRMV y lista de tipos 
                response.RMV = quotationCORE.GetRMV(request);
                //--INI <SD-85936 - 12/06/2026> --
                quotationCORE.getValRMV(request, ref response);
                //--FIN <SD-85936 - 12/06/2026>--
            }
        }

        private void validateInsured(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true, int validaTramaMasiva = 0, bool tramaCab = false)
        {
            if (errorList.P_NCOD_ERROR == 0)
            {
                if (tramaCab && validaTramaMasiva == 1)
                {
                    quotationDA.listTramaError(validaTramaBM, ref errorList, variablePD, validaTramaMasiva);
                }
                else
                {
                    if (validaTramaBM.NTYPE_TRANSAC == "8")
                    {
                        quotationCORE.ValidateTramaEndosoVL(validaTramaBM, ref errorList, variablePD, validaTramaMasiva);
                        if (errorList.P_NCOD_ERROR != 0)
                        {
                            return;
                        }
                    }
                    else
                    {
                        quotationCORE.ValidateTramaVL(validaTramaBM, ref errorList, variablePD, validaTramaMasiva);
                    }

                    if (variablePD && validaTramaMasiva == 1)
                    {
                        quotationCORE.UpdateClientHomolog(validaTramaBM.NID_PROC);
                        quotationCORE.UpdateTramaAsegurados(validaTramaBM.NID_PROC);
                    }
                }
            }
        }

        [NonAction]
        public async Task<InsuredDataQuality> updateCargaExclusion(ValidaTramaBM validaTramaBM)
        {
            var response = new InsuredDataQuality() { P_NCOD_ERROR = 0, P_SMESSAGE = "Validado correctamente" };

            try
            {
                var resExclusion = quotationCORE.updateCargaExclusion(validaTramaBM);

                if (resExclusion.P_COD_ERR == 1)
                {
                    response.P_NCOD_ERROR = 1;
                    response.P_SMESSAGE = resExclusion.P_MESSAGE;
                    response.insuredErrorList.Add(new ErrorDataQuality() { NID_REG = "1", SERROR_TYPE = "ERROR", SERROR_MESSAGE = resExclusion.P_MESSAGE });
                }
            }
            catch (Exception ex)
            {
                response.P_NCOD_ERROR = 1;
                response.P_SMESSAGE = ex.ToString();
            }

            return await Task.FromResult(response);
        }

        private DataTable prepareDataTableVidaLey(DataTable dataTable, validaTramaVM objValida, ref int countTrama)
        {
            int rowsExcel = Convert.ToInt32(ELog.obtainConfig("rows" + objValida.codRamo));
            Regex regex = new Regex("\\s+");

            DataTable dt = new DataTable();
            dt.Columns.Add("NID_COTIZACION");
            dt.Columns.Add("NID_PROC");
            dt.Columns.Add("SFIRSTNAME");
            dt.Columns.Add("SLASTNAME");
            dt.Columns.Add("SLASTNAME2");
            dt.Columns.Add("NMODULEC");
            dt.Columns.Add("NNATIONALITY");
            dt.Columns.Add("NIDDOC_TYPE");
            dt.Columns.Add("SIDDOC");
            dt.Columns.Add("DBIRTHDAT");
            dt.Columns.Add("NREMUNERACION");
            dt.Columns.Add("NIDCLIENTLOCATION");
            dt.Columns.Add("NCOD_NETEO");
            dt.Columns.Add("NUSERCODE");
            dt.Columns.Add("SSTATREGT");
            dt.Columns.Add("SCOMMENT");
            dt.Columns.Add("NID_REG");
            dt.Columns.Add("SSEXCLIEN");
            dt.Columns.Add("NACTION", typeof(int));
            dt.Columns.Add("SROLE");
            dt.Columns.Add("SCIVILSTA");
            dt.Columns.Add("SSTREET");
            dt.Columns.Add("SPROVINCE");
            dt.Columns.Add("SLOCAL");
            dt.Columns.Add("SMUNICIPALITY");
            dt.Columns.Add("SE_MAIL");
            dt.Columns.Add("SPHONE_TYPE");
            dt.Columns.Add("SPHONE");
            dt.Columns.Add("NIDDOC_TYPE_BENEFICIARY");
            dt.Columns.Add("SIDDOC_BENEFICIARY");
            dt.Columns.Add("TYPE_PLAN");
            dt.Columns.Add("PERCEN_PARTICIPATION");
            dt.Columns.Add("SRELATION");
            dt.Columns.Add("SAPE_CASADA");
            dt.Columns.Add("SLASTNAME2CONCAT");
            dt.Columns.Add("SCLIENT");
            dt.Columns.Add("NCERTIF_CLI");
            dt.Columns.Add("SCREDITNUM");
            dt.Columns.Add("DINIT_CRE");
            dt.Columns.Add("DEND_CRE");
            dt.Columns.Add("NAMOUNT_CRE");
            dt.Columns.Add("NAMOUNT_ACT");
            dt.Columns.Add("NQ_QUOT");
            dt.Columns.Add("NTYPPREMIUM");
            dt.Columns.Add("NPREMIUMN");
            dt.Columns.Add("NIGV");
            dt.Columns.Add("NDE");
            dt.Columns.Add("NPREMIUM");
            dt.Columns.Add("NIDDOC_TYPE_CONT");
            dt.Columns.Add("SIDDOC_CONT");
            dt.Columns.Add("NPHONE_TYPE");
            dt.Columns.Add("SRANGO_EDAD");
            dt.Columns.Add("NGRADO");

            while (rowsExcel < dataTable.Rows.Count)
            {
                //if (dataTable.Rows[rowsExcel][5].ToString().Trim() != "" &&
                //   dataTable.Rows[rowsExcel][3].ToString().Trim() != "" &&
                //   dataTable.Rows[rowsExcel][1].ToString().Trim() != "" &&
                //   dataTable.Rows[rowsExcel][2].ToString().Trim() != ""
                //)
                //if (dataTable.Rows[rowsExcel][1].ToString().Trim() != "" &&
                //   dataTable.Rows[rowsExcel][2].ToString().Trim() != "")
                //{
                countTrama++;
                DataRow dr = dt.NewRow();
                dr["NID_COTIZACION"] = null;
                dr["NID_PROC"] = objValida.codProceso;
                dr["SFIRSTNAME"] = dataTable.Rows[rowsExcel][5].ToString().Trim() == "" ? null : regex.Replace(dataTable.Rows[rowsExcel][5].ToString().Trim(), " ");
                dr["SLASTNAME"] = dataTable.Rows[rowsExcel][3].ToString().Trim() == "" ? null : regex.Replace(dataTable.Rows[rowsExcel][3].ToString().Trim(), " ");
                dr["SLASTNAME2"] = dataTable.Rows[rowsExcel][4].ToString().Trim() == "" ? null : regex.Replace(dataTable.Rows[rowsExcel][4].ToString().Trim(), " ");
                dr["NMODULEC"] = dataTable.Rows[rowsExcel][8].ToString().Trim().ToUpper() == "" ? "" : dataTable.Rows[rowsExcel][8].ToString().Trim().ToUpper();
                dr["NNATIONALITY"] = dataTable.Rows[rowsExcel][14].ToString().Trim() == "" ? "" : dataTable.Rows[rowsExcel][14].ToString().Trim();
                dr["NIDDOC_TYPE"] = dataTable.Rows[rowsExcel][1].ToString().Trim() == "" ? "" : dataTable.Rows[rowsExcel][1].ToString().Trim();
                // dr["SIDDOC"] = dataTable.Rows[rows][2].ToString().Trim() == "" ? null : dataTable.Rows[rows][2].ToString().Trim();
                dr["SIDDOC"] = dataTable.Rows[rowsExcel][2].ToString().Trim() == "" ? null : dataTable.Rows[rowsExcel][1].ToString().Trim().ToUpper() == "DNI" && dataTable.Rows[rowsExcel][2].ToString().Trim().Length == 7 ? dataTable.Rows[rowsExcel][2].ToString().Trim().PadLeft(8, '0') : dataTable.Rows[rowsExcel][2].ToString().Trim();
                var fechav = dataTable.Rows[rowsExcel][7].ToString().Trim().Split(' ').ToList();
                var fnacimientov = fechav.Count() == 1 ? fechav[0] : Convert.ToDateTime(dataTable.Rows[rowsExcel][7].ToString()).ToString("dd/MM/yyyy");
                string fecha = IsDate(dataTable.Rows[rowsExcel][7].ToString().Trim()) ? fnacimientov : dataTable.Rows[rowsExcel][7].ToString().Trim();
                dr["DBIRTHDAT"] = dataTable.Rows[rowsExcel][7].ToString().Trim() == "" ? objValida.fechaActual?.ToShortDateString() : fecha;
                dr["NREMUNERACION"] = dataTable.Rows[rowsExcel][9].ToString().Trim() == "" ? "0" : dataTable.Rows[rowsExcel][9].ToString().Trim();
                dr["SE_MAIL"] = dataTable.Rows[rowsExcel][10].ToString().Trim() == "" ? null : dataTable.Rows[rowsExcel][10].ToString().Trim();
                dr["SPHONE_TYPE"] = dataTable.Rows[rowsExcel][11].ToString().Trim() == "" ? null : "Celular";
                dr["SPHONE"] = dataTable.Rows[rowsExcel][11].ToString().Trim() == "" ? null : dataTable.Rows[rowsExcel][11].ToString().Trim();
                dr["NIDCLIENTLOCATION"] = dataTable.Rows[rowsExcel][12].ToString().Trim() == "" ? "" : dataTable.Rows[rowsExcel][12].ToString().Trim();
                dr["NCOD_NETEO"] = dataTable.Rows[rowsExcel][13].ToString().Trim() == "" ? "" : dataTable.Rows[rowsExcel][13].ToString().Trim();
                dr["NUSERCODE"] = objValida.codUsuario.Trim();
                dr["SSTATREGT"] = "1";
                dr["SCOMMENT"] = null;
                dr["NID_REG"] = countTrama.ToString();
                dr["SSEXCLIEN"] = dataTable.Rows[rowsExcel][6].ToString().Trim() == "" ? null : dataTable.Rows[rowsExcel][6].ToString().Trim();
                dr["NACTION"] = objValida.flagPolizaEmision.HasValue ? (object)objValida.flagPolizaEmision.Value : DBNull.Value;
                dr["NIDDOC_TYPE_BENEFICIARY"] = null;
                dr["SIDDOC_BENEFICIARY"] = null;
                dr["SRANGO_EDAD"] = quotationDA.GetRangoEdad(dataTable.Rows[rowsExcel][7].ToString().Trim() == "" ? objValida.fechaActual?.ToShortDateString() : fecha);
                rowsExcel++;
                dt.Rows.Add(dr);
                //}
                //else
                //{
                //   break;
                //}

            }

            return dt;
        }

        [NonAction]
        public bool IsDate(string inputDate)
        {
            bool isDate = true;
            string[] formats = { "dd/mm/yyyy", "dd/mm/yyyy HH:mm:ss" };
            //DateTime date;
            try
            {

                //DateTime dateValue;
                Convert.ToDateTime(inputDate).ToShortDateString();
            }
            catch
            {
                isDate = false;
            }
            return isDate;
        }

        /// <summary>
        /// Obtiene el catálogo de planes configurados y aplicables para una cotización en base a sus parámetros.
        /// </summary>
        /// <param name="data">Objeto con los parámetros de ramo, producto y moneda.</param>
        /// <returns>Retorna la lista de planes de seguro disponibles.</returns>
        [Route("GetPlan")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<PlanVM> GetPlanList([FromBody] PlanBM data)
        {
            var response = quotationCORE.GetPlansList(data);
            return response;
        }

        /// <summary>
        /// Actualiza el estado de una cotización de Vida Ley tras la evaluación del área técnica (Aprobado o Rechazado).
        /// </summary>
        /// <remarks>
        /// Se encarga de procesar los nuevos topes, primas y tasas establecidas por técnica, y lanza un proceso asíncrono para notificar al broker e integrar con el sistema Core/Devmente.
        /// </remarks>
        /// <param name="request">Objeto con las configuraciones comerciales actualizadas por el suscriptor.</param>
        /// <param name="taskQueue">Cola de tareas en segundo plano.</param>
        /// <returns>Retorna el código de respuesta indicando si el proceso asíncrono inició correctamente.</returns>
        [Route("UpdateStatusQuotationVidaLey")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<IActionResult> UpdateStatusQuotationVL([FromBody] Model.Request.UpdateStatusQuotationRequest request, [FromServices] IBackgroundTaskQueue taskQueue)
        {
            if (request == null)
            {
                RegistrarTrazaFlujo("900 - [Request Nulo]", "Solicitud vacía recibida", nivel: NivelTraza.Warning);
                return BadRequest(new { success = false, messageError = "La solicitud no contiene un cuerpo de datos válido." });
            }

            var nroCotStr = request.NroCotizacion?.ToString() ?? "0";
            var flag_vl = quotationCORE.GetParamConfig("FLAG_NEW_SEND_QUOT_VL");
            var sw = System.Diagnostics.Stopwatch.StartNew();
            QuotationContext data = null;

            try
            {
                data = new QuotationContext(request);
                data.NidProc = quotationCORE.GetProcessCodePD(data.NroStr);
            }
            catch (Exception ex)
            {
                RegistrarTrazaFlujo(paso: "901 - [Error Contexto]", detalle: "Fallo al inicializar contexto de cotización", nroCotizacionFallback: nroCotStr, nivel: NivelTraza.Error, ex: ex);
                return HandleGlobalException(null, ex, request);
            }

            try
            {
                RegistrarTrazaFlujo(paso: "01 - TECNICA - Inicio Proceso", detalle: $"Rama={(flag_vl == "1" ? "CORE_VL" : "LEGACY")} | Estado={request.Estado} | Usuario={request.UsuarioAprobador} | Opcion={request.opcion} | Coberturas={request.Coberturas?.Count ?? 0}", 
                                    ctx: data, destino: DestinoTraza.Ambos);

                if (flag_vl == "1")
                {
                    return await UpdStatusQuotationVL(data, taskQueue);   
                }

                quotationCORE.InsStatusQuotationTeq(request.NroCotizacion, data.SerializedRequest);

                if (!ValidarYPrepararEjecucion(data, out var userCode, out var resultDelete, out var actionResult))
                {
                    return actionResult;
                }

                return await ExecuteAsyncProcessing(data, userCode, resultDelete, taskQueue);
            }
            catch (Exception ex)
            {
                return HandleGlobalException(data, ex, request);
            }
            finally
            {
                RegistrarTrazaFlujo(paso: "FIN - [Fin Petición HTTP]", detalle: "Petición procesada exitosamente", ctx: data, nroCotizacionFallback: nroCotStr, elapsedMs: sw.ElapsedMilliseconds);
            }
        }

        /// <summary>
        /// Ejecuta todas las validaciones previas y operaciones preliminares requeridas antes del despacho asíncrono.
        /// </summary>
        private bool ValidarYPrepararEjecucion(QuotationContext ctx, out string userCode, out GenericResponseVM resultDelete, out IActionResult actionResult)
        {
            userCode = null;
            resultDelete = null;
            actionResult = null;

            // 1. Validación de Modelo
            if (!ModelState.IsValid)
            {
                var modelErrors = ModelState.Values
                    .SelectMany(s => s.Errors)
                    .Select(e => e.ErrorMessage)
                    .Where(e => !string.IsNullOrEmpty(e))
                    .ToList();

                string msgErrores = string.Join(" | ", modelErrors);
                RegistrarTrazaFlujo("901 - TECNICA - Modelo Invalido", msgErrores, ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, statusTeq: 1, detalleTeq: $"Error modelo // {JsonHelper.Serialize(modelErrors)}");
                actionResult = Ok(new { success = false, quotationNumber = ctx.Request.NroCotizacion, errors = modelErrors });
                return false;
            }

            // 2. Estado de la Cotización
            if (!quotationCORE.ValEstadoCotizacion(ctx.Request.NroCotizacion))
            {
                RegistrarTrazaFlujo("902 - TECNICA - Cotizacion Procesada", "La cotización ya se encuentra aprobada / rechazada.", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, statusTeq: 1, 
                                    detalleTeq: "Error estado // La cotización ya se encuentra aprobada / rechazada. SP_VAL_STATE_COT");
                actionResult = Ok(new { success = true, quotationNumber = ctx.Request.NroCotizacion, errors = new[] { "La cotización ya se encuentra aprobada / rechazada." } });
                return false;
            }

            // 3. Tipo de Transacción
            int opcion = int.TryParse(ctx.Request.opcion, out var op) ? op : 0;
            if (!quotationCORE.ValTransaccionCotizacion(ctx.Request.NroCotizacion, opcion))
            {
                RegistrarTrazaFlujo("903 - TECNICA - Transaccion Invalida", "El Tipo de transacción no puede ser cambiando, debido a que la transaccion es incorrecta.", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, 
                                    statusTeq: 1, detalleTeq: "El Tipo de transacción no puede ser cambiando, debido a que la transaccion es incorrecta. SP_VAL_TIPO_COT");
                actionResult = Ok(new { success = false, quotationNumber = ctx.Request.NroCotizacion, errors = new[] { "El Tipo de transacción no puede ser cambiando, debido a que la transaccion es incorrecta." } });
                return false;
            }

            // 4. Job en Progreso
            if (quotationCORE.ValJobInProgress(ctx.Request.NroCotizacion))
            {
                RegistrarTrazaFlujo("904 - TECNICA - Trabajo En Progreso", "La cotización ya se encuentra procesandose.", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, statusTeq: 5);
                actionResult = Ok(new { success = true, quotationNumber = ctx.Request.NroCotizacion, errors = new[] { "La cotización ya se encuentra procesandose." } });
                return false;
            }

            // 5. Validación de Usuario
            userCode = quotationCORE.GetCodeuserByUsername(ctx.Request.UsuarioAprobador);

            if (string.IsNullOrEmpty(userCode))
            {
                RegistrarTrazaFlujo("905 - TECNICA - Usuario No Encontrado", "No se encontró usuario relacionado en la base de datos.", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, statusTeq: 1, 
                                    detalleTeq: "Error usuario // No se encontró usuario relacionado en la base de datos.");
                actionResult = Ok(new { success = false, quotationNumber = ctx.Request.NroCotizacion, errors = new[] { "No se encontró usuario relacionado en la base de datos." } });
                return false;
            }

            RegistrarTrazaFlujo("01.5 - TECNICA - Validación Usuario", "Usuario validado correctamente", ctx: ctx, destino: DestinoTraza.SoloSerilog, statusTeq: 5, detalleTeq: "Eliminación coberturas correcto // codigo de usuario obtenido correctamente");

            // 6. Eliminación Preliminar de Coberturas
            string rejectedStatus = ELog.obtainConfig("RejectedStatusQuotationVL")?.ToString() ?? "11";
            resultDelete = ctx.Request.Estado != rejectedStatus ? quotationCORE.DeleteQuotationCover(ctx.NroInt) : new GenericResponseVM { ErrorCode = 0 };

            if (resultDelete.ErrorCode != 0)
            {
                RegistrarTrazaFlujo("906 - TECNICA - Error Coberturas", "No se pudo eliminar las coberturas correctamente.", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, statusTeq: 2, 
                                    detalleTeq: $"Error coberturas // {JsonHelper.Serialize(resultDelete)}");
                actionResult = Ok(new { success = false, quotationNumber = ctx.Request.NroCotizacion, errors = new[] { "No se pudo eliminar las coberturas correctamente." } });
                return false;
            }

            RegistrarTrazaFlujo("01.5 - TECNICA - Eliminacion Coberturas", "Eliminación ejecutada exitosamente", ctx: ctx, destino: DestinoTraza.SoloBaseDatos);

            return true;
        }

        public enum DestinoTraza
        {
            SoloSerilog = 1,
            SoloBaseDatos = 2,
            Ambos = 3
        }

        public enum NivelTraza
        {
            Info = 1,
            Warning = 2,
            Error = 3
        }

        /// <summary>
        /// Centraliza la observabilidad triple del flujo Vida Ley: Serilog estructurado, 
        /// LogControl legacy y persistencia en Oracle (TBL_PD_LOG_AUTH).
        /// </summary>
        [NonAction]
        public void RegistrarTrazaFlujo(string paso, string detalle, QuotationContext ctx = null, DestinoTraza destino = DestinoTraza.SoloSerilog, NivelTraza nivel = NivelTraza.Info, string jsonParametros = null, int? statusTeq = null, string detalleTeq = null, 
            string nroCotizacionFallback = null, string nidProcFallback = null, long? elapsedMs = null, string endpoint = "UpdateStatusQuotationVidaLey", Exception ex = null, bool incluirLogControl = true)
        {
            string nroCot = ctx?.NroStr ?? nroCotizacionFallback ?? "0";
            string nidProc = ctx?.NidProc ?? nidProcFallback ?? string.Empty;
            long nroCotLong = ctx?.NroLong ?? (long.TryParse(nroCot, out var l) ? l : 0);
            string jsonBody = jsonParametros ?? ctx?.SerializedRequest ?? string.Empty;

            try
            {
                // 1. Serilog estructurado
                if (destino is DestinoTraza.Ambos or DestinoTraza.SoloSerilog)
                {
                    var logger = ctx != null ? ctx.FlowLog : VidaLeyFlowLog.For(nroCot, nidProc);
                    string mensajeSerilog = elapsedMs.HasValue ? $"{paso}: {detalle} ({elapsedMs.Value} ms)" : $"{paso}: {detalle}";

                    switch (nivel)
                    {
                        case NivelTraza.Error:
                            if (ex != null) logger.Error(ex, "{Paso} - {Detalle}", paso, mensajeSerilog);
                            else logger.Error("{Paso} - {Detalle}", paso, mensajeSerilog);
                            break;
                        case NivelTraza.Warning:
                            logger.Warning("{Paso} - {Detalle}", paso, mensajeSerilog);
                            break;
                        case NivelTraza.Info:
                        default:
                            logger.Information("{Paso} - {Detalle}", paso, mensajeSerilog);
                            break;
                    }
                }

                // 2. LogControl legacy en disco
                if (incluirLogControl)
                {
                    string typeLog = nivel switch
                    {
                        NivelTraza.Error => "3",
                        NivelTraza.Warning => "2",
                        _ => "1"
                    };

                    string detalleLogControl = ex != null ? $"{paso} - {detalle}\nException: {ex}" : $"{paso} - {detalle}";
                    LogControl.save(endpoint, detalleLogControl, typeLog);
                }
            }
            catch
            {
                // Failsafe: La auditoría jamás debe interrumpir el flujo del negocio
            }

            try
            {
                if (destino is DestinoTraza.Ambos or DestinoTraza.SoloBaseDatos && nroCotLong > 0)
                {
                    quotationCORE.InsertLog(cotizacion: nroCotLong, proceso: paso, url: endpoint, parametros: jsonBody, resultados: detalle, nid_proc: nidProc);
                }

                if (statusTeq.HasValue && !string.IsNullOrEmpty(nroCot) && nroCot != "0")
                {
                    quotationCORE.UpdStatusQuotationTeq(nroCot, statusTeq.Value, detalleTeq ?? detalle);
                }
            }
            catch (Exception exDbLog)
            {
                VidaLeyFlowLog.For(nroCot, nidProc).Error(exDbLog, "Fallo al persistir traza en BD para el paso {Paso}", paso);
                LogControl.save("RegistrarTrazaFlujo", exDbLog.ToString(), "3");
            }
        }

        [NonAction]
        public async Task<GenericResponseVM> updateStatusVL(Model.Request.UpdateStatusQuotationRequest request, bool flag)
        {
            if (flag) return await UpdStatusVL(request).ConfigureAwait(false);

            var resp = new GenericResponseVM();
            var ctx = new QuotationContext(request) { NidProc = request.NidProc };
            var swTotal = System.Diagnostics.Stopwatch.StartNew();
            var swStep = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                RegistrarTrazaFlujo("ASYNC-INI", "Inicio de proceso asíncrono (Rama LEGACY)", ctx: ctx);
                var updateStatusQuotationBM = generateObjectUpdateFisrt(request);
                resp = ActualizarSueldosTope(updateStatusQuotationBM, ctx.NidProc);
                resp.flagRelaunch = 0;

                // 1. Validación de Sueldos Tope
                if (updateStatusQuotationBM == null || resp.ErrorCode != 0)
                {
                    RegistrarTrazaFlujo("914 - TECNICA - Error Sueldos Tope", $"ErrorCode: {resp.ErrorCode} | Message: {resp.Message}", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Error, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 2, detalleTeq: $"Error al actualizar el tope => {resp.Message}");
                    return resp;
                }

                RegistrarTrazaFlujo("06 - TECNICA - Sueldos Tope Actualizados", "Sueldos tope actualizados correctamente", ctx: ctx, destino: DestinoTraza.Ambos, jsonParametros: JsonHelper.Serialize(resp), elapsedMs: swStep.ElapsedMilliseconds);

                // 2. Actualización de Coberturas y Negocio en Oracle
                var coberturasList = request.Coberturas is { Count: > 0 } ? request.Coberturas : null;
                swStep.Restart();
                resp = await quotationCORE.UpdateStatusQuotationVidaLey(updateStatusQuotationBM, coberturasList).ConfigureAwait(false);
                string respSerialized = JsonHelper.Serialize(resp);

                RegistrarTrazaFlujo("07 - TECNICA - Cotizacion VL Actualizada", $"Actualización completada | ErrorCode={resp.ErrorCode} | FlagRelaunch={resp.flagRelaunch}", ctx: ctx, destino: DestinoTraza.Ambos, jsonParametros: respSerialized, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 5, detalleTeq: $"Finalizacion de procedure de actualización de coberturas. Objeto Recibido = {respSerialized}");

                // 3. Relanzamiento Transaccional Modularizado
                if (resp.flagRelaunch == 1)
                {
                    resp = await EjecutarRelanzamientoCoberturas(ctx, updateStatusQuotationBM, coberturasList, swStep).ConfigureAwait(false);
                }

                resp.ErrorMessageList?.RemoveAll(m => m == "null");
                var devmenteClient = new IntegrateToDevmente();

                // 4. Integración Externa Devmente (Execute)
                if (resp.GenericFlag == 1)
                {
                    RegistrarTrazaFlujo("08 - TECNICA - Integracion Devmente Inicio", "Flag de proceso true. Iniciando integración", ctx: ctx, destino: DestinoTraza.Ambos, jsonParametros: JsonHelper.Serialize(resp), statusTeq: 5, detalleTeq: $"Flag de proceso de envio a DEVMENTE true. Inicio de proceso , {ctx.NidProc}");
                    swStep.Restart();
                    await devmenteClient.Execute(resp.Transaction, ctx.NroInt).ConfigureAwait(false);
                    RegistrarTrazaFlujo("09 - TECNICA - Devmente Execute Completado", "Llamada Execute completada exitosamente", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds);
                }

                string mensajeLog = resp.ErrorCode == 0 ? "El proceso se completó correctamente" : $"Error: {string.Join("|", resp.ErrorMessageList ?? [])}";
                RegistrarTrazaFlujo("10 - TECNICA - Integracion Devmente Fin", mensajeLog, ctx: ctx, destino: DestinoTraza.Ambos, statusTeq: 5, detalleTeq: $"Pasos finales, objeto recibido , {JsonHelper.Serialize(resp)}");

                // 5. Integración Devmente Interna (ExecuteUpdate) y Rangos
                swStep.Restart();
                await devmenteClient.ExecuteUpdate(ctx.Request, resp.ErrorCode).ConfigureAwait(false);
                quotationCORE.postInsertCatRangos("14", ctx.NroStr);
                RegistrarTrazaFlujo("11 - TECNICA - Devmente ExecuteUpdate y CatRangos", "Devmente ExecuteUpdate y CatRangos finalizados", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 5, detalleTeq: "Enviar a IntegrateToDevmente().ExecuteUpdate");

                // 6. Notificaciones Comerciales y Broker
                string rejectedStatus = ELog.obtainConfig("RejectedStatusQuotationVL")?.ToString();
                if (updateStatusQuotationBM?.Estado != rejectedStatus)
                {
                    swStep.Restart();
                    await envioCorreoComercialTramite(ctx.NroInt, ctx.NidProc).ConfigureAwait(false);
                    RegistrarTrazaFlujo("12 - TECNICA - Correo comercial", "Correo comercial de trámite enviado", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 5, detalleTeq: "Enviar a envioCorreoComercialTramite()");
                }

                await SendBrokerNotification(ctx).ConfigureAwait(false);

                // 7. Cierre Técnico Exitoso
                RegistrarTrazaFlujo("ASYNC-FIN", $"Proceso asíncrono finalizado con ErrorCode={resp.ErrorCode}", ctx: ctx, elapsedMs: swTotal.ElapsedMilliseconds, statusTeq: 1, detalleTeq: "FINALIZADO");
            }
            catch (Exception ex)
            {
                RegistrarTrazaFlujo("999 - TECNICA - Error Servidor VL Async", $"Error: {ex.Message}", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Error, elapsedMs: swTotal.ElapsedMilliseconds, ex: ex, statusTeq: 2, detalleTeq: $"Error en el proceso de actualización de coberturas desde el THREAD , nidproc{ctx.NidProc} // err => {ex}");
            }

            return resp;
        }

        private async Task<GenericResponseVM> EjecutarRelanzamientoCoberturas(QuotationContext ctx, UpdateStatusQuotationBM updateBm, List<CoberturaItemRequest> coberturas, System.Diagnostics.Stopwatch swStep)
        {
            RegistrarTrazaFlujo("01 - TECNICA REL - Relanzamiento VL Detectado", "Entró en flag de relanzamiento por errores previos", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, jsonParametros: JsonHelper.Serialize(ctx.Request), statusTeq: 5, detalleTeq: $"Entro en flag de relanzamiento. Errores => {JsonHelper.Serialize(ctx.Request.Coberturas)}");

            swStep.Restart();
            var respRel = await quotationCORE.UpdateStatusQuotationVidaLey(updateBm, coberturas).ConfigureAwait(false);
            string relaunchSerialized = JsonHelper.Serialize(respRel);

            RegistrarTrazaFlujo(
                paso: "02 - TECNICA REL - Relanzamiento VL Ejecutado",
                detalle: respRel.flagRelaunch == 1 ? "Relanzamiento falló" : "Relanzamiento ejecutado con éxito",
                ctx: ctx,
                destino: DestinoTraza.Ambos,
                nivel: respRel.flagRelaunch == 1 ? NivelTraza.Error : NivelTraza.Info,
                jsonParametros: relaunchSerialized,
                elapsedMs: swStep.ElapsedMilliseconds,
                statusTeq: respRel.flagRelaunch == 1 ? 2 : 5,
                detalleTeq: $"Resultado del flag de relanzamiento {relaunchSerialized}");

            return respRel;
        }

        [NonAction]
        public GenericResponseVM ActualizarSueldosTope(UpdateStatusQuotationBM obj, string nidProc)
        {
            if (obj == null)
            {
                return new GenericResponseVM { ErrorCode = 1, Message = "Objeto de cotización no proporcionado." };
            }

            int.TryParse(obj.NroCotizacion?.ToString(), out int nroCotizacionInt);

            TopeRemVley objEnvio = new()
            {
                P_NTOPE_REM = obj.RemMaxExcedente,
                P_NID_COTIZACION = nroCotizacionInt,
                P_NID_PROC = nidProc
            };

            var resupd = quotationCORE.UpdateSalaryCabVley(objEnvio);

            return new GenericResponseVM
            {
                ErrorCode = resupd?.P_COD_ERR ?? 0,
                Message = resupd?.P_MESSAGE
            };
        }

        private async Task envioCorreoComercialTramite(int nroCotizacion, string nidProc)
        {
            string nroCotStr = nroCotizacion.ToString();
            string jsonTramite = null;
            string baseUrl = ELog.obtainConfig("sendTramitePROD")?.ToString()?.TrimEnd('/') ?? string.Empty;
            string url = $"{baseUrl}/InsertDerivarTransact";
            const string endpointTramite = "Api/TransactManager/InsertDerivarTransact";

            try
            {
                var resultado = quotationDA.ObtenerNumeroTramite(nroCotizacion, 1);
                if ((resultado?.NidTramite ?? 0) == 0)
                {
                    RegistrarTrazaFlujo("10 - TECNICA - Tramite No Encontrado", "No se encontró trámite para derivar; se omite el envío", destino: DestinoTraza.SoloSerilog, nroCotizacionFallback: nroCotStr, nidProcFallback: nidProc, endpoint: endpointTramite);
                    return;
                }

                var objTramite = new
                {
                    P_NID_TRAMITE = resultado.NidTramite,
                    P_NID_COTIZACION = nroCotizacion,
                    P_NUSERCODE = resultado.NuserCode,
                    P_NSTATUS_TRA = 5,
                    P_SCOMMENT = string.Empty
                };

                jsonTramite = JsonHelper.Serialize(objTramite);

                RegistrarTrazaFlujo("10 - TECNICA - Envio Tramite Comercial", "Iniciando derivación de trámite comercial", destino: DestinoTraza.SoloBaseDatos, jsonParametros: jsonTramite, 
                                    nroCotizacionFallback: nroCotStr, nidProcFallback: nidProc, endpoint: endpointTramite);

                using var formData = new MultipartFormDataContent();
                using var stringContent = new StringContent(jsonTramite);
                formData.Add(stringContent, "objeto");

                var response = await SharedClient.PostAsync(url, formData).ConfigureAwait(false);
                string resultContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonHelper.Deserialize<TransactResponse>(resultContent);
                    string serializedResult = JsonHelper.Serialize(result);

                    RegistrarTrazaFlujo(paso: "11 - TECNICA - Respuesta Tramite Recibida", detalle: serializedResult, destino: DestinoTraza.Ambos, jsonParametros: jsonTramite, nroCotizacionFallback: nroCotStr,
                                        nidProcFallback: nidProc, endpoint: endpointTramite, statusTeq: 5, detalleTeq: $"Response envioCorreoComercialTramite() {serializedResult}");
                }
                else
                {
                    string errorDetail = $"HTTP {(int)response.StatusCode} ({response.StatusCode}) - Body: {resultContent}";

                    RegistrarTrazaFlujo(paso: "912 - TECNICA - Error Respuesta Tramite", detalle: errorDetail, destino: DestinoTraza.Ambos, nivel: NivelTraza.Warning, jsonParametros: jsonTramite, nroCotizacionFallback: nroCotStr,
                                        nidProcFallback: nidProc, endpoint: endpointTramite, statusTeq: 5, detalleTeq: $"Response envioCorreoComercialTramite() // error {response.StatusCode} // error body {resultContent}");
                }
            }
            catch (Exception ex)
            {
                string safeParameters = jsonTramite ?? $"NroCotizacion: {nroCotizacion}";

                RegistrarTrazaFlujo(paso: "913 - TECNICA - Error Servidor Tramite", detalle: ex.ToString(), destino: DestinoTraza.Ambos, nivel: NivelTraza.Error, jsonParametros: safeParameters, nroCotizacionFallback: nroCotStr, nidProcFallback: nidProc,
                                    endpoint: endpointTramite, ex: ex, statusTeq: 5, detalleTeq: $"Enviar a envioCorreoComercialTramite() {ex}");
                LogControl.save($"envioCorreoComercialTramite-{nroCotizacion}", $"Error: {Environment.NewLine}{ex}", "3");
            }
        }

        private UpdateStatusQuotationBM generateObjectUpdateFisrt(UpdateStatusQuotationRequest request, QuotationContext ctx = null)
        {
            if (request == null) return null;

            try
            {
                var bm = new UpdateStatusQuotationBM
                {
                    Comentario = request.Comentario,
                    Estado = request.Estado,
                    FechaAprobacion = DateTime.TryParseExact(request.FechaAprobacionStr, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var fecha) ? fecha : DateTime.Now,
                    NroCotizacion = request.NroCotizacion,
                    PrimaNeta = request.PrimaNeta,
                    TasaNeta = request.TasaNeta,
                    UsuarioAprobador = request.userCode,
                    TipoProceso = request.TipoProceso,
                    FechaRetroactividad = request.FechaRetroactividad,
                    RemMaxExcedente = request.RemMaxExcedente,
                    EdadMaxExcedente = request.EdadMaxExcedente,
                    TipoTasa = request.TipoTasa,
                    Comision = request.Comision,
                    opcion = request.opcion,
                    PrimaPorCategoriaList = [],
                    TasasPorCategoriaList = [],
                    RemMaxPorCategoriaList = [],
                    tasasPlanillasPrimasRangoEdad = [],
                    tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones = [],
                    tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones = [],
                    tasasPlanillasPrimasCategoriaTrabajador = [],
                    tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones = [],
                    tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones = [],
                    tasasPlanillasPrimasRangoEdadCodigoCategoria = [],
                    tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones = [],
                    tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones = []
                };

                int.TryParse(request.NroCotizacion?.ToString(), out int nroCotizacionInt);
                string planStr = request.Coberturas?.FirstOrDefault()?.CodigoPlan.ToString() ?? string.Empty;
                var policyDA = new PolicyDA();

                if (request.opcion is "1" or "2" or "3" or "4")
                {
                    new QuotationDA().update_table_peso(nroCotizacionInt);
                }

                switch (request.opcion)
                {
                    case "1": ProcessOption1(request, bm, policyDA, nroCotizacionInt, planStr); break;
                    case "2": ProcessOption2(request, bm, policyDA, nroCotizacionInt, planStr); break;
                    case "3": ProcessOption3(request, bm, policyDA, nroCotizacionInt, planStr); break;
                    case "4": ProcessOption4(request, bm, policyDA, nroCotizacionInt, planStr); break;
                }

                return bm;
            }
            catch (Exception ex)
            {
                RegistrarTrazaFlujo("999 - TECNICA - Error Generar Objeto", $"Error en generateObjectUpdateFisrt: {ex.Message}", ctx: ctx, nivel: NivelTraza.Error, nroCotizacionFallback: request?.NroCotizacion?.ToString(), 
                                    nidProcFallback: request?.NidProc, endpoint: $"generateObjectUpdateFisrt-{request?.NroCotizacion}", ex: ex);
                return null;
            }
        }

        private void ProcessOption4(Model.Request.UpdateStatusQuotationRequest req, UpdateStatusQuotationBM bm, PolicyDA policyDA, int nroCot, string plan)
        {
            // 1. Tasas Hasta Tope
            if (req.TasasPorCategoriaListHastaTope is { Count: > 0 })
            {
                foreach (var item in req.TasasPorCategoriaListHastaTope)
                {
                    bm.TasasPorCategoriaList.Add(new() { CodigoCategoria = item.CodigoCategoria, TasaNeta = item.TasaNeta });
                    int.TryParse(item.CodigoCategoria, out int catInt);
                    ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, catInt, "TIPO 1", "COT 1", string.Empty);
                }
            }

            // 1.1 Tasas Exceso Tope
            if (req.TasasPorCategoriaListExcesoTope is { Count: > 0 })
            {
                foreach (var item in req.TasasPorCategoriaListExcesoTope)
                {
                    bm.TasasPorCategoriaList.Add(new() { CodigoCategoria = item.CodigoCategoria, TasaNeta = item.TasaNeta });
                    int.TryParse(item.CodigoCategoria, out int catInt);
                    ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, catInt, "TIPO 1", "COT 1", string.Empty);
                }
            }

            // 2. Primas Hasta Tope
            if (req.PrimaPorCategoriaListHastaTope is { Count: > 0 })
            {
                foreach (var item in req.PrimaPorCategoriaListHastaTope)
                {
                    bm.PrimaPorCategoriaList.Add(new() { CodigoCategoria = item.CodigoCategoria, PrimaNeta = item.PrimaNeta });
                }
            }

            // 2.1 Primas Exceso Tope
            if (req.PrimaPorCategoriaListExcesoTope is { Count: > 0 })
            {
                foreach (var item in req.PrimaPorCategoriaListExcesoTope)
                {
                    bm.PrimaPorCategoriaList.Add(new() { CodigoCategoria = item.CodigoCategoria, PrimaNeta = item.PrimaNeta });
                }
            }

            // 3. Remuneraciones Hasta Tope
            if (req.RemPorCategoriaListHastaTope is { Count: > 0 })
            {
                foreach (var item in req.RemPorCategoriaListHastaTope)
                {
                    bm.RemMaxPorCategoriaList.Add(new() { CodigoCategoria = item.CodigoCategoria, RemuneracionMaxima = item.Remuneracion });
                }
            }

            // 3.1 Remuneraciones Exceso Tope
            if (req.RemPorCategoriaListExcesoTope is { Count: > 0 })
            {
                foreach (var item in req.RemPorCategoriaListExcesoTope)
                {
                    bm.RemMaxPorCategoriaList.Add(new() { CodigoCategoria = item.CodigoCategoria, RemuneracionMaxima = item.Remuneracion });
                }
            }
        }

        private void ProcessOption1(Model.Request.UpdateStatusQuotationRequest req, UpdateStatusQuotationBM bm, PolicyDA policyDA, int nroCot, string plan)
        {
            if (req.tasasPlanillasPrimasRangoEdad is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasRangoEdad)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, 0, string.Empty, "COT", item.rango_edad);
                    bm.tasasPlanillasPrimasRangoEdad.Add(new() { rango_edad = item.rango_edad, descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }

            if (req.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, 0, string.Empty, "COT", item.rango_edad);
                    bm.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones.Add(new() { rango_edad = item.rango_edad, descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }

            if (req.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, 0, string.Empty, "COT", item.rango_edad);
                    bm.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones.Add(new() { rango_edad = item.rango_edad, descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }
        }

        private void ProcessOption2(Model.Request.UpdateStatusQuotationRequest req, UpdateStatusQuotationBM bm, PolicyDA policyDA, int nroCot, string plan)
        {
            if (req.tasasPlanillasPrimasCategoriaTrabajador is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasCategoriaTrabajador)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, item.codigoCategoria, item.descripcion, "COT", string.Empty);
                    bm.tasasPlanillasPrimasCategoriaTrabajador.Add(new() { codigoCategoria = item.codigoCategoria.ToString(), descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }

            if (req.tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, item.codigoCategoria, item.descripcion, "COT", string.Empty);
                    bm.tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones.Add(new() { codigoCategoria = item.codigoCategoria.ToString(), descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }

            if (req.tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, item.codigoCategoria, item.descripcion, "COT", string.Empty);
                    bm.tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones.Add(new() { codigoCategoria = item.codigoCategoria.ToString(), descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }
        }

        private void ProcessOption3(Model.Request.UpdateStatusQuotationRequest req, UpdateStatusQuotationBM bm, PolicyDA policyDA, int nroCot, string plan)
        {
            if (req.tasasPlanillasPrimasRangoEdadCodigoCategoria is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasRangoEdadCodigoCategoria)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, item.codigoCategoria, item.descripcion, "COT", item.rango_edad);
                    bm.tasasPlanillasPrimasRangoEdadCodigoCategoria.Add(new() { codigoCategoria = item.codigoCategoria, rango_edad = item.rango_edad, descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }

            if (req.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, item.codigoCategoria, item.descripcion, "COT", item.rango_edad);
                    bm.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones.Add(new() { codigoCategoria = item.codigoCategoria.ToString(), rango_edad = item.rango_edad, descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }

            if (req.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones is { Count: > 0 })
            {
                foreach (var item in req.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones)
                {
                    var covers = ProcessCoverages(item.coberturasTasasComerciales, policyDA, nroCot, req.opcion, plan, item.codigoCategoria, item.descripcion, "COT", item.rango_edad);
                    bm.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones.Add(new() { codigoCategoria = item.codigoCategoria.ToString(), rango_edad = item.rango_edad, descripcion = item.descripcion, valor = item.valor, coberturasTasasComerciales = covers });
                }
            }
        }

        private List<CoberturasTasasComercialeItem> ProcessCoverages(IEnumerable<CoberturasTasasComercialeItem> sourceCovers, PolicyDA policyDA, int nCotizacion, string opcion, string plan, int nCategoria, string sDescripcion, string sOrigen, string sRango)
        {
            if (sourceCovers is null) return null;

            var list = sourceCovers as List<CoberturasTasasComercialeItem> ?? sourceCovers.ToList();
            if (list.Count == 0) return null;

            var coberturas = list.ConvertAll(item => new CoberturasTasasComercialeItem
            {
                idCobertura = item.idCobertura,
                tasaComercial = item.tasaComercial
            });

            coverUpdateRequest coverUpdate = new()
            {
                ncotizacion = nCotizacion,
                ncategoria = nCategoria,
                nmain = 0,
                sdescripcion = sDescripcion ?? string.Empty,
                sorigen = sOrigen ?? string.Empty,
                srango = sRango ?? string.Empty,
                nopcion = opcion ?? string.Empty,
                nplan = plan ?? string.Empty,
                json = JsonHelper.Serialize(list)
            };

            policyDA.Actualizar_proceso_cobertura(coverUpdate);
            return coberturas;
        }

        /// <summary>
        /// Obtiene la lista completa de planes de la cotización (Variante de consulta estructurada).
        /// </summary>
        /// <param name="data">Objeto de filtros por producto y ramo.</param>
        /// <returns>Retorna los planes configurados para los parámetros dados.</returns>
        [Route("GetPlansList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<PlanVM> GetPlansList(PlanBM data)
        {
            return quotationCORE.GetPlansList(data);
        }

        /// <summary>
        /// Valida las reglas de retroactividad aplicables a las fechas de efecto de una cotización o inclusión.
        /// </summary>
        /// <returns>Retorna el resultado de la validación, indicando si la fecha es permitida o si requiere derivación al área técnica.</returns>
        [Route("ValidateRetroactivity")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> ValidateRetroactivity()
        {
            var response = new QuotationResponseVM();

            try
            {
                var objetoStr = Request.Form["objeto"].ToString();
                LogControl.save("ValidateRetroactivity", objetoStr, "2");
                var cotizacion = JsonHelper.Deserialize<QuotationCabBM>(objetoStr);

                var data = new validaTramaVM();
                data.nroCotizacion = cotizacion.NumeroCotizacion;
                data.codRamo = cotizacion.P_NBRANCH.ToString();
                data.codProducto = cotizacion.P_NPRODUCT.ToString();
                data.type_mov = !string.IsNullOrEmpty(cotizacion.TrxCode) ? cotizacion.TrxCode == "EM" ? "1" : cotizacion.TrxCode == "IN" ? "2" : cotizacion.TrxCode == "DE" ? "4" : cotizacion.TrxCode == "RE" ? "4" : cotizacion.TrxCode == "EN" ? "8" : cotizacion.TrxCode == "EX" ? "3" : "1" : "1";
                //var res = validarCipTrama(data);

                //if (res.P_COD_ERR == "0")
                //{

                response = quotationCORE.ValidateRetroactivity(cotizacion);

                if (response.P_SAPROBADO == "A" && cotizacion.RetOP == 2)
                {
                    // Enviar notificacion
                    var responseSendNotificartionDevmente = await SendDataQuotationToDevmente(cotizacion.NumeroCotizacion.ToString(), cotizacion.NumeroCotizacion, cotizacion.TrxCode, 1);
                    if (responseSendNotificartionDevmente.ErrorCode == 1)
                    {
                        response.P_SMESSAGE = response.P_SMESSAGE + Environment.NewLine + responseSendNotificartionDevmente.MessageError;
                    }
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
            }
            return response;
        }

        /// <summary>
        /// Genera y obtiene un reporte exportable en formato Excel (.xlsx) con la lista de cotizaciones consultadas.
        /// </summary>
        /// <param name="dataToSearch">Objeto con los filtros de búsqueda a aplicar en el reporte.</param>
        /// <returns>Retorna la URL o la cadena Base64 del documento Excel generado.</returns>
        [Route("GetExcelQuotationList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public string GetExcelQuotationList([FromBody] QuotationSearchBM dataToSearch)
        {
            return quotationCORE.GetExcelQuotationList(dataToSearch);
        }

        /// <summary>
        /// Calcula y obtiene la fecha de fin de vigencia en función de una fecha de inicio y una frecuencia de pago.
        /// </summary>
        /// <param name="fecha">Fecha de inicio de vigencia.</param>
        /// <param name="freq">Código de la frecuencia o periodicidad (mensual, anual, etc.).</param>
        /// <returns>Retorna la fecha de término calculada.</returns>
        [Route("GetFechaFin")]
        [HttpGet]
        [SecurityValidationAttribute]
        public async Task<GenericResponseVM> getFechaFin([FromQuery] string fecha, [FromQuery] int freq)
        {
            return await quotationCORE.getFechaFin(fecha, freq);
        }

        /// <summary>
        /// Realiza el reenvío de la notificación de cotización al broker a través de la integración con Devmente.
        /// </summary>
        /// <param name="data">Objeto con el número de la cotización y tipo de transacción a reenviar.</param>
        /// <returns>Retorna el estado de la operación de reenvío.</returns>
        [Route("ReSendQuotation")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<GenericResponseVM> ReSendQuotation([FromBody] QuotationCabBM data)
        {
            IntegrateToDevmente integrateToDevmente = new IntegrateToDevmente();
            GenericResponseVM response = new GenericResponseVM();
            response = await integrateToDevmente.Execute(data.TrxCode, data.NumeroCotizacion);
            return response;
        }

        /// <summary>
        /// Obtiene el catálogo de estados disponibles para aplicar durante el flujo de una Recotización.
        /// </summary>
        /// <param name="certype">Tipo de certificado.</param>
        /// <param name="codProduct">Código del producto.</param>
        /// <returns>Retorna la lista de estados válidos.</returns>
        [Route("GetStatusListRQ")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<StatusVM> GetStatusListRQ([FromQuery] string certype, [FromQuery] string codProduct)
        {
            return quotationCORE.GetStatusListRQ(certype, codProduct);
        }

        /// <summary>
        /// Realiza un reajuste, validación o corrección técnica sobre el cálculo de la prima total de una cotización.
        /// </summary>
        /// <param name="data">Objeto con los parámetros y montos a reajustar.</param>
        /// <returns>Retorna los valores de prima corregidos.</returns>
        [Route("TotalPremiumFix")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public PremiumFixVM TotalPremiumFix([FromBody] PremiumFixBM data)
        {
            return quotationCORE.TotalPremiumFix(data);
        }

        /// <summary>
        /// Obtiene o calcula la prima crediticia asociada a las condiciones de la cotización actual.
        /// </summary>
        /// <param name="data">Objeto con los datos base para el cálculo crediticio.</param>
        /// <returns>Retorna el detalle de la prima aplicada.</returns>
        [Route("TotalPremiumCred")]
        [HttpPost]
        [SecurityValidationAttribute]
        public PremiumFixVM TotalPremiumCred([FromBody] PremiumFixBM data)
        {
            return quotationCORE.TotalPremiumCred(data);
        }

        /// <summary>
        /// Valida si existe un cupón de pago (CIP) de PagoEfectivo o Kushki previamente generado y que aún se encuentre vigente para la transacción.
        /// </summary>
        /// <param name="data">Objeto con el identificador del proceso y cotización a validar.</param>
        /// <returns>Retorna el estado e información del cupón, si es que existe.</returns>
        [Route("validarCipExistente")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public CipValidateVM validarCipExistente([FromBody] CipValidateBM data)
        {
            LogControl.save("validarCipExistente-CIP", JsonHelper.Serialize(data), "2");
            return quotationCORE.validarCipExistente(data);
        }

        /// <summary>
        /// Recibe, lee y realiza la validación inicial de una trama masiva de asegurados proveniente del flujo de Ecommerce.
        /// </summary>
        /// <returns>Retorna los resultados de la validación del formato Excel, reglas del producto y detalle de primas estimadas.</returns>
        [Route("validaTramaEcommerceVL")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<SalidaTramaEcommerce> validaTramaEcommerceVL()
        {
            var response = new SalidaTramaEcommerce() { cod_error = 0, mensaje = "Se validó correctamente la trama" };

            try
            {
                IFormFile upload = Request.Form.Files["dataFile"];
                var objValidaStr = Request.Form["objValida"].ToString();
                LogControl.save("validaTramaEcommerceVL", objValidaStr, "2");
                var objValida = generateObjValidaEcommerce(objValidaStr);

                LogControl.save("validaTramaEcommerceVL_GCAA", JsonHelper.Serialize(objValida), "2");

                if (continueProcessValidate(upload, objValida))
                {
                    var dataSet = readExcelValidate(upload, ref response);
                    bool variablePD = await new QuotationCORE().validateDataQuality(objValida.cod_ramo) == 1;

                    if (dataSet != null)
                    {
                        if (dataSet.Tables[0].Rows.Count > 12)
                        {
                            var listRenov = new int[] { 1 }.ToList();
                            int countTrama = 0;
                            var objEquivalente = generarObjValidaGen(objValida); // Se genera obj equivalente para las validaciones
                            var dtable = prepareDataTableVidaLey(dataSet.Tables[0], objEquivalente, ref countTrama);
                            var maxTrama = new QuotationCORE().getMaxTrama("NASEG_MAX_TRAMA", objEquivalente.codRamo);

                            if (maxTrama == -1 || countTrama <= maxTrama)
                            {
                                saveTrameBulkCopy(dtable, ref response);

                                if (response.cod_error == 0)
                                {
                                    foreach (var item in listRenov)
                                    {
                                        replicateTrameBulk(item, ref objValida, ref response); // replica cuando no es mensual

                                        if (response.cod_error == 0)
                                        {
                                            var validaTramaBM = generarObjTrama(objValida);

                                            #region Validaciones Calidad de datos
                                            var errorList = await validateDateQuality(objEquivalente, validaTramaBM, dtable, variablePD);
                                            quotationCORE.ValidateTramaVL_ECOM(validaTramaBM, ref errorList, variablePD);
                                            #endregion

                                            response.cod_error = errorList.P_NCOD_ERROR;
                                            response.mensaje = response.cod_error == 0 ? "Se validó correctamente la trama" : errorList.P_SMESSAGE;

                                            if (response.cod_error == 0)
                                            {
                                                string des_renovacion = ((DataEnum.RENOVATION_TYPE)objValida.tip_renovacion).ToString();
                                                var itemTrame = new detTrama() { cod_error = 0, mensaje = "Detalle de plan " + des_renovacion };
                                                itemTrame.cod_renovacion = objValida.tip_renovacion;
                                                itemTrame.des_renovacion = des_renovacion;
                                                itemTrame.cod_proceso = objValida.cod_proceso;

                                                var resDetail = new SalidaTramaBaseVM() { P_COD_ERR = "0", P_MESSAGE = "Se validó correctamente la trama" };

                                                if (errorList.insuredErrorList.Count == 0)
                                                {
                                                    processDetailInfoTrame(validaTramaBM, objValida, objEquivalente, resDetail, ref itemTrame);
                                                }
                                                else
                                                {
                                                    manageErrorEcommerce(dtable, objEquivalente, errorList, 1, ref itemTrame, ref response); // Errores técnicos
                                                    manageErrorEcommerce(dtable, objEquivalente, errorList, 0, ref itemTrame, ref response); // Errores trama
                                                }

                                                response.detalleTrama.Add(itemTrame);

                                                var obj = response.detalleTrama.FirstOrDefault(x => x.detallePlanList.Count > 0);

                                                if (obj != null)
                                                {
                                                    response.detallePlan = new detailPlanRoot();
                                                    response.detallePlan.cod_plan = obj.detallePlanList[0].cod_plan;
                                                    response.detallePlan.des_plan = obj.detallePlanList[0].des_plan;
                                                    response.detallePlan.coberturaList = quotationCORE.getCoverEcommerce(objValida, response.detallePlan.cod_plan);
                                                }
                                            }
                                        }

                                    }

                                }
                            }
                            else
                            {
                                response.cod_error = 1;
                                response.mensaje = "La cantidad de asegurados enviada superar el máximo configurado -> " + maxTrama + ".";
                            }
                        }
                        else
                        {
                            response.cod_error = 1;
                            response.mensaje = "La trama no tiene asegurados que procesar.";
                        }
                    }
                    else
                    {
                        response.cod_error = 1;
                        response.mensaje = "Tenemos un inconveniente con el archivo enviado, verificar que sea un archivo excel.";
                    }

                }

            }
            catch (Exception ex)
            {
                response.cod_error = 1;
                response.mensaje = "Hubo un error al procesar la trama";
                LogControl.save("validaTramaEcommerceVL", ex.ToString(), "3");
            }

            return response;
        }

        private void manageErrorEcommerce(DataTable dtable, validaTramaVM objEquivalente, InsuredDataQuality errorList, int errorType, ref detTrama itemTrame, ref SalidaTramaEcommerce response)
        {
            var errorTypeList = errorList.insuredErrorList.Where(x => x.NERROR == errorType).ToList();

            if (errorTypeList.Count > 0)
            {
                if (errorType == 1)
                {
                    // Errores NERROR = 1
                    new CalidadDatosController().manageErrorDataQualityEcommerce(dtable, objEquivalente, errorList, ref itemTrame);

                    if (itemTrame.cod_error == 0 && itemTrame.insuredError.insuredErrorList.Count > 0)
                    {
                        new CalidadDatosController().generateExcelDataQualityEcommerce(objEquivalente, ref itemTrame);
                    }
                }
                else
                {
                    new CalidadDatosController().manageErrorDataQualityEcommerce(dtable, objEquivalente, errorList, ref response);

                    if (response.cod_error == 0 && response.insuredError.insuredErrorList.Count > 0)
                    {
                        new CalidadDatosController().generateExcelDataQualityEcommerce(objEquivalente, ref response);
                    }
                }
            }

        }

        private void processDetailInfoTrame(ValidaTramaBM validaTramaBM, ValidaTramaEcommerce objValida, validaTramaVM objEquivalente, SalidaTramaBaseVM resDetail, ref detTrama itemTrame)
        {
            try
            {
                getDetailInfoTrame(validaTramaBM, objEquivalente, ref resDetail);

                if (resDetail.P_COD_ERR == "0")
                {
                    var filterList = resDetail.categoryList.Where(x => x.ModuleCode != 3).ToList(); // GCAA 24112023

                    //foreach (var categoria in resDetail.categoryList)// GCAA 24112023
                    foreach (var categoria in filterList)
                    {
                        var amount = resDetail.amountPremiumList.FirstOrDefault(x => x.SCATEGORIA == categoria.SCATEGORIA);
                        var nameOfProperty = ELog.obtainConfig("categoriaPrima" + objValida.tip_renovacion);
                        var propertyInfo = amount.GetType().GetProperty(nameOfProperty);

                        var itemCategory = new Category()
                        {
                            cod_categoria = categoria.ModuleCode,
                            des_categoria = categoria.SCATEGORIA,
                            cant_trabajadores = categoria.NTOTAL_PLANILLA > 0 ? categoria.NCOUNT : 0, // GCAA 24112023
                            planilla = categoria.NTOTAL_PLANILLA > 0 ? categoria.NTOTAL_PLANILLA : 0, // GCAA 24112023
                            tasa = categoria.NTASA,
                            prima = categoria.NTOTAL_PLANILLA > 0 ? Convert.ToDouble(propertyInfo.GetValue(amount, null)) : 0, // GCAA 24112023
                            rango_edad = categoria.SRANGO_EDAD // GCAA 14112023 CAMBIO TRAMA PARA DEVMENTE
                        };

                        itemTrame.categoriaList.Add(itemCategory);
                    }

                    foreach (var plan in resDetail.detailPlanList)
                    {
                        var itemPlan = new detailPlan()
                        {
                            cod_plan = plan.COD_PLAN,
                            des_plan = plan.DET_PLAN,
                            prima_minima = plan.PRIMA_MINIMA
                        };

                        itemTrame.detallePlanList.Add(itemPlan);
                    }

                    foreach (var det in resDetail.amountDetailTotalList)
                    {
                        var nameOfProperty = ELog.obtainConfig("monto" + objValida.tip_renovacion);
                        var propertyInfo = det.GetType().GetProperty(nameOfProperty);

                        var itemTotal = new amountDetailTotalList()
                        {
                            des_glosa = det.SDESCRIPCION,
                            prima = Convert.ToDouble(propertyInfo.GetValue(det, null))
                        };

                        itemTrame.detalleMontosList.Add(itemTotal);
                    }
                    /**/
                }
                else
                {
                    itemTrame.cod_error = 1;
                    itemTrame.mensaje = resDetail.P_MESSAGE;
                }

            }
            catch (Exception ex)
            {
                itemTrame.cod_error = 1;
                itemTrame.mensaje = ex.ToString();
            }

        }

        private void replicateTrameBulk(int item, ref ValidaTramaEcommerce objValida, ref SalidaTramaEcommerce response)
        {
            objValida.tip_renovacion = item;
            objValida.freq_pago = item;

            if (item != 5)
            {
                objValida.cod_proceso = ELog.generarCodigo(objValida.cod_usuario, item.ToString());
                var resReplicate = new QuotationCORE().InsertDataEC(objValida);
                response.cod_error = Convert.ToInt32(resReplicate.P_COD_ERR);
                response.mensaje = resReplicate.P_MESSAGE;
            }

        }

        private void saveTrameBulkCopy(DataTable dtable, ref SalidaTramaEcommerce response)
        {
            var resTrame = new QuotationCORE().SaveUsingOracleBulkCopy(dtable);

            response.cod_error = Convert.ToInt32(resTrame.P_COD_ERR);
            response.mensaje = resTrame.P_MESSAGE;
        }

        private validaTramaVM generarObjValidaGen(ValidaTramaEcommerce request)
        {
            var objValida = new validaTramaVM()
            {
                codProceso = request.cod_proceso,
                codRamo = request.cod_ramo,
                codProducto = request.cod_producto,
                fechaActual = request.fec_actual,
                codUsuario = request.cod_usuario.ToString()
            };

            return objValida;
        }

        private bool continueProcessValidate(IFormFile upload, ValidaTramaEcommerce objValida)
        {
            return upload != null && upload.Length > 0 && objValida != null;
        }

        /// <summary>
        /// Actualiza la información y el estado de las cotizaciones pertenecientes a contratantes del Estado (Entidades Gubernamentales).
        /// </summary>
        /// <remarks>
        /// Permite la recepción y guardado de archivos/documentos sustentatorios requeridos para contrataciones con el Estado.
        /// </remarks>
        /// <returns>Retorna el estado de la actualización y guardado de adjuntos.</returns>
        [Route("UpdateCotizacionClienteEstado")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> updateCotizacionClienteEstado()
        {
            var response = new QuotationResponseVM();
            try
            {
                List<IFormFile> files = new List<IFormFile>();
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                var objEstadoStr = Request.Form["objetoEstado"].ToString();
                LogControl.save("updateCotizacionClienteEstado", objEstadoStr, "2");
                var cotizacion = JsonHelper.Deserialize<QuotationCabBM>(objEstadoStr);

                //var rutaFinalEval = ELog.obtainConfig("pathCotizacion") + response.P_NID_COTIZACION + "\\" + ELog.obtainConfig("cotizacionKey") + "\\";
                //response = sharedMethods.ValidatePath<QuotationResponseVM>(response, rutaFinalEval, files);
                //if (response.P_COD_ERR == 1)
                //    return response;

                response = await quotationCORE.updateCotizacionClienteEstado(cotizacion);

            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                response.P_SMESSAGE = ex.Message.ToString();
                LogControl.save("updateCotizacionClienteEstado", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Hubo un error al generar la cotización. Favor de comunicarse con sistemas";
                LogControl.save("updateCotizacionClienteEstado", ex.ToString(), "3");
            }

            if (response.P_COD_ERR == 1)
            {
                LogControl.save("updateCotizacionClienteEstado", JsonHelper.Serialize(response), "3");
                response.P_MESSAGE = "Hubo un error al generar la cotización. Favor de comunicarse con sistemas";

            }
            else
            {
                response.P_MESSAGE = response.P_MESSAGE == "null" ? string.Empty : response.P_MESSAGE;
            }

            return response;
        }

        /// <summary>
        /// Realiza la actualización final y cierre del flujo de cotización para clientes del Estado, derivando a la emisión de la póliza.
        /// </summary>
        /// <param name="request">Parámetros del trámite y cotización a cerrar.</param>
        /// <returns>Retorna el resultado final de la emisión y su número de póliza generado.</returns>
        [Route("FinalizarCotizaEstadoVL")]
        [HttpPost]
        [SecurityValidationAttribute]
        public EmitPolVM FinalizarCotizacionEstadoVL([FromBody] ProcesaTramaBM request)
        {
            var response = new EmitPolVM();
            response = quotationCORE.finalizarCotizacionEstadoVL(request);
            return response;
        }

        /// <summary>
        /// Valida las reglas de negocio, permisos y restricciones asociadas al broker (corredor) seleccionado en la cotización.
        /// </summary>
        /// <param name="data">Datos del broker y parámetros de la cotización.</param>
        /// <returns>Retorna un objeto indicando si el broker es válido y está habilitado para operar.</returns>
        [Route("validateBroker")]
        [HttpPost]
        [SecurityValidationAttribute]
        public validateBrokerVL validateBroker([FromBody] validateBrokerVL data)
        {
            return quotationCORE.validateBroker(data);
        }

        /// <summary>
        /// Anula lógicamente un cupón de pago (CIP) activo generado previamente por las pasarelas Kushki o PagoEfectivo.
        /// </summary>
        /// <param name="data">Objeto con la información de la cotización cuyo CIP se desea anular.</param>
        /// <returns>Retorna el estado de la solicitud de anulación del cupón.</returns>
        [Route("NullQuotationCIP")]
        [HttpPost]
        [SecurityValidationAttribute]
        public GenericResponseVM NullQuotationCIP([FromBody] QuotationCabBM data)
        {
            return quotationCORE.NullQuotationCIP(data);
        }

        /// <summary>
        /// Evalúa las reglas de negocio para determinar si una cotización es candidata a ser reversada (anulada).
        /// </summary>
        /// <remarks>
        /// Valida que la cotización no esté en un trámite bloqueante (ej. "POR AUTORIZAR") y verifica los permisos/perfil del usuario.
        /// </remarks>
        /// <param name="data">Filtros con la data de la cotización, perfil y sucursal.</param>
        /// <returns>Retorna un código de error 0 si se permite el reverso, o 1 con el mensaje de restricción correspondiente.</returns>
        [Route("getValReversar")]
        [HttpPost]
        [SecurityValidationAttribute]
        public QuotationResponseVM getValReversar([FromBody] TrackingBM data)
        {
            var response = new QuotationResponseVM();

            var dataHist = quotationCORE.GetTrackingList(data);
            var listaHist = (List<QuotationTrackingVM>)dataHist.GenericResponse;

            response = validarReversePD(listaHist, data);

            return response;
        }

        [NonAction]
        public QuotationResponseVM validarReversePD(List<QuotationTrackingVM> list, TrackingBM data)
        {
            var response = new QuotationResponseVM() { P_COD_ERR = 1, P_SMESSAGE = "No tiene autorización" };

            try
            {
                if (data.IndicadorReverse == 0)
                {
                    var statusList = new string[] { "CREADO", "APROBADO", "POR DECLARAR", "POR RENOVAR", "POR INCLUIR",
                                                            "POR ENDOSAR", "POR EXCLUIR", "RECHAZADO", "NO PROCEDE", "AP. POR TÉCNICA",
                                                            "POR AUTORIZAR", "CIP VENCIDO"}; //

                    var reverse = list.FirstOrDefault(x => x.Status == "EMITIDO");
                    if (reverse != null && list[0].Status != "EMITIDO")
                    {
                        if (statusList.Contains(list[0].Status))
                        {
                            var profilesList = ELog.obtainConfig("profilesList" + data.BranchNumber).Split(';'); // new string[] { "7", "134" };

                            if (profilesList.Contains(data.Profile))
                            {
                                response.P_COD_ERR = 0;
                                response.P_SMESSAGE = "";
                            }
                        }
                    }
                }

                if (data.IndicadorReverse == 1)
                {
                    if (list[0].Status != "POR AUTORIZAR")
                    {

                        var tramite = quotationCORE.tramitePendiente(list[0], 1);

                        if (Convert.ToInt64(tramite) == 0) // Valida que no haya tramites pendientes
                        {
                            var statusList = new string[] { "CREADO", "APROBADO", "POR DECLARAR", "POR RENOVAR", "POR INCLUIR",
                                                        "POR ENDOSAR", "POR EXCLUIR", "RECHAZADO", "NO PROCEDE", "AP. POR TÉCNICA",
                                                        "POR AUTORIZAR", "CIP VENCIDO"}; //

                            if (statusList.Contains(list[0].Status)) // Evalua si está en la bandeja de operaciones
                            {
                                var modo = quotationCORE.tramitePendiente(list[0], 2);
                                var operacionesList = new string[] { "RENOVAR", "INCLUIR", "DECLARAR", "ENDOSAR", "EXCLUIR" };

                                if (!operacionesList.Contains(modo))
                                {
                                    response.P_COD_ERR = 0;
                                    response.P_SMESSAGE = "";
                                }
                                else
                                {
                                    response.P_COD_ERR = 1;
                                    response.P_SMESSAGE = String.Format("No se puede realizar el reverso, tiene un trámite pendiente.", data.QuotationNumber);
                                }
                            }
                            else
                            {
                                response.P_COD_ERR = 1;
                                response.P_SMESSAGE = String.Format("No se puede realizar el reverso, tiene un trámite pendiente.", data.QuotationNumber);
                            }
                        }
                        else
                        {
                            response.P_COD_ERR = 1;
                            response.P_SMESSAGE = String.Format("No se puede realizar el reverso, tiene un trámite pendiente.", data.QuotationNumber);
                        }

                    }
                    else
                    {
                        response.P_COD_ERR = 1;
                        response.P_SMESSAGE = String.Format("Cotización {0} se encuentra en la bandeja del área técnica en estado POR AUTORIZAR. No se puede realizar el reverso de cotización.", data.QuotationNumber);
                    }
                }
                //}


            }
            catch (Exception ex)
            {
                LogControl.save("validarReversePD", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// Valida si la cotización cumple las condiciones o autorizaciones para aplicar tasas diferenciadas o personalizadas.
        /// </summary>
        /// <param name="quotationNumber">Número de la cotización.</param>
        /// <param name="tipo">Identificador del tipo de validación.</param>
        /// <returns>Retorna el indicador o regla validada en formato cadena.</returns>
        [Route("getValidarTasaDiferenciada")]
        [HttpGet]
        [SecurityValidationAttribute]
        public string getValidarTasaDiferenciada([FromQuery] string quotationNumber, [FromQuery] int tipo)
        {
            return quotationCORE.getValidarTasaDiferenciada(quotationNumber, tipo);
        }

        /// <summary>
        /// Obtiene el estado o flag indicador para saber si un trámite corresponde a una recotización.
        /// </summary>
        /// <param name="tipo">Tipo de transacción.</param>
        /// <param name="cotizacion">Número de la cotización base.</param>
        /// <returns>Retorna la confirmación o valores base de la recotización.</returns>
        [Route("getRecotizacion")]
        [HttpPost]
        [SecurityValidationAttribute]
        public string getRecotizacion([FromQuery] string tipo, [FromQuery] string cotizacion)
        {
            return quotationCORE.getRecotizacion(tipo, cotizacion);
        }

        // [MIGRACIÓN VIGP] GetCotizacionPre se movió al módulo Vida Inversión
        // (Controllers/VidaInversion/VigpQuotationController.cs, misma ruta Api/QuotationManager/GetCotizacionPre).
        // Es exclusivo de VIGP (PKG_PD_PROCCES_QUOTATION_VIGP.GET_INFO_COTIZACION_PRE) y aquí se ejecutaba con
        // cnxStringOracleTIMEP (= DBNCVL), donde no están las cotizaciones VIGP. Se comenta para no duplicar la ruta.
        //
        // [Route("GetCotizacionPre")]
        // [HttpPost]
        // [EncryptApi]
        // [SecurityValidationAttribute]
        // public QuotationVM GetCotizacionPre([FromBody] QuotationCabBM data)
        // {
        //     return quotationCORE.GetCotizacionPre(data);
        // }

        /// <summary>
        /// Consulta el estado actual de procesamiento y los posibles errores encontrados en una trama de asegurados cargada previamente.
        /// </summary>
        /// <param name="data">Objeto con el código de proceso (NID_PROC) de la trama a consultar.</param>
        /// <returns>Retorna los indicadores de errores y el estado de validación de la trama.</returns>
        [Route("GetEstadoTrama")]
        [HttpPost]
        [SecurityValidationAttribute]
        public valTramaError GetEstadoTrama([FromBody] getEstadoTrama data)
        {
            return quotationCORE.GetEstadoTrama(data);
        }

        [NonAction]
        // Validar el formato de trama cargada
        public bool ValidarFormatoExcel(DataSet dataSet, string ramo, ref SalidaTramaBaseVM response)
        {
            var quotationCore = new QuotationCORE();
            string strColumnas = quotationCore.GetParamConfig("CCOLUMNAS" + ramo);
            string strFilas = quotationCore.GetParamConfig("CFILAS" + ramo);
            string encabezadoTrama = quotationCore.GetParamConfig("CTEXTO" + ramo);

            if (dataSet == null || dataSet.Tables.Count == 0)
            {
                response.P_CALIDAD = 2; response.P_COD_ERR = "1"; response.P_MESSAGE = "El archivo Excel está vacío.";
                return false;
            }

            DataTable hoja = dataSet.Tables[0];
            int.TryParse(strFilas, out int filasTrama);
            int.TryParse(strColumnas, out int columnasTrama);
            int totalFilas = hoja.Rows.Count;
            int totalColumnas = hoja.Columns.Count;
            int filaEncabezadoIndex = filasTrama - 1;

            if (totalFilas < filasTrama)
            {
                response.P_CALIDAD = 2; response.P_COD_ERR = "1";
                response.P_MESSAGE = $"Formato inválido: El encabezado debe iniciar obligatoriamente en la fila {filasTrama}.";
                return false;
            }

            if (totalColumnas < columnasTrama + 1)
            {
                response.P_CALIDAD = 2; response.P_COD_ERR = "1";
                response.P_MESSAGE = $"Formato inválido: el cuadro debe contener mínimo {columnasTrama} columnas. Se encontraron {totalColumnas - 1}.";
                return false;
            }

            string valorCeldaEncabezado = hoja.Rows[filaEncabezadoIndex][1]?.ToString().Trim();
            if (!string.Equals(valorCeldaEncabezado, encabezadoTrama, StringComparison.OrdinalIgnoreCase))
            {
                response.P_CALIDAD = 2; response.P_COD_ERR = "1";
                response.P_MESSAGE = $"Formato inválido: la celda en la fila {filasTrama} debe contener {encabezadoTrama}.";
                return false;
            }

            for (int col = 1; col <= columnasTrama; col++)
            {
                if (string.IsNullOrWhiteSpace(hoja.Rows[filaEncabezadoIndex][col]?.ToString()))
                {
                    response.P_CALIDAD = 2; response.P_COD_ERR = "1";
                    response.P_MESSAGE = $"Formato inválido: la celda en la fila {filasTrama}, columna {col + 1} no puede estar vacía.";
                    return false;
                }
            }

            int colInicioExtra = columnasTrama + 1;
            int filaInicioDatos = filasTrama - 1;

            for (int col = colInicioExtra; col < totalColumnas; col++)
            {
                for (int row = filaInicioDatos; row < totalFilas; row++)
                {
                    if (!string.IsNullOrWhiteSpace(hoja.Rows[row][col]?.ToString()))
                    {
                        response.P_CALIDAD = 2; response.P_COD_ERR = "1";
                        response.P_MESSAGE = $"Formato inválido: valores no permitidos en columnas extra. Fila {row + 1}, columna {col + 1}.";
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Actualiza de forma manual o diferida la información en las tablas de asegurados después de procesar una trama.
        /// </summary>
        /// <param name="nid_proc">Código único del proceso de carga masiva.</param>
        /// <returns>Retorna el resultado y estado de la actualización en base de datos.</returns>
        [Route("UpdateTramaAsegurados")]
        [HttpPost]
        [SecurityValidationAttribute]
        public SalidaErrorBaseVM UpdateTramaAsegurados([FromQuery] string nid_proc)
        {
            return quotationCORE.UpdateTramaAsegurados(nid_proc);
        }

        /// <summary>
        /// Inserta un registro de auditoría (Log) directo desde el frontend hacia la base de datos, útil para monitorear errores de capa cliente.
        /// </summary>
        /// <param name="obj">Objeto con la información de la URL, parámetros enviados, cotización y mensaje de resultado.</param>
        [Route("InsertLogAuth")]
        [HttpPost]
        [SecurityValidationAttribute]
        public void InsertLogAuth([FromBody] insLog obj)
        {
            quotationCORE.InsertLog(obj.cotizacion, obj.proceso, obj.url, obj.parametros, obj.resultados, obj.nid_proc);
        }

        private async Task<IActionResult> UpdStatusQuotationVL(QuotationContext ctx, IBackgroundTaskQueue taskQueue)
        {
            try
            {
                if (!ValidateModelState(ctx, out var errorResult)) return errorResult;
                int opcion = int.TryParse(ctx.Request.opcion, out var op) ? op : 0;

                UpdStatusQuotationBM dataBm = new()
                {
                    NroCotizacion = ctx.Request.NroCotizacion,
                    Estado = ctx.Request.Estado,
                    Username = ctx.Request.UsuarioAprobador,
                    Opcion = opcion,
                    CJSON = ctx.SerializedRequest,
                    IdProceso = ctx.NidProc
                };

                RegistrarTrazaFlujo("02 - TECNICA - Envio CORE VL", "Enviando actualización a CORE VL", ctx: ctx, destino: DestinoTraza.SoloBaseDatos);

                var swStep = System.Diagnostics.Stopwatch.StartNew();
                UpdateStatusQuotationVM resp = quotationCORE.UpdStatusQuotationVL(dataBm);

                RegistrarTrazaFlujo("03 - TECNICA - Respuesta CORE VL", $"Respuesta CORE VL. Code={resp.P_NCODE} Success={resp.P_NSUCCESS}", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds);

                if (!resp.P_NCODE)
                {
                    string errorMsg = resp.P_SERRORS ?? "Error desconocido devuelto por CORE VL";
                    RegistrarTrazaFlujo("903 - TECNICA - Error CORE VL", errorMsg, ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Error);
                    return Ok(new { success = resp.P_NSUCCESS, quotationNumber = ctx.Request.NroCotizacion, errors = new[] { errorMsg } });
                }

                ctx.Request.userCode = resp.P_SUSERCODE;
                ctx.Request.NidProc = ctx.NidProc;
                string mutatedRequest = JsonHelper.Serialize(ctx.Request);
                var requestBackground = ctx.Request;

                await taskQueue.QueueBackgroundWorkItemAsync(async (serviceProvider, cancellationToken) =>
                {
                    try
                    {
                        await updateStatusVL(requestBackground, true).ConfigureAwait(false);
                    }
                    catch (Exception exBackground)
                    {
                        LogControl.save($"Worker-{requestBackground.NroCotizacion}", $"Fallo asíncrono profundo: {exBackground}", "3");
                    }
                }).ConfigureAwait(false);

                RegistrarTrazaFlujo("04 - TECNICA - Trabajo Encolado", "Proceso recibido y encolado con éxito para Background", ctx: ctx, destino: DestinoTraza.Ambos, jsonParametros: mutatedRequest);

                return Ok(new
                {
                    success = resp.P_NSUCCESS,
                    quotationNumber = ctx.Request.NroCotizacion,
                    errors = Array.Empty<string>(),
                    errorCode = 0,
                    messageError = string.Empty
                });
            }
            catch (Exception ex)
            {
                return HandleGlobalException(ctx, ex);
            }
        }

        private async Task<GenericResponseVM> UpdStatusVL(Model.Request.UpdateStatusQuotationRequest request)
        {
            var ctx = new QuotationContext(request) { NidProc = request.NidProc };
            int opcion = int.TryParse(request?.opcion, out var op) ? op : 0;
            var swTotal = System.Diagnostics.Stopwatch.StartNew();
            var swStep = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                RegistrarTrazaFlujo("ASYNC-INI", "Inicio de proceso asíncrono (Rama CORE_VL)", ctx: ctx);

                UpdStatusQuotationBM dataBm = new()
                {
                    NroCotizacion = ctx.Request.NroCotizacion,
                    IdProceso = ctx.NidProc,
                    Opcion = opcion
                };

                // 1. Procesamiento de datos y rangos en CORE
                var resp = await ProcessCoreDataAndRangesAsync(ctx, dataBm).ConfigureAwait(false);
                if (resp.ErrorCode != 0)
                {
                    RegistrarTrazaFlujo("ASYNC-FIN", $"Proceso asíncrono terminado con error. ErrorCode={resp.ErrorCode}", ctx: ctx, nivel: NivelTraza.Warning, elapsedMs: swTotal.ElapsedMilliseconds);
                    return resp;
                }

                // 2. Registro técnico de avance e integración con Devmente
                RegistrarTrazaFlujo("03 - TECNICA - Integracion Devmente Fin", "El proceso se completó correctamente", ctx: ctx, destino: DestinoTraza.SoloBaseDatos, statusTeq: 5, detalleTeq: "Enviar a IntegrateToDevmente().ExecuteUpdate");

                swStep.Restart();
                var devmenteClient = new IntegrateToDevmente();
                await devmenteClient.ExecuteUpdate(ctx.Request, resp.ErrorCode).ConfigureAwait(false);

                quotationCORE.postInsertCatRangos("14", ctx.NroStr);
                RegistrarTrazaFlujo("07 - TECNICA - Devmente ExecuteUpdate y CatRangos", "Devmente ExecuteUpdate y CatRangos finalizados", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds);

                // 3. Notificación comercial por correo
                string rejectedStatus = ELog.obtainConfig("RejectedStatusQuotationVL")?.ToString();
                if (ctx.Request.Estado != rejectedStatus)
                {
                    swStep.Restart();
                    await envioCorreoComercialTramite(ctx.NroInt, ctx.NidProc).ConfigureAwait(false);
                    RegistrarTrazaFlujo("08 - TECNICA - Correo comercial", "Correo comercial de trámite enviado", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 5, detalleTeq: "Enviar a envioCorreoComercialTramite()");
                }

                // 4. Notificación al Broker
                await SendBrokerNotification(ctx).ConfigureAwait(false);

                // 5. Cierre técnico exitoso
                RegistrarTrazaFlujo("ASYNC-FIN", $"Proceso asíncrono finalizado con ErrorCode={resp.ErrorCode}", ctx: ctx, elapsedMs: swTotal.ElapsedMilliseconds, statusTeq: 1, detalleTeq: "FINALIZADO");
                return resp;
            }
            catch (Exception ex)
            {
                RegistrarTrazaFlujo(
                    paso: "999 - TECNICA - Error Servidor VL Async",
                    detalle: $"Error: {ex.Message}",
                    ctx: ctx,
                    destino: DestinoTraza.Ambos,
                    nivel: NivelTraza.Error,
                    elapsedMs: swTotal.ElapsedMilliseconds,
                    ex: ex,
                    statusTeq: 2,
                    detalleTeq: $"Error en el proceso de actualización de coberturas desde el THREAD , nidproc{ctx.NidProc} // err => {ex}");

                return new GenericResponseVM
                {
                    ErrorCode = 999,
                    MessageError = "Error interno en el servidor."
                };
            }
        }

        #region Métodos de Validación UpdateStatusQuotationVL - VL
        private bool ValidateModelState(QuotationContext ctx, out IActionResult result)
        {
            result = null;
            if (ModelState.IsValid) return true;

            var modelErrors = ModelState.Values
                .SelectMany(s => s.Errors)
                .Select(e => e.ErrorMessage)
                .Where(e => !string.IsNullOrEmpty(e))
                .ToList();

            var responseModel = new ResponseUpdateVM
            {
                state = false,
                nroCotizacion = ctx.Request.NroCotizacion,
                codError = "1",
                errors = modelErrors
            };

            string errorDetail = JsonHelper.Serialize(modelErrors);
            ctx.FlowLog.Warning("{Paso} Modelo inválido. Errores={Errores}", "901", modelErrors);
            quotationCORE.UpdStatusQuotationTeq(ctx.Request.NroCotizacion, 1, $"Error modelo // {errorDetail}");
            quotationCORE.InsertLog(ctx.NroLong, "901 - TECNICA - Modelo Invalido", "UpdateStatusQuotationVidaLey", JsonHelper.Serialize(responseModel), errorDetail, ctx.NidProc);

            result = Ok(new
            {
                success = false,
                quotationNumber = ctx.Request.NroCotizacion,
                errors = ModelState.Values.Select(s => s.Errors.Select(x => x.ErrorMessage).FirstOrDefault())
            });
            return false;
        }

        private async Task<IActionResult> ExecuteAsyncProcessing(QuotationContext ctx, string userCode, GenericResponseVM resultDelete, IBackgroundTaskQueue taskQueue)
        {
            ctx.Request.userCode = userCode;

            RegistrarTrazaFlujo(paso: "02 - TECNICA - Inicio Async", detalle: "Iniciando proceso asíncrono en segundo plano", ctx: ctx, destino: DestinoTraza.SoloBaseDatos, jsonParametros: JsonHelper.Serialize(resultDelete),
                                statusTeq: 5, detalleTeq: "Inicio de THREAD");

            var requestBackground = ctx.Request;

            await taskQueue.QueueBackgroundWorkItemAsync(async (serviceProvider, cancellationToken) =>
            {
                try
                {
                    await updateStatusVL(requestBackground, true).ConfigureAwait(false);
                }
                catch (Exception exBackground)
                {
                    LogControl.save($"Worker-{requestBackground.NroCotizacion}", $"Fallo asíncrono profundo: {exBackground}", "3");
                }
            }).ConfigureAwait(false);

            string mutatedRequest = JsonHelper.Serialize(ctx.Request);
            RegistrarTrazaFlujo(paso: "03 - TECNICA - Thread Lanzado", detalle: "Proceso recibido y Thread lanzado con éxito", ctx: ctx, destino: DestinoTraza.Ambos, jsonParametros: mutatedRequest,
                                statusTeq: 5, detalleTeq: "Lanzo el Thread");

            return Ok(new
            {
                success = true,
                quotationNumber = ctx.Request.NroCotizacion,
                errors = Array.Empty<string>(),
                errorCode = 0,
                messageError = string.Empty
            });
        }

        private IActionResult HandleGlobalException(QuotationContext ctx, Exception ex, Model.Request.UpdateStatusQuotationRequest fallbackRequest = null)
        {
            string nroCotizacion = ctx?.NroStr ?? fallbackRequest?.NroCotizacion ?? "0";
            RegistrarTrazaFlujo(paso: "999 - TECNICA - Error Servidor", detalle: ex.ToString(), ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Error, nroCotizacionFallback: nroCotizacion, ex: ex, incluirLogControl: true);
            quotationCORE.UpdStatusQuotationTeq(nroCotizacion, 2, $"Error desde el metodo principal del endpoint: {ex.Message}");

            return Ok(new
            {
                success = false,
                messageError = "Error en el servidor."
            });
        }
        #endregion

        #region Clases Internas de UpdateStatusQuotationVL - VL
        public class QuotationContext
        {
            public Model.Request.UpdateStatusQuotationRequest Request { get; }
            public string NroStr { get; }
            public long NroLong { get; }
            public int NroInt { get; }
            public string SerializedRequest { get; }
            public string NidProc { get; set; }
            public Serilog.ILogger FlowLog => VidaLeyFlowLog.For(NroStr, NidProc);

            public QuotationContext(Model.Request.UpdateStatusQuotationRequest request)
            {
                Request = request;
                NroStr = request.NroCotizacion.ToString();
                NroLong = Convert.ToInt64(request.NroCotizacion);
                NroInt = Convert.ToInt32(request.NroCotizacion);
                SerializedRequest = JsonHelper.Serialize(request);
                NidProc = string.Empty;
            }
        }
        #endregion

        #region Métodos de envio a Devmente - VL
        private async Task<GenericResponseVM> ProcessCoreDataAndRangesAsync(QuotationContext ctx, UpdStatusQuotationBM dataBm)
        {
            var resp = new GenericResponseVM();
            var swStep = System.Diagnostics.Stopwatch.StartNew();

            // 1. Carga Masiva Inicial en CORE VL
            var response = quotationCORE.SetDataVL(dataBm);
            if (response?.P_NCODE != true)
            {
                resp.ErrorCode = 1;
                // Si hubo excepción ORA, viene detallada en P_SERRORS
                resp.MessageError = !string.IsNullOrWhiteSpace(response?.P_SERRORS) ? $"Fallo SetDataVL: {response.P_SERRORS}"  : "El CORE VL rechazó la carga masiva inicial (P_NCODE = false)";

                RegistrarTrazaFlujo("908 - TECNICA - Fallo SetDataVL", resp.MessageError, ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Error, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 2, detalleTeq: resp.MessageError);
                return resp;
            }

            RegistrarTrazaFlujo("SETDATA", "SetDataVL completado exitosamente", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds);

            // 2. Procesamiento de Rangos
            swStep.Restart();
            resp = quotationCORE.ProcesaRangos(dataBm);
            if (resp.ErrorCode != 0)
            {
                string errorMsg = string.Join("|", resp.ErrorMessageList ?? []);
                RegistrarTrazaFlujo("909 - TECNICA - Fallo ProcesaRangos", $"ErrorCode: {resp.ErrorCode} | Errores: {errorMsg}", ctx: ctx, destino: DestinoTraza.Ambos, nivel: NivelTraza.Error, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 2, detalleTeq: $"Error al actualizar el tope => {resp.Message} // {errorMsg}");
                return resp;
            }

            string respSerialized = JsonHelper.Serialize(resp);
            RegistrarTrazaFlujo("01 - TECNICA - Rangos Procesados", "Procesamiento de rangos exitoso", ctx: ctx, destino: DestinoTraza.Ambos, jsonParametros: respSerialized, elapsedMs: swStep.ElapsedMilliseconds, statusTeq: 5, detalleTeq: $"Finalizacion de procedure de actualización de coberturas. Objeto Recibido = {respSerialized}");

            // 3. Integración Externa Devmente (Execute)
            if (resp.GenericFlag == 1)
            {
                RegistrarTrazaFlujo("02 - TECNICA - Integracion Devmente Inicio", "Flag de proceso true. Iniciando integración", ctx: ctx, destino: DestinoTraza.Ambos, jsonParametros: respSerialized, statusTeq: 5, detalleTeq: $"Flag de proceso de envio a DEVMENTE true. Inicio de proceso , {ctx.NidProc}");

                swStep.Restart();
                await new IntegrateToDevmente().Execute(resp.Transaction, ctx.NroInt).ConfigureAwait(false);

                RegistrarTrazaFlujo("06 - TECNICA - Devmente Execute Completado", "Llamada Execute completada exitosamente", ctx: ctx, elapsedMs: swStep.ElapsedMilliseconds);
            }

            return resp;
        }
        #endregion

        #region Métodos de creación de correo - VL
        private async Task SendBrokerNotification(QuotationContext ctx)
        {
            if (!quotationCORE.ValQuotationTeq(ctx.Request.NroCotizacion))
            {
                RegistrarTrazaFlujo("12 - TECNICA - Notificacion Broker", "Notificación al broker no aplica", ctx: ctx, destino: DestinoTraza.SoloSerilog);
                return;
            }

            string correos = string.Empty;
            try
            {
                correos = quotationCORE.ObtenerCorreoBroker(ctx.Request.NroCotizacion);
                if (string.IsNullOrEmpty(correos))
                {
                    RegistrarTrazaFlujo("12 - TECNICA - Notificacion Broker", "Broker sin correo registrado. No se envía notificación", ctx: ctx, destino: DestinoTraza.SoloSerilog, nivel: NivelTraza.Warning);
                    return;
                }

                string rejectedStatus = ELog.obtainConfig("RejectedStatusQuotationVL")?.ToString() ?? "11";
                string estadoTexto = ctx.Request.Estado == rejectedStatus ? "RECHAZADO" : "APROBADO";
                string subject = $"Tienes una notificación pendiente de la Cotización N°: {ctx.Request.NroCotizacion}.";
                string body = GenerarCuerpoCorreoBroker(ctx.Request.NroCotizacion, estadoTexto);

                await new SharedDA().SendMailAsync(correos, subject, body, true).ConfigureAwait(false);

                RegistrarTrazaFlujo(paso: "12 - TECNICA - Notificacion Broker", detalle: $"Correo enviado exitosamente al broker ({estadoTexto}) a: {correos}", ctx: ctx, destino: DestinoTraza.Ambos, endpoint: "UpdateStatusQuotationVidaLey - correo");
            }
            catch (Exception ex)
            {
                RegistrarTrazaFlujo(paso: "910 - TECNICA - Error Notificacion Broker", detalle: $"Fallo al enviar correo a: {correos}. Error: {ex.Message}", ctx: ctx, destino: DestinoTraza.Ambos,
                                    nivel: NivelTraza.Error, endpoint: "UpdateStatusQuotationVidaLey - error correo", ex: ex);
            }
        }

        /// <summary>
        /// Genera la plantilla HTML responsive para la notificación al broker usando Raw String Literals.
        /// </summary>
        private static string GenerarCuerpoCorreoBroker(object nroCotizacion, string estadoTexto) =>
            $$"""
            <html>
                <head>
                    <style>
                        .email-container { font-family: Arial, sans-serif; border: 1px solid #ddd; padding: 20px; width: 600px; margin: 0 auto; }
                        .header { background-color: #FFFFFF; padding: 10px; text-align: right; overflow: hidden; }
                        .header img { float: right; height: 70px; width: 300px; }
                        .header div { float: left; text-align: left; color: #ff6600; font-size: 18px; font-weight: bold; }
                        .content { background-color: #ECEBF2; padding: 20px; border-radius: 5px; margin-top: 20px; }
                        .content p { margin: 0; font-size: 16px; color: #333; }
                        .footer { text-align: center; margin-top: 20px; }
                        .footer a { margin: 0 10px; text-decoration: none; display: inline-block; width: 40px; height: 40px; background-color: #ff6600; border-radius: 50%; padding: 10px; box-sizing: border-box; }
                        .footer img { width: 100%; height: auto; display: block; }
                    </style>
                </head>
                <body>
                    <div class='email-container'>
                        <div class='header'>
                            <img src='https://storage-masivdrive.masivapp.com/11868/d5cfbe51-5db2-4014-bf2d-eef03704758f/a31cb1a1-5d67-4f84-8171-206eea20b408/7f4c1d34-9808-4f59-bc48-c62f68dedcb1.png' alt='Protecta Security'>                                     
                            <div><p style='color: #1D1B59;'> <strong style='color: #1D1B59;font-size: 18px;'>Protegemos lo que</strong><strong style='color: #F26D3D;font-size: 18px;'> más valoras</strong></p></div>
                        </div>
                        <div class='content'>
                            <p>Estimado/a,</p><br>
                            <p>Te informamos que su cotización N° <strong style='color: #1D1B59;'>{{nroCotizacion}}</strong> del producto Vida Ley Trabajadores ha sido  
                            <strong style='color: #1D1B59;'>{{estadoTexto}}</strong> por el área de Técnica.</p><br>
                            <p>Saludos Cordiales,</p><br>
                            <p><strong style='color: #1D1B59;'>Protecta Security</strong></p><br><br>            
                        </div>
                        <div class='footer'>
                            <p><strong style='color: #1D1B59;font-size: 14px;'>Encuéntranos en:</strong> </p><br>
                            <a href='https://protectasecurity.pe/'><img src='https://i.imgur.com/z4Q1XHs.png' alt='Website'></a>
                            <a href='https://www.youtube.com/channel/UCLDUNm7ULAC4jbie_7S8beQ'><img src='https://i.imgur.com/2SIANXd.png' alt='YouTube'></a>
                            <a href='https://www.facebook.com/ProtectaSecurity'><img src='https://i.imgur.com/oQ1pW9X.png' alt='Facebook'></a>
                            <a href='https://www.linkedin.com/company/protecta-compa-a-de-seguros/'><img src='https://i.imgur.com/bNRfglg.png' alt='LinkedIn'></a>
                            <a href='https://www.instagram.com/protectasecurity/'><img src='https://i.imgur.com/TFPmy9S.png' alt='Instagram'></a>
                        </div>
                    </div>
                </body>
            </html>
            """;
        #endregion

        /// <summary>
        /// Genera un código de proceso único, utilizado habitualmente para identificar y agrupar las transacciones o tramas de pólizas matrices.
        /// </summary>
        /// <param name="codUser">Código o identificador del usuario que solicita la generación del código.</param>
        /// <returns>Retorna una cadena con el código de proceso único generado.</returns>
        [Route("GenerarCodigoMatriz")]
        [HttpPost]
        public string GenerarCodigoMatriz([FromQuery] string codUser)
        {
            return ELog.generarCodigo(codUser);
        }

        [Route("GetQuotationCoverByNumQuotation")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<QuotationCoverVM> GetQuotationCoverByNumQuotation(string numCotizacion)
        {
            var data = quotationCORE.GetQuotationCoverByNumQuotation(int.Parse(numCotizacion));
            return data;
        }

        [Route("ReverseMovementsIncomplete")]
        [HttpPost]
        [SecurityValidationAttribute]
        public PremiumFixVM ReverseMovementsIncomplete(PremiumFixBM data)
        {
            return quotationCORE.ReverseMovementsIncomplete(data);
        }
    }
}