using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WSPlataforma.ApiServiceClient;
using WSPlataforma.Core;
using WSPlataforma.DA;
using WSPlataforma.Entities.CobranzasModel;
using WSPlataforma.Entities.MapfreIntegrationModel.BindingModel;
using WSPlataforma.Entities.MovementsModel.ViewModel;
using WSPlataforma.Entities.PolicyModel.BindingModel;
using WSPlataforma.Entities.PolicyModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.ValBrokerModel;
using WSPlataforma.Mappings;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util;
using VMpolicy = WSPlataforma.Entities.PolicyModel.ViewModel;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/PolicyManager")]
    // config global Cors and Add Atrribute Security for PD
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    //[SecurityValidationAttribute]
    // config global Cors and Security for PD
    public class PolicyController : ControllerBase
    {
        private PolicyCORE policyCORE = new PolicyCORE();
        private MapfreIntegrationController mapfreController = new MapfreIntegrationController();
        private SharedMethods sharedMethods = new SharedMethods();
        private PolicyDA policyDA = new PolicyDA();
        private QuotationDA QuotationDA = new QuotationDA();

        /// <summary>
        /// Valida las condiciones y reglas de negocio para la renovación de una póliza.
        /// </summary>
        /// <param name="policyRenew">Objeto que contiene los datos de la póliza a renovar.</param>
        /// <returns>Retorna el resultado de la validación, indicando si procede o no la renovación.</returns>
        [Route("ValidatePolicyRenov")]
        [HttpPost]
        [SecurityValidationAttribute]
        public VMpolicy.ResponseVM cancelMovement([FromBody] PolicyRenewBM policyRenew)
        {
            VMpolicy.ResponseVM response = new VMpolicy.ResponseVM();
            try
            {
                response = policyCORE.ValidatePolicyRenov(policyRenew);
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_SMESSAGE = ex.Message;
            }

            return response;
        }

        /// <summary>
        /// Realiza el reverso o cancelación de un movimiento o transacción previamente aplicada en la póliza.
        /// </summary>
        /// <param name="data">Objeto con la información requerida para anular el movimiento.</param>
        /// <returns>Retorna el estado de la operación de cancelación.</returns>
        [Route("CancelMovement")]
        [HttpPost]
        [SecurityValidationAttribute]
        public VMpolicy.ResponseVM cancelMovement([FromBody] PolicyMovementCancelBM data)
        {
            VMpolicy.ResponseVM response = new VMpolicy.ResponseVM();
            try
            {
                LogControl.save("CancelMovement-REVERSO_VL", JsonHelper.Serialize(data), "2");
                response = policyCORE.cancelMovement(data);
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_SMESSAGE = ex.Message;
                LogControl.save("CancelMovement-REVERSO_VL", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// Lista todos los tipos de transacciones disponibles para gestionar pólizas.
        /// </summary>
        /// <returns>Retorna un listado de transacciones maestras.</returns>
        [Route("GetTransactionAllList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<TransactionAllTypeVM> GetTransactionAllList()
        {
            return policyCORE.GetTransactionAllList();
        }

        /// <summary>
        /// Lista todos los movimientos aplicados a una póliza seleccionada o filtrada.
        /// </summary>
        /// <param name="data">Objeto con los parámetros de búsqueda de la póliza.</param>
        /// <returns>Retorna el historial de movimientos de la póliza.</returns>
        [Route("GetPolicyMovementsTransAllList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<PolicyMovAllVM> GetPolicyMovementsTransAllList([FromBody] PolicyTransactionAllSearchBM data)
        {
            return policyCORE.GetPolicyMovementsTransAllList(data);
        }

        /// <summary>
        /// Obtiene y lista los documentos adjuntos o generados de una póliza en base a su ruta en el servidor.
        /// </summary>
        /// <param name="sruta">Ruta del directorio físico o virtual de los documentos.</param>
        /// <returns>Retorna una lista de cadenas con las rutas o nombres de los documentos.</returns>
        [Route("GetDocuments")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<string> getDocuments([FromQuery] string sruta)
        {
            return sharedMethods.GetFilePathList(sruta);
        }

        /// <summary>
        /// Lista de manera consolidada todas las transacciones o pólizas registradas bajo los parámetros de búsqueda.
        /// </summary>
        /// <param name="data">Objeto de filtro para la búsqueda de pólizas.</param>
        /// <returns>Retorna el listado de las pólizas que coinciden con los criterios.</returns>
        [Route("GetPolicyTransactionAllList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<PolicyTransactionAllVM> GetPolicyTransactionAllList([FromBody] PolicyTransactionAllSearchBM data)
        {
            return policyCORE.GetPolicyTransactionAllList(data);
        }

        /// <summary>
        /// Devuelve la información principal (cabecera) requerida para la emisión o consulta de la póliza.
        /// </summary>
        /// <param name="nroCotizacion">Número de la cotización asociada.</param>
        /// <param name="typeMovement">Tipo de movimiento ejecutado.</param>
        /// <param name="userCode">Código del usuario que realiza la consulta.</param>
        /// <param name="trama">Indicador de uso de trama de asegurados.</param>
        /// <param name="FlagNoCIP">Indicador para validar cobros CIP.</param>
        /// <param name="flagTecnica">Indicador de derivación técnica.</param>
        /// <param name="stransac">Identificador de la transacción.</param>
        /// <param name="cot_detalle">Identificador de detalle de cotización.</param>
        /// <returns>Retorna los datos de cabecera de la póliza a emitir.</returns>
        [Route("PolizaEmitCab")]
        [HttpGet]
        //[SecurityValidationAttribute]
        public async Task<QuotationDetailVM> GetPolizaEmitCab([FromQuery] string nroCotizacion, [FromQuery] string typeMovement, [FromQuery] int userCode, [FromQuery] int trama = 0, [FromQuery] int FlagNoCIP = 0, [FromQuery] int flagTecnica = 0, [FromQuery] string stransac = null, [FromQuery] int cot_detalle = 0)
        {
            var response = new QuotationDetailVM();
            response = await policyCORE.GetPolizaEmitCab(nroCotizacion, typeMovement, userCode, FlagNoCIP, stransac, cot_detalle);
            response = string.IsNullOrEmpty(response.GenericResponse.MENSAJE) ? policyCORE.validarPendienteCIP(response.GenericResponse, nroCotizacion, typeMovement, FlagNoCIP, response) : response;
            var aseguradoList = new QuotationCORE().GetTramaAsegurado(response.GenericResponse.NID_PROC, response.GenericResponse.NBRANCH.ToString());
            response.GenericResponse.NFLAG_STRAME = aseguradoList.Count() > 0 ? 1 : 0;

            return response;
        }

        /// <summary>
        /// Lista la información del esquema comercial (corredor, broker o comercializador) de la póliza.
        /// </summary>
        /// <param name="nroCotizacion">Número de la cotización base.</param>
        /// <param name="isCotizacion">Flag que determina si es cotización activa.</param>
        /// <param name="stransac">Tipo de transacción.</param>
        /// <returns>Retorna el detalle de la estructura de comisiones y comercialización.</returns>
        [Route("PolizaEmitComer")]
        [HttpGet]
        //[SecurityValidationAttribute]
        public List<PolizaEmitComer> GetPolizaEmitComer([FromQuery] int nroCotizacion, [FromQuery] int isCotizacion, [FromQuery] string stransac = null)
        {
            return policyCORE.GetPolizaEmitComer(nroCotizacion, isCotizacion, stransac);
        }

        /// <summary>
        /// Lista la información del detalle de coberturas y configuración de la póliza.
        /// </summary>
        /// <param name="nroCotizacion">Número de la cotización.</param>
        /// <param name="userCode">Código de usuario de consulta.</param>
        /// <returns>Retorna los detalles técnicos y de configuración de la póliza.</returns>
        [Route("PolizaEmitDet")]
        [HttpGet]
        //[SecurityValidationAttribute]
        public List<PolizaEmitDet> GetPolizaEmitDet([FromQuery] int nroCotizacion, [FromQuery] int? userCode)
        {
            return policyCORE.GetPolizaEmitDet(nroCotizacion, userCode);
        }

        /// <summary>
        /// Obtiene el catálogo de tipos de renovación aplicables a la póliza.
        /// </summary>
        /// <param name="request">Filtros para obtener los tipos de renovación.</param>
        /// <returns>Retorna el listado de opciones de renovación disponibles.</returns>
        [Route("TipoRenovacion")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<TipoRenovacion> GetTipoRenovacion([FromBody] TypeRenBM request)
        {
            return policyCORE.GetTipoRenovacion(request);
        }

        /// <summary>
        /// Obtiene las frecuencias de pago (Mensual, Trimestral, Anual, etc.) permitidas según el tipo de renovación y producto.
        /// </summary>
        /// <param name="codrenovacion">Código del tipo de renovación elegido.</param>
        /// <param name="producto">Código del producto.</param>
        /// <returns>Retorna las frecuencias de pago parametrizadas.</returns>
        [Route("FrecuenciaPago")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<FrecuenciaPago> GetFrecuenciaPago([FromQuery] int codrenovacion, [FromQuery] int producto = 0)
        {
            return policyCORE.GetFrecuenciaPago(codrenovacion, producto);
        }

        /// <summary>
        /// Lista los motivos de anulación configurados en el sistema.
        /// </summary>
        /// <returns>Retorna el catálogo de motivos por los cuales una póliza puede ser anulada.</returns>
        [Route("MotivoAnulacion")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<AnnulmentVM> GetAnnulment()
        {
            return policyCORE.GetAnnulment();
        }

        /// <summary>
        /// Obtiene los tipos de endoso (inclusión, exclusión, modificación) permitidos para la póliza.
        /// </summary>
        /// <returns>Retorna el catálogo de tipos de endoso.</returns>
        [Route("TypeEndoso")]
        [HttpGet]
        //[SecurityValidationAttribute]
        public List<TypeEndoso> GetTypeEndoso()
        {
            return policyCORE.GetTypeEndoso();
        }

        /// <summary>
        /// Obtiene la información detallada y estructurada de la póliza desde su cotización.
        /// </summary>
        /// <param name="nroCotizacion">Número de la cotización.</param>
        /// <param name="nroTransac">Número de transacción interna.</param>
        /// <param name="tipo">Tipo de consulta solicitada.</param>
        /// <returns>Retorna el objeto con los detalles complejos de la póliza.</returns>
        [Route("PolizaCot")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<PolicyDetVM> GetPolizaCot([FromQuery] int nroCotizacion, [FromQuery] int nroTransac = 0, [FromQuery] int tipo = 0)
        {
            return policyCORE.GetPolizaCot(nroCotizacion, nroTransac, tipo);
        }

        /// <summary>
        /// Procesa y guarda la transacción de la póliza, evaluando pagos, notas de crédito, historial y adjuntos multipart.
        /// </summary>
        /// <remarks>
        /// Este endpoint recibe la data como parámetros de formulario (Form Data) para permitir el adjunto de archivos y procesa la actualización hacia Protecta y Mapfre.
        /// </remarks>
        /// <returns>Retorna el estado del registro y procesamiento de la transacción.</returns>
        [Route("TransactionPolicy")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public async Task<SalidadPolizaEmit> TransactionPolicy()
        {
            var response = new SalidadPolizaEmit() { P_COD_ERR = 0 };
            var response2 = new SalidadPolizaEmit();

            try
            {
                List<IFormFile> adjuntoList = new List<IFormFile>();
                if (Request.Form.Files.Count > 0)
                {
                    foreach (var file in Request.Form.Files.GetFiles("adjuntos"))
                    {
                        adjuntoList.Add(file);
                    }
                }

                var strProtecta = Request.Form["transaccionProtecta"].ToString();
                LogControl.save("TransactionPolicy", strProtecta, "2");
                var requestProtecta = !string.IsNullOrEmpty(strProtecta) ? JsonHelper.Deserialize<PolicyTransactionSaveBM>(strProtecta) : null;
                LogControl.save("TransactionPolicy", JsonHelper.Serialize(requestProtecta), "2");

                var strMapfre = Request.Form["transaccionMapfre"].ToString();
                var requestMapfre = !string.IsNullOrEmpty(strMapfre) ? JsonHelper.Deserialize<DeclararBM>(strMapfre) : null;

                var strBroker = Request.Form["transaccionBroker"].ToString()?.Trim();
                var requestBroker = (!string.IsNullOrEmpty(strBroker) && strBroker != "undefined" && strBroker != "null") ? JsonHelper.Deserialize<WSPlataforma.Entities.TransactModel.RequestTransact>(strBroker) : null;

                if (requestBroker != null)
                {
                    foreach (var item in requestBroker.P_DAT_BROKER)
                    {
                        response2 = policyCORE.UpdateNLocalBroker(item, requestProtecta);
                    }
                }

                var strNota = Request.Form["notaCredito"].ToString();
                var requestNotaCredito = !string.IsNullOrEmpty(strNota) && strNota != "null" ? JsonHelper.Deserialize<List<NotaCreditoModel>>(strNota) : null;
                response = response.P_COD_ERR == 0 ? insertNotaCreditoTemp(Convert.ToInt32(requestProtecta.P_NBRANCH), requestNotaCredito, response) : response;

                if (response.P_COD_ERR == 0)
                {
                    #region Eliminar registro de process payment
                    if (requestProtecta.P_SPAGO_ELEGIDO == "directo")
                    {
                        new QuotationCORE().deleteProcess(requestProtecta.P_NID_PROC);
                    }
                    #endregion

                    if (requestProtecta.P_NTYPE_TRANSAC == 8)
                    {
                        response = policyCORE.insertarHistorial(requestProtecta);
                    }

                    if (response.P_COD_ERR == 0)
                    {
                        requestProtecta.P_NIDPAYMENT = null;

                        LogControl.save("TransactionPolicy", "TrasactionSave" + JsonHelper.Serialize(requestProtecta), "2");
                        response = policyCORE.transactionSave(requestProtecta, adjuntoList);
                        LogControl.save("TransactionPolicy", JsonHelper.Serialize(response), "2");
                    }
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Hubo un error al generar los recibos. Favor de comunicarse con sistemas";
                LogControl.save("TransactionPolicy", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// Inserta y valida la información previa antes de generar la transacción de la póliza (Endosos, renovaciones, etc.).
        /// </summary>
        /// <remarks>
        /// Realiza validaciones de reglas de retroactividad y se encarga de enviar las notificaciones (ej. a Devmente) si se requieren aprobaciones técnicas.
        /// </remarks>
        /// <param name="data">Objeto con la data de la modificación o renovación requerida.</param>
        /// <returns>Retorna el estado de la evaluación pre-transaccional.</returns>
        [Route("RenewMod")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> RenewMod([FromBody] QuotationCabBM data)
        {
            LogControl.save("RenewMod", JsonHelper.Serialize(data), "2");

            var response = new QuotationResponseVM();

            if (data.TrxCode == "EN")
            {
                response = policyCORE.ProcesarEndosoVL(data);
                if (response.P_SAPROBADO == "A")
                {
                    var success = await SendNotificationToDevmente(data, data.P_SRUTA);
                    if (!success)
                    {
                        response.P_SMESSAGE = response.P_SMESSAGE
                            + Environment.NewLine
                            + "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                    }
                }
            }
            else
            {
                response = policyCORE.RenewMod(data);

                if (data.TrxCode == "EX")
                {
                    if (response.P_COD_ERR == 0)
                    {
                        TransactCORE transactCORE = new TransactCORE();
                        transactCORE.UpdateDevolvPri(data.NumeroCotizacion.Value, data.P_DEVOLVPRI);
                        new QuotationCORE().postInsertCatRangos("9", data.NumeroCotizacion.ToString());
                    }
                }

                // Validar retroactividad
                if (response.P_SAPROBADO == "A")
                {
                    var success = await SendNotificationToDevmente(data);
                    if (!success)
                    {
                        response.P_SMESSAGE = response.P_SMESSAGE
                            + Environment.NewLine
                            + "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                    }
                }
            }

            new QuotationDA().UpdateRangosEdad_VL(Convert.ToInt32(data.NumeroCotizacion.Value.ToString()), "PD_PROCESA_RANGO_X_ASOCIAR");
            new QuotationDA().update_table_peso(Convert.ToInt32(data.NumeroCotizacion.ToString()));
            new PolicyDA().getDatos_Procesar_Cobertura(Convert.ToInt32(data.NumeroCotizacion.ToString()));

            return response;
        }

        /// <summary>
        /// Equivalente a RenewMod, pero diseñado para procesar y almacenar documentos adjuntos (multipart/form-data) necesarios para la evaluación.
        /// </summary>
        /// <returns>Retorna el resultado de la validación y el estado de la carga de archivos en las rutas del servidor.</returns>
        [Route("RenewModFiles")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> RenewModFiles()
        {
            var response = new QuotationResponseVM();
            var objetoStr = Request.Form["objeto"].ToString();
            var data = JsonHelper.Deserialize<QuotationCabBM>(objetoStr);
            List<IFormFile> files = new List<IFormFile>();

            try
            {
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                if (files.Count > 0)
                {
                    string folderPath = files.Count > 0 ? ELog.obtainConfig("pathCotizacion") + data.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : String.Empty;
                    response = sharedMethods.ValidatePath<QuotationResponseVM>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                    {
                        return response;
                    }
                }

                LogControl.save("RenewModFiles", JsonHelper.Serialize(data), "2");

                if (data.TrxCode == "EN")
                {
                    response = policyCORE.ProcesarEndosoVL(data, files);
                    if (response.P_SAPROBADO == "A")
                    {
                        var success = await SendNotificationToDevmente(data, data.P_SRUTA);
                        if (!success)
                        {
                            response.P_SMESSAGE = response.P_SMESSAGE
                                + Environment.NewLine
                                + "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                        }
                    }
                }
                else
                {
                    response = policyCORE.RenewMod(data, files);
                    if (data.TrxCode == "EX")
                    {
                        if (response.P_COD_ERR == 0)
                        {
                            TransactCORE transactCORE = new TransactCORE();
                            transactCORE.UpdateDevolvPri(data.NumeroCotizacion.Value, data.P_DEVOLVPRI);
                            new QuotationCORE().postInsertCatRangos("9", data.NumeroCotizacion.ToString());
                        }
                    }

                    // Validar retroactividad
                    if (response.P_SAPROBADO == "A")
                    {
                        var success = await SendNotificationToDevmente(data, data.P_SRUTA);
                        if (!success)
                        {
                            response.P_SMESSAGE = response.P_SMESSAGE
                                + Environment.NewLine
                                + "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                        }
                    }
                }

                new PolicyDA().UpdateQuotationRmvFromRenewTransaction(data, response);
                new QuotationDA().UpdateRangosEdad_VL(Convert.ToInt32(data.NumeroCotizacion.Value.ToString()), "PD_PROCESA_RANGO_X_ASOCIAR");
                new QuotationDA().update_table_peso(Convert.ToInt32(data.NumeroCotizacion.ToString()));
                new PolicyDA().getDatos_Procesar_Cobertura(Convert.ToInt32(data.NumeroCotizacion.ToString()));

            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                response.P_SMESSAGE = ex.Message.ToString();
            }

            return response;
        }

        private async Task<bool> SendNotificationToDevmente(QuotationCabBM cotizacion, string ruta = "")
        {
            var success = false;
            string trx_code = cotizacion.IsDeclare ? "DECLARACION" : cotizacion.TrxCode;

            // Envio de notificacion al cotizador
            var responseVM = await new IntegrateToDevmente().Execute(trx_code, cotizacion.NumeroCotizacion, ruta);
            success = responseVM.ErrorCode == 0 ? true : false;

            return success;
        }

        /// <summary>
        /// Realiza la emisión final de la póliza, procesando todos los componentes del flujo (DPS, Notas de Crédito, Recibos, etc.).
        /// </summary>
        /// <remarks>
        /// Ejecuta el guardado definitivo tanto a nivel Protecta como Mapfre, generando números de póliza y registrando la firma/validación biométrica (DPS). Soporta carga de archivos.
        /// </remarks>
        /// <returns>Retorna los identificadores de la póliza emitida y el estado final del proceso.</returns>
        [Route("SavedPolicyEmit")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public async Task<SalidadPolizaEmit> SavePolizaEmit()
        {
            var response = new SalidadPolizaEmit() { P_COD_ERR = 0 };

            Int64 poliza1 = 0;
            Int64 poliza2 = 0;
            int nidpaymentVC = 0;

            try
            {
                List<IFormFile> adjuntoList = new List<IFormFile>();
                if (Request.Form.Files.Count > 0)
                {
                    foreach (var file in Request.Form.Files.GetFiles("adjuntos"))
                    {
                        adjuntoList.Add(file);
                    }
                }

                // Objeto Emisión Protecta
                var objProtectaStr = Request.Form["objeto"].ToString();
                LogControl.save("SavedPolicyEmit", objProtectaStr, "2");
                var requestProtecta = !string.IsNullOrEmpty(objProtectaStr) && objProtectaStr != "null" ? JsonHelper.Deserialize<List<SavePolicyEmit>>(objProtectaStr) : null;
                LogControl.save("SavedPolicyEmit", JsonHelper.Serialize(requestProtecta), "2");

                // Objeto Emision Mapfre
                var objMapfreStr = Request.Form["emisionMapfre"].ToString();
                var requestMapfre = !string.IsNullOrEmpty(objMapfreStr) && objMapfreStr != "null" ? JsonHelper.Deserialize<EmitirBM>(objMapfreStr) : null;

                var objNCStr = Request.Form["notaCredito"].ToString();
                var requestNotaCredito = !string.IsNullOrEmpty(objNCStr) && objNCStr != "null" ? JsonHelper.Deserialize<List<NotaCreditoModel>>(objNCStr) : null;
                response = response.P_COD_ERR == 0 ? insertNotaCreditoTemp(requestProtecta[0].P_NBRANCH, requestNotaCredito, response) : response;

                if (response.P_COD_ERR == 0)
                {
                    foreach (var policyEmit in requestProtecta)
                    {
                        #region Eliminar registro de process payment
                        if (policyEmit.P_SPAGO_ELEGIDO == "directo")
                        {
                            new QuotationCORE().deleteProcess(policyEmit.P_NID_PROC);
                        }
                        #endregion

                        if (response.P_COD_ERR == 0)
                        {
                            response = await validarRetroactividad(policyEmit);

                            response = response.P_COD_ERR == 0 ? registrarDPS(policyEmit) : response;

                            policyEmit.P_AMBOS_PRODUCTOS_SCTR = 0;

                            policyEmit.P_NCOT_NC = requestNotaCredito != null ? 1 : 0;

                            nidpaymentVC = Convert.ToInt32(policyEmit.P_NIDPAYMENT);
                            policyEmit.P_NIDPAYMENT = null;

                            new QuotationDA().update_table_peso(Convert.ToInt32(policyEmit.P_NID_COTIZACION));
                            new PolicyDA().getDatos_Procesar_Cobertura(policyEmit.P_NID_COTIZACION);

                            response = response.P_COD_ERR == 0 ? policyCORE.SavePolizaEmit(policyEmit, adjuntoList) : response;
                            LogControl.save("SavedPolicyEmit", JsonHelper.Serialize(response), "2");

                            response = response.P_COD_ERR == 0 ? historialSCTR(policyEmit, response, requestMapfre, ref poliza1, ref poliza2) : response;

                            response = response.P_COD_ERR == 0 ? insertHistTrama(policyEmit, response) : response;

                        }
                    }

                    if (response.P_COD_ERR == 0)
                    {
                        response.P_POL_PENSION = poliza1;
                        response.P_POL_SALUD = poliza2;
                        response.P_POL_VLEY = poliza1;
                        response.P_POL_AP = poliza1;
                        response.P_NPOLICY_ = poliza1.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Hubo un error al generar la póliza. Favor de comunicarse con sistemas";

                LogControl.save("SavedPolicyEmit", ex.ToString(), "3");
            }

            return response;
        }

        private SalidadPolizaEmit insertNotaCreditoTemp(int branch, List<NotaCreditoModel> requestNotaCredito, SalidadPolizaEmit response)
        {
            if (requestNotaCredito != null)
            {
                response = new SharedCORE().insertNCTemp(requestNotaCredito);
            }

            return response;
        }

        private SalidadPolizaEmit historialSCTR(SavePolicyEmit policyEmit, SalidadPolizaEmit response, EmitirBM requestMapfre, ref long poliza1, ref long poliza2)
        {
            poliza1 = response.P_NPOLICY;
            return response;
        }

        [NonAction]
        public SalidadPolizaEmit registrarDPS(SavePolicyEmit data)
        {
            var response = new SalidadPolizaEmit() { P_COD_ERR = 0 };

            if (data.datosDPS != null)
            {
                policyCORE.regBIO(data.P_NID_COTIZACION, data.datosDPS.P_NRODOCUMENTO, data.datosDPS.P_NOMCLIENTE, data.datosDPS.P_ALGORITMO, data.datosDPS.P_PORCSIMILITUD, data.datosDPS.P_URLIMAGEN, data.datosDPS.P_FECHAEVAL, data.datosDPS.P_TIPOVAL, data.datosDPS.P_CODIGOVER);
                policyCORE.UpdateDatosPer(data.datosDPS.P_CODCONTRATANTE, data.datosDPS.P_PRIVACIDAD.ToString());
            }

            return response;
        }

        [NonAction]
        public async Task<SalidadPolizaEmit> validarRetroactividad(SavePolicyEmit data)
        {
            var response = new SalidadPolizaEmit() { P_COD_ERR = 0 };
            response = await ValidateRetroactivity(data.P_NID_COTIZACION, data.P_NUSERCODE, data.P_DSTARTDATE, "EM", data.FlagCambioFecha, data.P_NBRANCH.ToString(), data.P_NPRODUCT.ToString());

            return response;
        }

        [NonAction]
        public SalidadPolizaEmit insertHistTrama(SavePolicyEmit policyEmit, SalidadPolizaEmit response)
        {
            var trama = new ValidaTramaBM()
            {
                NID_COTIZACION = policyEmit.P_NID_COTIZACION,
                NTYPE_TRANSAC = "1",
                NID_PROC = policyEmit.P_NID_PROC
            };
            new QuotationCORE().insertHistTrama(trama);

            return response;
        }

        /// <summary>
        /// Valida las reglas lógicas y restricciones configuradas a nivel de base de datos antes de permitir operar con una póliza.
        /// </summary>
        /// <param name="nroCotizacion">Número de cotización en evaluación.</param>
        /// <param name="idTipo">Identificador del tipo de regla o evaluación.</param>
        /// <param name="perfil">Perfil del usuario solicitante.</param>
        /// <param name="origen">Sistema o módulo de origen (por defecto "COT").</param>
        /// <returns>Retorna los resultados de las reglas de validación evaluadas.</returns>
        [Route("valTransactionPolicy")]
        [HttpGet]
        [SecurityValidationAttribute]
        public SalidadPolizaEmit valTransactionPolicy([FromQuery] int nroCotizacion, [FromQuery] int idTipo = 0, [FromQuery] int perfil = 0, [FromQuery] string origen = "COT")
        {
            return policyCORE.valTransactionPolicy(nroCotizacion, idTipo, perfil, origen);
        }

        /// <summary>
        /// Obtiene parámetros de configuración dinámicos según una clave de variable enviada.
        /// </summary>
        /// <param name="stype">Tipo o identificador de la configuración deseada.</param>
        /// <returns>Retorna la lista de valores de configuración.</returns>
        [Route("getDataConfig")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ConfigVM> getDataConfig([FromQuery] string stype)
        {
            return policyCORE.getDataConfig(stype);
        }

        /// <summary>
        /// Realiza la inserción o actualización de registros en la tabla de pagos previos (Pre-Payment) para integraciones con PAGOEFECTIVO o KUSHKI.
        /// </summary>
        /// <param name="data">Datos del estado de pre-pago (CIP) a registrar.</param>
        /// <returns>Retorna la respuesta de la capa de datos indicando éxito o error.</returns>
        [Route("insertPrePayment")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<SalidadPolizaEmit> insertPrePayment([FromBody] PrePaymentBM data)
        {
            var response = new SalidadPolizaEmit();

            try
            {
                LogControl.save("insertPrePayment-CIP", JsonHelper.Serialize(data), "2");
                response = await policyCORE.insertPrePayment(data);
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = Convert.ToInt32(ELog.obtainConfig("codigo_NO"));
                response.P_MESSAGE = ex.Message;
                LogControl.save("insertPrePayment", ex.ToString(), "3");
            }

            return response;
        }

        [NonAction]
        async public Task<SalidadPolizaEmit> ValidateRetroactivity(int cotizacion, int usercode, string startdate, string transac, int flagCambioFecha, string ramo, string producto)
        {

            var quotationCab = new QuotationCabBM()
            {
                P_NBRANCH = Convert.ToInt32(ramo),
                P_NPRODUCT = Convert.ToInt32(producto),
                RetOP = 2,
                NumeroCotizacion = cotizacion,
                P_NUSERCODE = usercode,
                P_DSTARTDATE = startdate,
                P_DSTARTDATE_ASE = startdate,
                TrxCode = transac,
                FlagCambioFecha = flagCambioFecha
            };
            var responseRetro = new QuotationCORE().ValidateRetroactivity(quotationCab);
            var result = new SalidadPolizaEmit()
            {
                P_COD_ERR = responseRetro.P_NCODE,
                P_MESSAGE = responseRetro.P_SMESSAGE
            };

            if (transac == "IN" || transac == "EM")
            {
                new QuotationCORE().UpdateFechaEfectoAsegurado(quotationCab);
            }

            if (result.P_COD_ERR == 4)
            {
                result.P_MESSAGE = result.P_MESSAGE + " Se procede con la derivación al área técnica.";
                var success = await SendNotificationToDevmente(quotationCab);
                if (!success)
                {
                    result.P_MESSAGE = result.P_MESSAGE
                        + Environment.NewLine
                        + "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                }
            }
            return result;
        }

        /// <summary>
        /// Procesa internamente las tramas (archivos/data masiva) de estado de asegurados (ej. Vida Ley).
        /// </summary>
        /// <param name="data">Cabecera de cotización y detalles de la trama a procesar.</param>
        /// <returns>Retorna el estado de aprobación de la trama o la derivación técnica pertinente.</returns>
        [Route("ProcesarTramaEstado")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> ProcesarTramaEstado([FromBody] QuotationCabBM data)
        {
            var objeto = JsonHelper.Serialize(data);
            var response = new QuotationResponseVM();
            response = policyCORE.ProcesarTramaEstado(data);
            if (response.P_SAPROBADO == "A")
            {
                data.TrxCode = "EM";
                var success = await SendNotificationToDevmente(data, data.P_SRUTA);
                if (!success)
                {
                    response.P_SMESSAGE = response.P_SMESSAGE
                        + Environment.NewLine
                        + "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                }
            }

            return response;
        }

        /// <summary>
        /// Recibe, valida y procesa una trama de estado masiva adjuntando archivos físicos al servidor.
        /// </summary>
        /// <returns>Retorna el estado de la lectura del archivo, validación y respuesta técnica.</returns>
        [Route("ProcesarTramaEstadoFiles")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<QuotationResponseVM> ProcesarTramaEstadoFiles()
        {
            var response = new QuotationResponseVM();
            var objEstadoStr = Request.Form["objEstado"].ToString();
            var data = JsonHelper.Deserialize<QuotationCabBM>(objEstadoStr);
            List<IFormFile> files = new List<IFormFile>();

            try
            {
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                if (files.Count > 0)
                {
                    string folderPath = files.Count > 0 ? ELog.obtainConfig("pathCotizacion") + data.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : String.Empty;
                    response = sharedMethods.ValidatePath<QuotationResponseVM>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                    {
                        return response;
                    }
                }

                response = policyCORE.ProcesarTramaEstado(data, files);
                if (response.P_SAPROBADO == "A")
                {
                    data.TrxCode = "EM";
                    var success = await SendNotificationToDevmente(data, data.P_SRUTA);
                    if (!success)
                    {
                        response.P_SMESSAGE = response.P_SMESSAGE
                            + Environment.NewLine
                            + "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                response.P_SMESSAGE = ex.Message.ToString();
            }

            return response;
        }

        /// <summary>
        /// Finaliza y ejecuta la emisión masiva de los certificados individuales vinculados a una póliza matriz procesada por trama.
        /// </summary>
        /// <returns>Retorna el resultado general de la emisión de certificados e invoca procesos asíncronos (Jobs).</returns>
        [Route("EmitirCertificadoEstado")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public SalidadPolizaEmit EmitirCertificadoEstado()
        {
            var response = new SalidadPolizaEmit();
            var objCEStr = Request.Form["objetoCE"].ToString();
            var requestProtecta = !string.IsNullOrEmpty(objCEStr) && objCEStr != "null" ? JsonHelper.Deserialize<List<SavePolicyEmit>>(objCEStr) : null;

            LogControl.save("EmitirCertificadoEstado", JsonHelper.Serialize(requestProtecta), "2");
            try
            {
                var tipoRegt = new QuotationDA().postInsertCatRangos("12", requestProtecta[0].P_NID_COTIZACION.ToString());

                foreach (var policyEmit in requestProtecta)
                {

                    var requestCertificado = new SavePolicyEmitMapper(policyEmit).Map();
                    var responseEmit = new QuotationCORE().finalizarCotizacionEstadoVL(requestCertificado);
                    responseEmit = responseEmit.cod_error == 0 ? new QuotationCORE().TRAS_CARGA_ASE(requestCertificado) : responseEmit;
                    responseEmit = responseEmit.cod_error == 0 ? new QuotationCORE().INS_JOB_CLOSE_SCTR(requestCertificado) : responseEmit;
                    response.P_COD_ERR = responseEmit.cod_error;
                    response.P_MESSAGE = responseEmit.message;
                    response.P_NPOLICY = (long)requestCertificado.policy;
                    response.P_POL_VLEY = (long)requestCertificado.policy;

                }

                if (tipoRegt != "13" && tipoRegt != "0")
                {
                    new QuotationDA().update_table_peso(Convert.ToInt32(requestProtecta[0].P_NID_COTIZACION));
                    new PolicyDA().getDatos_Procesar_Cobertura(requestProtecta[0].P_NID_COTIZACION);
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                response.P_MESSAGE = "Hubo un error al generar la póliza. Favor de comunicarse con sistemas";
                LogControl.save("EmitirCertificadoEstado", ex.ToString(), "3");
            }

            return response;

        }

        /// <summary>
        /// Genera los cupones de pago o códigos CIP integrándose con el servicio externo de PAGOEFECTIVO.
        /// </summary>
        /// <remarks>
        /// Este proceso desencripta la información solicitada desde el front, invoca el servicio de recaudo y asocia el ID de pago a la cotización activa.
        /// </remarks>
        /// <returns>Retorna el objeto JSON devuelto por PagoEfectivo y el estado del registro interno.</returns>
        [Route("GenerarCIPTransaccionesPD")]
        [HttpPost]
        public async Task<CIPGeneradoResponse> GenerarCIPTransaccionesPD()
        {
            CIPGeneradoResponse response = new CIPGeneradoResponse();
            CIPGeneradoBM data = new CIPGeneradoBM();
            string json = "";
            string url = "";
            try
            {

                SalidadPolizaEmit responseInsertPrepay = new SalidadPolizaEmit();
                List<IFormFile> fileList = new List<IFormFile>();
                foreach (var file in Request.Form.Files)
                {
                    fileList.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(fileList);

                //string jsonData = HttpContext.Current.Request.Params.Get("dataTransaccionesPD"); //AVS - INTERCONEXION SABSA 
                //data = JsonHelper.Deserialize<CIPGeneradoBM>(HttpContext.Current.Request.Params.Get("dataTransaccionesPD"));

                string encryptedData = Request.Form["dataTransaccionesPD"].ToString();
                string decryptedJson = AesEncryptionHelper.Decrypt(encryptedData);
                string jsonData = decryptedJson;
                data = JsonHelper.Deserialize<CIPGeneradoBM>(decryptedJson);

                LogControl.save("GenerarCIPTransaccionesPD", "DATA: " + JsonHelper.Serialize(data), "2");
                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "01 - Se obtiene data del Front", "PagoEfectivo", JsonHelper.Serialize(data), null, data.idProcess.ToString());

                WebServiceUtil webServiceUtil = new WebServiceUtil();

                object objetoCip = data.dataCIPBM;

                #region BuildJson_PolizaPrePay
                PrePaymentBM prepayment = CrearPrepayments(data).First();
                prepayment = dataPrepayment(prepayment, data.savedPolicyList);

                PrePaymentLogBM prepaymentItem_log = CrearPrepaymentLog(prepayment, JsonHelper.Serialize(objetoCip), jsonData, data);
                await policyCORE.insertPrePayment_log(prepaymentItem_log);
                #endregion

                if (Convert.ToInt32(data.dataCIPBM.ramo) == 73)
                {
                    bool nFLAG = false;
                    nFLAG = QuotationDA.PD_FLAG_APROCOT();
                    if (nFLAG)
                    {
                        var dataInsCot = new PolicyTransactionSaveBM
                        {
                            P_NID_COTIZACION = Convert.ToInt32(data.dataCIPBM.quotationNumber),
                            P_NUSERCODE = data.dataCIPBM.codUser,
                            P_SCOMMENT = null,
                            P_SRUTA = null,
                            P_NPRODUCTO = data.dataCIPBM.ramo
                        };


                        //INSERTA EL MOV 2
                        try
                        {
                            policyDA.insertarAprobCotiza(dataInsCot, 2, null);
                        }
                        catch (Exception)
                        {
                        }

                    }
                }

                url = ELog.obtainConfig("PagoGeneraCIP");
                json = await webServiceUtil.invocarServicio(JsonHelper.Serialize(objetoCip), url, data.token, servicesCIP: true);

                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "02 - Respuesta del servicio", "PagoEfectivo", JsonHelper.Serialize(json), null, data.idProcess.ToString());

                if (!string.IsNullOrEmpty(json))
                {
                    response.cipResponse = JsonHelper.Deserialize<CIPResponse>(json);

                    bool validacion = response.cipResponse != null ? response.cipResponse.exito : response.data.success;

                    if (validacion)
                    {
                        if (data.actualizarCotizacion != null)
                        {
                            var statuschanges = new QuotationCORE().ChangeStatusVL(data.actualizarCotizacion, fileList);
                            #region Eliminar registro de process payment
                            if (statuschanges.ErrorCode == 0)
                            {
                                if (new string[] { "voucher", "directo" }.Contains(data.actualizarCotizacion.pagoElegido))
                                {
                                    var idProcess = new QuotationCORE().GetProcessCodePD(data.actualizarCotizacion.QuotationNumber);
                                    new QuotationCORE().deleteProcess(idProcess);
                                }
                            }
                            #endregion
                            if (statuschanges.StatusCode == 0)
                            {
                                var responsecab = GetPolizaEmitCab(data.quotationNumber.ToString(), "1", data.userCode, FlagNoCIP: 1).Result;
                                var genericResponse = responsecab.GenericResponse;
                                if (genericResponse.COD_ERR == "0")
                                {
                                    prepayment = dataPrepayment(prepayment, data.savedPolicyList, genericResponse);
                                    prepayment.idProcess = genericResponse.NID_PROC;
                                    responseInsertPrepay = await policyCORE.insertPrePayment(prepayment);
                                    if (responseInsertPrepay.P_COD_ERR == 0)
                                    {
                                        response.valid = true;
                                        response.approve = true;
                                    }
                                    else
                                    {
                                        response.valid = true;
                                        response.approve = false;
                                        response.P_MESSAGE = "Hubo un problema al Generar el CIP. Favor de comunicarse con sistemas.";
                                    }
                                }
                                else
                                {
                                    response.approve = false;
                                    response.P_COD_ERR = Convert.ToInt32(genericResponse.COD_ERR);
                                    response.P_MESSAGE = "Problemas con la obtención de los datos de la cotización. Favor de comunicarse con sistemas.";
                                }
                            }
                            else
                            {
                                response.approve = false;
                                response.P_COD_ERR = statuschanges.StatusCode;
                                response.P_MESSAGE = "Problemas con la Actualización de la cotización. Favor de comunicarse con sistemas.";
                            }
                        }
                        else
                        {
                            responseInsertPrepay = await policyCORE.insertPrePayment(prepayment);

                            if (responseInsertPrepay.P_COD_ERR == 0)
                            {
                                var flagJson = policyDA.UdpJsonCIP(jsonData, data.quotationNumber, data.dataCIPBM.ExternalId);
                                response.valid = true;
                                response.approve = true;
                            }
                            else
                            {
                                response.valid = true;
                                response.approve = false;
                                response.P_COD_ERR = responseInsertPrepay.P_COD_ERR;
                                response.P_MESSAGE = "Hubo un problema al Generar el CIP. Favor de comunicarse con sistemas.";
                            }
                        }
                    }
                    else
                    {
                        response.P_COD_ERR = 1;
                        response.P_MESSAGE = "Problemas con la generación de CIP. Favor de comunicarse con sistemas.";
                    }
                }
                else
                {
                }

                new QuotationDA().update_table_peso(Convert.ToInt32(data.quotationNumber));
                new PolicyDA().getDatos_Procesar_Cobertura(data.quotationNumber);


                return response;
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString() + " " + "Hubo un problema con la generación de CIP. Favor de comunicarse con sistemas.";
                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "03 - Error en el servicio", "PagoEfectivo", JsonHelper.Serialize(data), ex.ToString(), data.idProcess.ToString());
                return response;
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Hubo un problema con la generación de CIP. Favor de comunicarse con sistemas.";
                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "03 - Error en el servicio", "PagoEfectivo", JsonHelper.Serialize(data), ex.ToString(), data.idProcess.ToString());
                return response;
            }

        }

        /// <summary>
        /// Genera los enlaces/cupones de pago (Smartlinks) integrándose con la pasarela KUSHKI.
        /// </summary>
        /// <remarks>
        /// Desencripta los datos locales, formatea el JSON necesario para Kushki (cliente, detalle), invoca la API externa y almacena los enlaces resultantes en la tabla de pagos.
        /// </remarks>
        /// <returns>Retorna la estructura y URL de pagos devueltas por Kushki.</returns>
        [Route("GenerarCIPKushkiTransaccionesPD")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<CIPGeneradoKushkiResponse> GenerarCIPKushkiTransaccionesPD()
        {
            string url = ELog.obtainConfig("PagoGeneraCIP_Kushki");

            CIPGeneradoKushkiResponse response = new CIPGeneradoKushkiResponse();
            CIPGeneradoBM data = new CIPGeneradoBM();
            WebServiceUtil webServiceUtil = new WebServiceUtil();

            try
            {
                SalidadPolizaEmit responseInsertPrepay = new SalidadPolizaEmit();
                List<IFormFile> fileList = new List<IFormFile>();
                foreach (var file in Request.Form.Files)
                {
                    fileList.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(fileList);

                //string jsonData = HttpContext.Current.Request.Params.Get("dataTransaccionesPD");
                //data = JsonHelper.Deserialize<CIPGeneradoBM>(HttpContext.Current.Request.Params.Get("dataTransaccionesPD"));

                string encryptedData = Request.Form["dataTransaccionesPD"].ToString();
                string decryptedJson = AesEncryptionHelper.Decrypt(encryptedData);
                string jsonData = decryptedJson;
                var state = 0;
                data = JsonHelper.Deserialize<CIPGeneradoBM>(decryptedJson);
                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "01 - BACK CIP - Proceso de pago Kushki", "KUSHKI", "DATA 1: " + JsonHelper.Serialize(data), null, data.dataCIPBM.ExternalId.ToString());

                if (data?.dataCIPBM?.ramo?.ToString()?.Trim() != "73")
                {
                    state = new PolicyDA().get_Kushki_Error();

                    if (state == 2)
                    {
                        data.dataCIPBM.nombres = String.Empty;
                        data.dataCIPBM.mixta = 0;
                        data.dataCIPBM.ExternalId_EPS = String.Empty;
                        data.idProcess_EPS = String.Empty;
                    }
                    else if (state == 3)
                    {
                        data.dataCIPBM.nombres = String.Empty;
                        data.dataCIPBM.mixta = 0;
                        data.dataCIPBM.ExternalId_EPS = String.Empty;
                        data.idProcess_EPS = String.Empty;
                    }
                    else
                    {
                    }
                }

                var lista_cliente = CrearCliente<cliente_kushki>(data);
                var lista_detalle = CrearListaDetalle<detalle_kushki>(data);
                var cip = (CIPRequest_Kushki)CrearCIPRequest(data, lista_cliente, lista_detalle, false);
                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "02 - BACK CIP - Proceso de pago Kushki", "KUSHKI", "CIP: " + JsonHelper.Serialize(cip), null, data.dataCIPBM.ExternalId.ToString());

                if (data.flagRelanzarCip != 1 && state != 1)
                {
                    var validacion = await policyDA.getExistsCupon(data.idProcess);
                    if (validacion.P_ORDER == 1)
                    {
                        response.P_COD_ERR = 2;
                        response.valid = true;
                        response.approve = true;
                        response.P_MESSAGE = "Ya existe una generación de cupones, validar en la consulta de cotización.";
                        return response;
                    }
                }

                if (state == 1)
                {
                    throw new Microsoft.AspNetCore.Http.BadHttpRequestException("Solicitud inválida (error forzado)", 400);
                }

                #region BuildJson_PolizaPrePay
                PrePaymentBM prepaymentItem = CrearPrepayments(data).First();
                prepaymentItem = dataPrepayment(prepaymentItem, data.savedPolicyList);

                var cipRequest = JsonHelper.Serialize(cip);

                PrePaymentLogBM prepaymentItem_log = CrearPrepaymentLog(prepaymentItem, cipRequest, jsonData, data);
                await policyCORE.insertPrePayment_log(prepaymentItem_log);
                #endregion

                #region BuildClass_ErrorPrePay
                PrePaymentErrorBM prePaymentError = new PrePaymentErrorBM();
                prePaymentError.P_PRE_PAYMENT = prepaymentItem;
                prePaymentError.P_SJSON_CIP = jsonData;
                prePaymentError.P_NID_COTIZACION = data.quotationNumber;
                prePaymentError.P_NID_PROC = data.dataCIPBM.ExternalId;
                prePaymentError.P_NTIPO_PAGO_KUSHKI = data.dataCIPBM.tipoPago;
                #endregion

                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "03 - BACK CIP - Proceso de pago Kushki", "KUSHKI", "DATA 2: " + JsonHelper.Serialize(data), null, data.dataCIPBM.ExternalId.ToString());

                string json = await webServiceUtil.invocarServicioKushki(JsonHelper.Serialize(cip), url, data.token, servicesCIP: true);

                new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "04 - BACK CIP - Proceso de pago Kushki", "KUSHKI", "JSON :" + JsonHelper.Serialize(json), null, data.dataCIPBM.ExternalId.ToString());

                if (!string.IsNullOrEmpty(json))
                {
                    response = JsonHelper.Deserialize<CIPGeneradoKushkiResponse>(json);
                    bool validacion = response.data.success;
                    new QuotationDA().InsertLog(Convert.ToInt64(data.quotationNumber), "05 - BACK CIP - Proceso de pago Kushki", "KUSHKI", "RESPONSE :" + JsonHelper.Serialize(response) + "\n" + "PREPAYMENTITEM: " + JsonHelper.Serialize(prepaymentItem), null, data.dataCIPBM.ExternalId.ToString());

                    if (validacion)
                    {
                        responseInsertPrepay = await policyCORE.insertPrePayment(prepaymentItem);

                        if (responseInsertPrepay.P_COD_ERR == 0)
                        {
                            var flagJson = policyDA.UdpJsonCIP(jsonData, data.quotationNumber, data.dataCIPBM.ExternalId, data.dataCIPBM.tipoPago);
                            response.valid = true;
                            response.approve = true;
                            new QuotationDA().update_table_peso(Convert.ToInt32(data.quotationNumber));
                            new PolicyDA().getDatos_Procesar_Cobertura(data.quotationNumber);
                        }
                        else
                        {
                            response.valid = true;
                            response.approve = false;
                            response.P_COD_ERR = responseInsertPrepay.P_COD_ERR;
                            response.P_MESSAGE = "Hubo un problema al Generar el CIP. Favor de comunicarse con sistemas.";
                            RegistrarLogError(Convert.ToInt64(data.quotationNumber), "991 - BACK CIP - Error proceso de pago Kushki", data?.dataCIPBM?.ExternalId?.ToString(), data, response, prePaymentError, json);
                        }
                    }
                    else
                    {
                        prePaymentError.P_NSTATE_PREPAY = -1;
                        await InsertPrePaymentErrorSCTR(prePaymentError);
                        response.P_COD_ERR = 1;
                        response.P_MESSAGE = "Problemas con la generación de CIP. Favor de comunicarse con sistemas.";
                        RegistrarLogError(Convert.ToInt64(data.quotationNumber), "992 - BACK CIP - Error proceso de pago Kushki", data?.dataCIPBM?.ExternalId?.ToString(), data, response, prePaymentError, json);
                    }
                }
                else
                {
                    ActualizarEnlacesKushki(data, null);
                    prePaymentError.P_NSTATE_PREPAY = -2;
                    await InsertPrePaymentErrorSCTR(prePaymentError);
                    RegistrarLogError(Convert.ToInt64(data.quotationNumber), "993 - BACK CIP - Error proceso de pago Kushki", data?.dataCIPBM?.ExternalId?.ToString(), data, response, prePaymentError, json);
                }

                return response;
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString() + " " + "Hubo un problema con la generación de CIP. Favor de comunicarse con sistemas.";
                RegistrarLogError(Convert.ToInt64(data.quotationNumber), "994 - BACK CIP - Error proceso de pago Kushki", data?.dataCIPBM?.ExternalId?.ToString(), data, response, null, null, ex.ToString());
                return response;
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Hubo un problema con la generación de CIP. Favor de comunicarse con sistemas.";
                RegistrarLogError(Convert.ToInt64(data.quotationNumber), "995 - BACK CIP - Error proceso de pago Kushki", data?.dataCIPBM?.ExternalId?.ToString(), data, response, null, null, ex.ToString());
                return response;
            }
        }

        [NonAction]
        public PrePaymentBM dataPrepayment(PrePaymentBM request, string savedPolicyList, PolizaEmitCAB responsecab = null)
        {
            var policyCore = new PolicyCORE();
            var jsonSettings = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            int freqPagoInt = responsecab != null ? Convert.ToInt32(responsecab.FREQ_PAGO) : 0;
            object objectToSerialize;

            if (request.typeTransaction == 1)
            {
                var saveEmitList = JsonHelper.Deserialize<List<SavePolicyEmitDataBM>>(savedPolicyList, jsonSettings);

                foreach (var item in saveEmitList)
                {
                    item.P_NIDPAYMENT = 0;

                    if (responsecab != null)
                    {
                        item.P_NID_PROC = responsecab.NID_PROC;
                        item.P_SCOLTIMRE = responsecab.TIP_RENOV;
                        item.P_NPAYFREQ = freqPagoInt;
                    }
                    else
                    {
                        item.P_PAYPF = 1;
                    }
                }
                objectToSerialize = saveEmitList;
            }
            else
            {
                var saveEmitSingle = JsonHelper.Deserialize<PolicyTransactionDataCIPBM>(savedPolicyList, jsonSettings);

                saveEmitSingle.P_NIDPAYMENT = 0;

                if (responsecab != null)
                {
                    saveEmitSingle.P_NID_PROC = responsecab.NID_PROC;
                    saveEmitSingle.P_SCOLTIMRE = responsecab.TIP_RENOV;
                    saveEmitSingle.P_NPAYFREQ = freqPagoInt;
                }
                else
                {
                }
                objectToSerialize = saveEmitSingle;
            }

            request.jsonPrt = JsonHelper.Serialize(objectToSerialize, jsonSettings);

            return request;
        }

        /// <summary>
        /// Descarga la plantilla estructurada de Excel requerida para cargar o modificar tramas masivas de asegurados.
        /// </summary>
        /// <param name="data">Filtros base requeridos para generar la plantilla adecuada.</param>
        /// <returns>Retorna el archivo de plantilla convertido a formato Base64.</returns>
        [Route("downloadExcelVL")]
        [HttpPost]
        [SecurityValidationAttribute]
        public ResponseAccountStatusVM GetPlantillaVidaLey([FromBody] GetTrama data)
        {

            var response = new PolicyCORE().DownloadExcelPlantillaVidaLey(data);

            return response;

        }

        /// <summary>
        /// Obtiene y consulta la comisión específica registrada para un producto particular (ej. Vida Ley).
        /// </summary>
        /// <param name="data">Criterios de búsqueda para evaluar la tasa o monto de comisión.</param>
        /// <returns>Retorna la estructura de la comisión vigente asociada.</returns>
        [Route("getCommissionVL")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public CommissionVLVM getCommissionVL([FromBody] CommissionVLBM data)
        {
            return policyCORE.getCommissionVL(data);
        }

        /// <summary>
        /// Realiza un reprocesamiento forzado (relanzamiento) para generar documentos de un movimiento o póliza que pudieron fallar.
        /// </summary>
        /// <remarks>
        /// Elimina archivos residuales previos en la ruta especificada antes de solicitar la re-creación.
        /// </remarks>
        /// <param name="data">Parámetros de la póliza y rutas de documentos a regenerar.</param>
        /// <returns>Retorna el estado del reproceso documental.</returns>
        [Route("relanzarDocumento")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<VMpolicy.ResponseVM> relanzarDocumento([FromBody] RelanzarDocumentoVM data)
        {
            var response = new VMpolicy.ResponseVM();
            try
            {
                if (data.srutalist != null && data.srutalist.Count > 0)
                {
                    foreach (var item in data.srutalist)
                    {
                        new SharedMethods().DeleteFiles(item);
                    }
                }
                else
                {
                    new SharedMethods().DeleteFiles(data.sruta);
                }

                response = policyCORE.relanzarDocumento(data);

                LogControl.save("relanzarEPS", "PASO 1: " + response.ToString(), "2");


                response.P_NCODE = response.P_NCODE != "1" ? "0" : response.P_NCODE;
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_SMESSAGE = ex.Message;
                LogControl.save("relanzarDocumento", ex.ToString(), "3");
            }

            return response;
        }

        [NonAction]
        public async Task<IActionResult> InsertPrePaymentErrorSCTR([FromBody] PrePaymentErrorBM prePayment)
        {
            ErrorCode errorCode = new ErrorCode();
            await policyCORE.insertPrePayment(prePayment.P_PRE_PAYMENT);
            errorCode = policyDA.UdpJsonCIP(prePayment.P_SJSON_CIP, prePayment.P_NID_COTIZACION, prePayment.P_NID_PROC, prePayment.P_NTIPO_PAGO_KUSHKI);
            errorCode = await policyCORE.UpdateNstatePrepay(prePayment);
            return Ok(errorCode);
        }

        /// <summary>
        /// Recibe y registra eventos de error o seguimiento capturados de manera directa desde la interfaz del usuario (Frontend).
        /// </summary>
        /// <param name="data">Objeto con el payload del log de UI (mensajes, trazas, usuarios).</param>
        [Route("LogFrontend")]
        [HttpPost]
        [SecurityValidationAttribute]
        public void SaveLog([FromBody] LogFrontend data)
        {
            policyCORE.SaveLog(data);

        }

        /// <summary>
        /// Descarga reportes administrativos o técnicos generados en torno a la póliza o al grupo de asegurados.
        /// </summary>
        /// <param name="data">Parámetros que especifican el tipo de reporte solicitado.</param>
        /// <returns>Retorna los datos binarios del reporte generado listos para descarga.</returns>
        [Route("DownloadInsuredReport")]
        [HttpPost]
        [SecurityValidationAttribute]
        public InsuredReportResponse DownloadInsuredReport([FromBody] InsuredReportIn data)
        {
            return policyCORE.DownloadInsuredReport(data);

        }

        [NonAction]
        //Inicio SCTR-179
        public List<KushkiResponse> GetLinkKushki(string id_sctr, string id_eps)
        {
            return policyCORE.GetLinkKushki(id_sctr, id_eps);
        }
        //Fin SCTR-179

        private T CrearCliente<T>(CIPGeneradoBM data) where T : new()
        {
            try
            {
                dynamic cliente = new T();
                cliente.nombres = data.dataCIPBM.nombres;
                cliente.idTipoDocumento = data.dataCIPBM.tipoDocumento;
                cliente.numeroDocumento = data.dataCIPBM.numeroDocumento;
                cliente.correo = data.dataCIPBM.correo;
                cliente.telefono = data.dataCIPBM.telefono;

                if (cliente is cliente_kushki kushki)
                    kushki.apellidoPaterno = data.dataCIPBM.Apellidos;
                else if (cliente is cliente_eps eps)
                    eps.apellidos = data.dataCIPBM.Apellidos;

                return cliente;
            }
            catch
            {
                return default;
            }
        }

        private List<T> CrearListaDetalle<T>(CIPGeneradoBM data) where T : new()
        {
            var lista_detalle = new List<T>();

            try
            {
                var info = data.dataCIPBM;
                bool esKushki = typeof(T) == typeof(detalle_kushki);
                string correo = esKushki ? info.correo : null;

                void AddDetalle(string idProducto, string monto, string externalId)
                    => lista_detalle.Add(CrearDetalle<T>(idProducto, monto, externalId, correo));

                AddDetalle(info.producto, info.monto, info.ExternalId);
                return lista_detalle;
            }
            catch (Exception ex)
            {
                LogControl.save("CrearListaDetalle", ex.ToString(), "3");
            }

            return lista_detalle;
        }

        private T CrearDetalle<T>(string idProducto, string monto, string externalId, string correo = null) where T : new()
        {
            dynamic detalle = new T();
            detalle.idProducto = idProducto;
            detalle.monto = monto;
            detalle.externalId = externalId;

            if (detalle is detalle_kushki && correo != null)
                detalle.correo = correo;

            return detalle;
        }

        private List<PrePaymentBM> CrearPrepayments(CIPGeneradoBM data)
        {
            PrePaymentBM Nuevo(string idProcess) => new PrePaymentBM
            {
                idProcess = idProcess,
                quotationNumber = data.quotationNumber,
                typeTransaction = data.typeTransaction,
                userCode = data.userCode
            };

            var list = new List<PrePaymentBM>();

            if (data.dataCIPBM.mixta == 1)
            {
                list.Add(Nuevo(data.idProcess));
                list.Add(Nuevo(data.idProcess_EPS));
            }
            else
            {
                list.Add(Nuevo(data.idProcess));
            }

            return list;
        }

        private PrePaymentLogBM CrearPrepaymentLog(PrePaymentBM prepaymentItem, string cipRequest, string jsonData, CIPGeneradoBM data)
        {
            return new PrePaymentLogBM
            {
                quotationNumber = prepaymentItem.quotationNumber,
                idProcess = prepaymentItem.idProcess,
                typeTransaction = prepaymentItem.typeTransaction,
                jsonPrt = prepaymentItem.jsonPrt,
                jsonLnk = cipRequest,
                jsonCip = jsonData,
                tipoPago = data.dataCIPBM.tipoPago
            };
        }

        private object CrearCIPRequest(CIPGeneradoBM data, object lista_cliente, object lista_detalle, bool isEps = false)
        {
            try
            {
                if (isEps)
                {
                    return new CIPRequest_Multiple
                    {
                        tipoSolicitud = data.dataCIPBM.tipoSolicitud,
                        tipoPago = "1",
                        cliente = (cliente_eps)lista_cliente,
                        codigoCanal = data.dataCIPBM.codigoCanal,
                        idUsuario = data.dataCIPBM.codUser.ToString(),
                        idMoneda = data.dataCIPBM.Moneda,
                        conceptoPago = data.dataCIPBM.conceptoPago,
                        idRamo = data.dataCIPBM.ramo,
                        montoTotal = data.dataCIPBM.monto,
                        detalle = (List<detalle_eps>)lista_detalle
                    };
                }
                else
                {
                    return new CIPRequest_Kushki
                    {
                        tipoSolicitud = data.dataCIPBM.tipoSolicitud,
                        tipoPago = data.dataCIPBM.tipoPago,
                        cliente = (cliente_kushki)lista_cliente,
                        codigoCanal = data.dataCIPBM.codigoCanal,
                        idUsuario = data.dataCIPBM.codUser.ToString(),
                        idMoneda = data.dataCIPBM.Moneda,
                        idRamo = data.dataCIPBM.ramo,
                        montoTotal = data.dataCIPBM.monto,
                        detalle = (List<detalle_kushki>)lista_detalle
                    };
                }
            }
            catch (Exception ex)
            {
                LogControl.save("CrearCIPRequest", ex.ToString(), "3");
                return null;
            }
        }

        private void ActualizarEnlacesKushki(CIPGeneradoBM data, CIPGeneradoKushkiResponse response = null)
        {
            var info = data.dataCIPBM;
            string id_sctr = string.Empty, id_link_sctr = string.Empty, tipo_pago_sctr = string.Empty;
            string id_eps = string.Empty, id_link_eps = string.Empty, tipo_pago_eps = string.Empty;

            if (response?.data?.cupones != null)
            {
                bool aplicaSctr = info.mixta == 1 || (info.mixta == 0 && info.producto == "1");
                bool aplicaEps = info.mixta == 1 || (info.mixta == 0 && info.producto == "2");

                id_sctr = !string.IsNullOrWhiteSpace(info.ExternalId) && aplicaSctr ? info.ExternalId : string.Empty;
                id_eps = !string.IsNullOrWhiteSpace(info.ExternalId_EPS) && aplicaEps ? info.ExternalId_EPS : string.Empty;

                var cupones = response.data.cupones;
                id_link_sctr = cupones.FirstOrDefault()?.url ?? string.Empty;
                id_link_eps = cupones.Count > 1 ? cupones[1].url : id_link_sctr;

                tipo_pago_sctr = info.tipoPago ?? string.Empty;
                tipo_pago_eps = info.tipoPago ?? string.Empty;
            }
            else
            {
                var list = GetLinkKushki(info.ExternalId, info.ExternalId_EPS) ?? new List<KushkiResponse>();

                if (info.producto == "1")
                {
                    id_sctr = info.ExternalId;
                    id_link_sctr = list.FirstOrDefault(x => x.product == 1)?.link ?? string.Empty;
                    tipo_pago_sctr = info.tipoPago;
                }

                if (info.producto_EPS == "2")
                {
                    id_eps = info.ExternalId_EPS;
                    id_link_eps = list.FirstOrDefault(x => x.product == 2)?.link ?? string.Empty;
                    tipo_pago_eps = info.tipoPago;
                }
                //Fin SCTR-179
            }

            new PolicyDA().Udp_link_kushki(id_sctr, id_eps, id_link_sctr, id_link_eps, tipo_pago_sctr, tipo_pago_eps, "COD. LINK KUSHKI GENERADOS");
        }

        private void RegistrarLogError(long numCotizacion, string codigoMensaje, string extIdSeguro, CIPGeneradoBM data, CIPGeneradoKushkiResponse response = null, PrePaymentErrorBM prePaymentError = null, string jsonResponse = null, string excepcion = null)
        {
            string dataStr = data != null ? JsonHelper.Serialize(data) : "-";
            string responseStr = response != null ? JsonHelper.Serialize(response) : "-";
            string prepayErrorStr = prePaymentError != null ? JsonHelper.Serialize(prePaymentError) : "-";
            string jsonStr = !string.IsNullOrEmpty(jsonResponse) ? JsonHelper.Serialize(jsonResponse) : "-";

            string payload = $@"DATA: {dataStr}
                             RESPONSE: {responseStr}
                             PREPAYMENTERROR: {prepayErrorStr}
                             JSON: {jsonStr}";

            new QuotationDA().InsertLog(numCotizacion, codigoMensaje, "KUSHKI", payload, excepcion, extIdSeguro);
        }

        /// <summary>
        /// Realiza una validación interna para consultar y recuperar links de cupones Kushki si es que ya existen y están vigentes en base de datos, evitando generar duplicados.
        /// </summary>
        /// <returns>Retorna la lista de cupones activos o un mensaje indicando que no hay cupones previos.</returns>
        [Route("ValCipKushkiPD")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<CIPGeneradoKushkiResponse> ValCipKushkiPD()
        {
            CIPGeneradoKushkiResponse response = new CIPGeneradoKushkiResponse();
            CIPGeneradoBM data = new CIPGeneradoBM();

            string encryptedData = Request.Form["dataTransaccionesPD"].ToString();
            string decryptedJson = AesEncryptionHelper.Decrypt(encryptedData);
            data = JsonHelper.Deserialize<CIPGeneradoBM>(decryptedJson);

            try
            {
                var validacion = await policyDA.getExistsCupon(data.idProcess);
                return response;
            }
            catch (Exception ex)
            {
                response.valid = false;
                response.approve = false;
                response.statusCode = 500;
                response.statusDescription = "Error interno del servidor";
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message;

                return response;
            }
        }

        /// <summary>
        /// Servicio encargado de realizar la validación de facturación.
        /// </summary>
        /// <param name="data">Objeto <see cref="ValPolicy"/> que contiene los datos de la póliza requeridos para la validación.</param>
        /// <returns>Un objeto <see cref="ValPolicy"/> con los resultados y el estado de la validación de facturación.</returns>
        [Route("GetValFact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public ValPolicy GetValFact(ValPolicy data)
        {
            return policyCORE.GetValFact(data);
        }

        /// <summary>
        /// Reporte de Poliza - Excel
        /// AP: Luis Sánchez Rojas - MG
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Route("GetPolicyTransactionAllListExcel")]
        [HttpPost]
        [SecurityValidationAttribute]
        public string GetPolicyTransactionAllListExcel(PolicyTransactionAllSearchBM data)
        {
            return policyCORE.GetPolicyTransactionAllListExcel(data);
        }

        /// <summary>
        /// Generacion de Facturas
        /// </summary>
        [Route("valBilling")]
        [HttpPost]
        [SecurityValidationAttribute]
        public VMpolicy.ResponseVM valBilling(ValBillingBM data)
        {
            VMpolicy.ResponseVM response = new VMpolicy.ResponseVM();
            try
            {
                response = policyCORE.valBilling(data);
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_SMESSAGE = ex.Message;
            }

            return response;
        }

        [Route("GetInsuredForTransactionPolicy")]
        [HttpPost]
        [SecurityValidationAttribute]
        public InsuredPolicyResponse GetInsuredForTransactionPolicy(PolicyInsuredFilter _data)
        {
            return policyCORE.GetInsuredForTransactionPolicy(_data);
        }


        [Route("UpdateInsuredPolicy")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<Entities.PolicyModel.ViewModel.ResponseVM> UpdateInsuredPolicy(UpdateInsuredPolicy _data)
        {

            var response = policyCORE.UpdateInsuredPolicy(_data);
            if (response.P_NCODE == "0")
            {
                var rq = new RelanzarDocumentoVM();
                rq.npolicy = (long)_data.npolicy;
                rq.nbranch = _data.nbranch;
                rq.nproduct = _data.nproduct;
                rq.nidheaderproc = _data.nidheaderproc;
                rq.suser = _data.suser;

                DeleteFiles(_data.sruta);
                var rpta = await relanzarDocumento(rq);
                response.P_NCODE = rpta.P_NCODE;
                if (response.P_NCODE == "1")
                {
                    response.P_SMESSAGE = "EL ASEGURADO FUE ACTUALIZADO, PERO HUBO UN ERROR EN EL RELANZAMIENTO DE DOCUMENTOS";
                }
            }

            return response;
        }

        private void DeleteFiles(string sruta)
        {
            try
            {
                Directory.Delete(sruta, true);
            }
            catch (Exception ex)
            {

            }
        }
    }
}