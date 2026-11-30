using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WSPlataforma.Core;
using WSPlataforma.DA;
using WSPlataforma.Entities.TransactModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/TransactManager")]
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    public class TransactController : ControllerBase
    {
        private TransactCORE transactCORE = new TransactCORE();
        private SharedMethods sharedMethods = new SharedMethods();

        /// <summary>
        /// Inserta o actualiza la información principal de un trámite.
        /// </summary>
        /// <remarks>
        /// Este endpoint procesa la solicitud como Multipart/Form-Data, permitiendo el adjunto de múltiples archivos de sustento y cartas de agenciamiento que se guardan físicamente en el servidor.
        /// </remarks>
        /// <returns>Retorna el estado de la operación y el código de trámite generado o actualizado.</returns>
        [Route("InsUpdTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse InsUpdTransact()
        {
            RequestTransact request = new RequestTransact();
            List<IFormFile> files = new List<IFormFile>();
            List<IFormFile> filesCarta = new List<IFormFile>();
            TransactResponse response = new TransactResponse();
            TransactResponse response2 = new TransactResponse();
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    if (file.Name.IndexOf("carta_agenciamiento_") > -1)
                    {
                        filesCarta.Add(file);
                    }
                    else
                    {
                        files.Add(file);
                    }
                }

                ValFiles.ValidateFileFormatsOrThrow(files);
                ValFiles.ValidateFileFormatsOrThrow(filesCarta);

                var objetoStr = Request.Form["objeto"].ToString();
                request = JsonHelper.Deserialize<RequestTransact>(objetoStr);

                string folderPath = "";
                string folderPathCarta = "";
                if (files.Count > 0)
                {
                    folderPath = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";

                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;

                }
                if (filesCarta.Count > 0)
                {
                    folderPathCarta = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\broker\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPathCarta, filesCarta);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                request.P_SRUTA = folderPath;
                request.P_SLETTER_AGENCY = folderPathCarta;

                if (request.P_NID_TRAMITE != 0)
                {
                    response = transactCORE.UpdateTransact(request);
                }
                else
                {
                    response = transactCORE.InsertTransact(request);
                }
                new PolicyDA().UpdateQuotationRmvFromRenewTransaction(request, response);
                if (response.P_COD_ERR == 0)    //R.P.
                {

                    if (request.P_STRANSAC == "RE")
                    {
                        foreach (var dep in request.P_DAT_BROKER)
                        {
                            dep.P_NID_TRAMITE = response.P_NID_TRAMITE;
                            response2 = transactCORE.InsertDepBrkTramite(dep);
                        }
                    }
                }

                if (response.P_COD_ERR == 0)
                {
                    if (files.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in files)
                        {
                            string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath), file.FileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                    if (filesCarta.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPathCarta)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPathCarta));
                        }

                        foreach (var file in filesCarta)
                        {
                            try
                            {
                                string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPathCarta), file.FileName);
                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                }
                            }
                            catch (Exception)
                            {
                            }

                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("InsUpdTransact", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                //response.P_MESSAGE = "Error en el servidor. - " + ex.Message;
                response.P_MESSAGE = "Error en el servidor.";
                LogControl.save("InsUpdTransact", ex.ToString(), "3");
            }
            return response;
        }

        /// <summary>
        /// Obtiene la información de los usuarios asociados a un trámite específico o perfil.
        /// </summary>
        /// <param name="request">Objeto con los parámetros de búsqueda de usuarios del trámite.</param>
        /// <returns>Retorna la lista de usuarios encontrados.</returns>
        [Route("GetUsersTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<UserTransact> GetUsersTransact(RequestTransact request)
        {
            return transactCORE.GetUsersTransact(request);
        }

        /// <summary>
        /// Asigna un trámite a un usuario, bandeja o área de operaciones específica.
        /// </summary>
        /// <remarks>
        /// Soporta la carga de archivos adjuntos (Multipart/Form-Data) para el sustento de la asignación.
        /// </remarks>
        /// <returns>Retorna el estado y confirmación de la asignación del trámite.</returns>
        [Route("AsignarTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse AsignarTransact()
        {
            RequestTransact request = new RequestTransact();
            List<IFormFile> files = new List<IFormFile>();
            TransactResponse response = new TransactResponse();
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                var objetoStr = Request.Form["objeto"].ToString();
                request = JsonHelper.Deserialize<RequestTransact>(objetoStr);

                string folderPath = "";
                if (files.Count > 0)
                {
                    folderPath = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";

                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                request.P_SRUTA = folderPath;

                new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "AsignarTransact - 1", JsonHelper.Serialize(request), "2");

                response = transactCORE.AsignarTransact(request);
                new PolicyDA().UpdateQuotationRmvFromRenewTransaction(request, response);

                if (response.P_COD_ERR == 0)
                {
                    if (files.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in files)
                        {
                            string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath), file.FileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("AsignarTransact", ex.ToString(), "3");
                new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "AsignarTransact - ERROR", ex.Message.ToString() + "\n" + JsonHelper.Serialize(response), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                //response.P_MESSAGE = "Error en el servidor. - " + ex.Message;
                response.P_MESSAGE = "Error en el servidor.";
                LogControl.save("AsignarTransact", ex.ToString(), "3");
                new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "AsignarTransact - ERROR", ex.Message.ToString() + "\n" + JsonHelper.Serialize(response), "3");
            }

            new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "AsignarTransact - 2", JsonHelper.Serialize(response), "2");

            return response;
        }

        /// <summary>
        /// Obtiene el historial completo de eventos y cambios de estado de un trámite.
        /// </summary>
        /// <param name="request">Objeto con el número identificador del trámite.</param>
        /// <returns>Retorna la lista de registros históricos (tracking) del trámite.</returns>
        [Route("GetHistTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<TransactModel> GetHistTransact(RequestTransact request)
        {
            return transactCORE.GetHistTransact(request);
        }

        /// <summary>
        /// Ejecuta la derivación o transferencia de un trámite hacia otra instancia o estado dentro del flujo.
        /// </summary>
        /// <remarks>
        /// Valida la creación del trámite si no existe, procesa documentos adjuntos (Multipart) y actualiza el estado correspondiente.
        /// </remarks>
        /// <returns>Retorna el estado de la derivación ejecutada.</returns>
        [Route("InsertDerivarTransact")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public TransactResponse InsertDerivarTransact()
        {
            RequestTransact request = new RequestTransact();
            List<IFormFile> files = new List<IFormFile>();
            TransactResponse response = new TransactResponse();
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                var objetoStr = Request.Form["objeto"].ToString();
                LogControl.save("InsertDerivarTransact", objetoStr, "2");
                request = JsonHelper.Deserialize<RequestTransact>(objetoStr);

                string folderPath = "";
                if (files.Count > 0)
                {
                    folderPath = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;

                }
                request.P_SRUTA = folderPath;
                response = transactCORE.InsertDerivarTransact(request);

                if (response.P_COD_ERR == 0)
                {
                    if (files.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in files)
                        {
                            string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath), file.FileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("InsertDerivarTransact", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                //response.P_MESSAGE = "Error en el servidor. - " + ex.Message;
                response.P_MESSAGE = "Error en el servidor.";
                LogControl.save("InsertDerivarTransact", ex.ToString(), "3");
            }
            return response;
        }

        /// <summary>
        /// Obtiene el catálogo maestro de los posibles estados que puede tomar un trámite (ej. Ingresado, Derivado, Finalizado, etc.).
        /// </summary>
        /// <returns>Retorna la lista de estados configurados para trámites.</returns>
        [Route("GetStatusListTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<StatusTransact> GetStatusListTransact()
        {
            return transactCORE.GetStatusListTransact();
        }

        /// <summary>
        /// Realiza la búsqueda y listado paginado de los trámites existentes en el sistema.
        /// </summary>
        /// <param name="dataToSearch">Objeto con los filtros de búsqueda (fechas, usuario, número de cotización, etc.).</param>
        /// <returns>Retorna una estructura genérica con los resultados de la búsqueda.</returns>
        [Route("GetTransactList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public GenericResponseTransact GetTransactList(TransactSearchRequest dataToSearch)
        {
            return transactCORE.GetTransactList(dataToSearch);
        }

        /// <summary>
        /// Genera y obtiene un reporte exportable en formato Excel (.xlsx) con la lista de trámites consultados.
        /// </summary>
        /// <param name="dataToSearch">Objeto con los filtros de búsqueda a aplicar en el reporte.</param>
        /// <returns>Retorna la URL o cadena Base64 del archivo generado.</returns>
        [Route("GetExcelTransactList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public string GetExcelTransactList(TransactSearchRequest dataToSearch)
        {
            return transactCORE.GetExcelTransactList(dataToSearch);
        }

        /// <summary>
        /// Obtiene la información detallada y actual de un trámite específico.
        /// </summary>
        /// <param name="request">Objeto que contiene el identificador del trámite a buscar.</param>
        /// <returns>Retorna los datos completos estructurados del trámite.</returns>
        [Route("GetInfoTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactModel GetInfoTransact(RequestTransact request)
        {
            return transactCORE.GetInfoTransact(request);
        }

        /// <summary>
        /// Inserta un nuevo evento, comentario o documento en el historial de un trámite existente.
        /// </summary>
        /// <remarks>
        /// Soporta la subida de archivos para enriquecer el historial y el seguimiento del caso.
        /// </remarks>
        /// <returns>Retorna el estado de la inserción del evento en el historial.</returns>
        [Route("InsertHistTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse InsertHistTransact()
        {
            RequestTransact request = new RequestTransact();
            List<IFormFile> files = new List<IFormFile>();
            TransactResponse response = new TransactResponse();
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                var objetoStr = Request.Form["objeto"].ToString();
                request = JsonHelper.Deserialize<RequestTransact>(objetoStr);

                string folderPath = "";
                if (files.Count > 0)
                {
                    folderPath = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                request.P_SRUTA = folderPath;

                new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "InsertHistTransact - 1", JsonHelper.Serialize(request), "2");

                response = transactCORE.InsertHistTransact(request);

                if (response.P_COD_ERR == 0)
                {
                    if (files.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in files)
                        {
                            string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath), file.FileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("InsertHistTransact", ex.ToString(), "3");
                new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "InsertHistTransact - ERROR", response + "\n" + JsonHelper.Serialize(ex.Message), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                //response.P_MESSAGE = "Error en el servidor. - " + ex.Message;
                response.P_MESSAGE = "Error en el servidor.";
                LogControl.save("InsertHistTransact", ex.ToString(), "3");
                new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "InsertHistTransact - ERROR", response + "\n" + JsonHelper.Serialize(ex.Message), "3");
            }
            new QuotationDA().InsertEventLog(Convert.ToInt64(request.P_NID_COTIZACION.ToString()), null, null, "InsertHistTransact - 2", JsonHelper.Serialize(response), "2");
            return response;
        }

        /// <summary>
        /// Obtiene la última información registrada o el último estado actualizado de un trámite.
        /// </summary>
        /// <param name="request">Objeto con el número identificador del trámite a evaluar.</param>
        /// <returns>Retorna el modelo con los últimos datos asociados al trámite.</returns>
        [Route("GetInfoLastTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactModel GetInfoLastTransact(RequestTransact request)
        {
            return transactCORE.GetInfoLastTransact(request);
        }

        /// <summary>
        /// Actualiza la información del corredor (broker) o comercializador asociado a un trámite o cotización específica.
        /// </summary>
        /// <remarks>
        /// Soporta la validación y subida de archivos adjuntos asociados al cambio de corredor.
        /// </remarks>
        /// <returns>Retorna la respuesta de la capa de datos indicando si la actualización fue exitosa.</returns>
        [Route("UpdateBroker")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse UpdateBroker()
        {
            RequestTransact request = new RequestTransact();
            List<IFormFile> files = new List<IFormFile>();
            TransactResponse response = new TransactResponse();
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                var objetoStr = Request.Form["objeto"].ToString();
                LogControl.save("UpdateBroker", objetoStr, "2");
                request = JsonHelper.Deserialize<RequestTransact>(objetoStr);

                string folderPath = "";
                if (files.Count > 0)
                {
                    folderPath = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                request.P_SRUTA = folderPath;

                response = transactCORE.UpdateBroker(request);

                if (response.P_COD_ERR == 0)
                {
                    if (files.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in files)
                        {
                            string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath), file.FileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("UpdateBroker", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                //response.P_MESSAGE = "Error en el servidor. - " + ex.Message;
                response.P_MESSAGE = "Error en el servidor.";
                LogControl.save("UpdateBroker", ex.ToString(), "3");
            }
            return response;
        }

        /// <summary>
        /// Valida los permisos o el acceso de un usuario para operar, visualizar o interactuar con un trámite.
        /// </summary>
        /// <param name="request">Objeto con los datos del usuario y trámite a validar.</param>
        /// <returns>Retorna el resultado de validación de los permisos requeridos.</returns>
        [Route("ValidateAccess")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public TransactResponse ValidateAccess(RequestTransact request)
        {
            return transactCORE.ValidateAccess(request);
        }

        /// <summary>
        /// Obtiene los datos de la vigencia o póliza anterior vinculada a un trámite, generalmente para fines de renovación.
        /// </summary>
        /// <param name="request">Objeto de consulta asociado al trámite.</param>
        /// <returns>Retorna la información de fechas e histórico de vigencia.</returns>
        [Route("GetVigenciaAnterior")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public GenericResponseTransact GetVigenciaAnterior(RequestTransact request)
        {
            return transactCORE.GetVigenciaAnterior(request);
        }

        /// <summary>
        /// Ejecuta el proceso de finalización, cierre o conclusión operativa de un trámite en el sistema.
        /// </summary>
        /// <param name="request">Objeto con los datos necesarios para realizar el cierre del trámite.</param>
        /// <returns>Retorna el estado final tras la ejecución del cierre.</returns>
        [Route("FinalizarTramite")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse FinalizarTramite(RequestTransact request)
        {
            return transactCORE.FinalizarTramite(request);
        }

        /// <summary>
        /// Ejecuta el proceso de anulación o cancelación lógica de un trámite que se encuentra en curso.
        /// </summary>
        /// <remarks>
        /// Permite la recepción de documentos adjuntos para sustentar legalmente el motivo de la anulación.
        /// </remarks>
        /// <returns>Retorna el estado de la anulación solicitada.</returns>
        [Route("AnularTramite")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse AnularTramite()
        {
            RequestTransact request = new RequestTransact();
            List<IFormFile> files = new List<IFormFile>();
            TransactResponse response = new TransactResponse();
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    files.Add(file);
                }

                ValFiles.ValidateFileFormatsOrThrow(files);

                var objetoStr = Request.Form["objeto"].ToString();
                LogControl.save("AnularTramite", objetoStr, "2");
                request = JsonHelper.Deserialize<RequestTransact>(objetoStr);

                string folderPath = "";
                if (files.Count > 0)
                {
                    folderPath = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                request.P_SRUTA = folderPath;

                response = transactCORE.AnularTramite(request);

                if (response.P_COD_ERR == 0)
                {
                    if (files.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in files)
                        {
                            string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath), file.FileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("AnularTramite", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                //response.P_MESSAGE = "Error en el servidor. - " + ex.Message;
                response.P_MESSAGE = "Error en el servidor.";
                LogControl.save("AnularTramite", ex.ToString(), "3");
            }
            return response;
        }

        /// <summary>
        /// Obtiene las opciones, reglas de negocio o datos del perfil de operaciones aplicables al flujo de un trámite en curso.
        /// </summary>
        /// <param name="request">Objeto que incluye información del trámite a consultar.</param>
        /// <returns>Retorna el objeto configurado según el perfil de operaciones.</returns>
        [Route("PerfilTramiteOpe")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse PerfilTramiteOpe(RequestTransact request)
        {
            return transactCORE.PerfilTramiteOpe(request);
        }

        /// <summary>
        /// Obtiene la información técnica o restricciones de perfil aplicables para canales de comercialización exclusivos asociados a un trámite.
        /// </summary>
        /// <param name="request">Objeto que especifica el trámite y el usuario comercial.</param>
        /// <returns>Retorna la configuración y validaciones del perfil comercial exclusivo.</returns>
        [Route("PerfilComercialEx")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse PerfilComercialEx(RequestTransact request)
        {
            return transactCORE.PerfilComercialEx(request);
        }

        /// <summary>
        /// Actualiza la dirección de correo electrónico asociada al trámite o a sus involucrados (contratantes, brokers, etc.).
        /// </summary>
        /// <param name="request">Objeto con el nuevo valor del correo y el identificador del trámite a actualizar.</param>
        /// <returns>Retorna un objeto indicando si la actualización del correo procedió exitosamente.</returns>
        [Route("UpdateMail")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse UpdateMail(RequestTransact request)
        {
            return transactCORE.UpdateMail(request);
        }

        /// <summary>
        /// Permite el reingreso (reproceso) de un trámite que fue rechazado, observado o anulado previamente, devolviéndolo al flujo operativo.
        /// </summary>
        /// <remarks>
        /// Permite adjuntar nuevos documentos y/o cartas de agenciamiento que puedan subsanar la causa del rechazo anterior.
        /// </remarks>
        /// <returns>Retorna el estado del nuevo reingreso del trámite al flujo.</returns>
        [Route("InsReingresarTransact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public TransactResponse InsReingresarTransact()
        {
            RequestTransact request = new RequestTransact();
            List<IFormFile> files = new List<IFormFile>();
            List<IFormFile> filesCarta = new List<IFormFile>();
            TransactResponse response = new TransactResponse();
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    if (file.Name.IndexOf("carta_agenciamiento_") > -1)
                    {
                        filesCarta.Add(file);
                    }
                    else
                    {
                        files.Add(file);
                    }
                }

                ValFiles.ValidateFileFormatsOrThrow(files);
                ValFiles.ValidateFileFormatsOrThrow(filesCarta);

                var objetoStr = Request.Form["objeto"].ToString();
                LogControl.save("InsReingresarTransact", objetoStr, "2");
                request = JsonHelper.Deserialize<RequestTransact>(objetoStr);

                string folderPath = "";
                string folderPathCarta = "";
                if (files.Count > 0)
                {
                    folderPath = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                if (filesCarta.Count > 0)
                {
                    folderPathCarta = ELog.obtainConfig("pathTramite") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\broker\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    response = sharedMethods.ValidatePath<TransactResponse>(response, folderPath, files);
                    if (response.P_COD_ERR == 1)
                        return response;
                }
                request.P_SRUTA = folderPath;
                request.P_SLETTER_AGENCY = folderPathCarta;

                response = transactCORE.InsReingresarTransact(request);

                if (response.P_COD_ERR == 0)
                {
                    if (files.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in files)
                        {
                            string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath), file.FileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                    if (filesCarta.Count > 0 && response.P_COD_ERR == 0)
                    {

                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPathCarta)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPathCarta));
                        }

                        foreach (var file in filesCarta)
                        {
                            try
                            {
                                string filePath = Path.Combine(String.Format(ELog.obtainConfig("pathPrincipal"), folderPathCarta), file.FileName);
                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                }
                            }
                            catch (Exception)
                            {
                            }

                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("InsReingresarTransact", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                //response.P_MESSAGE = "Error en el servidor. - " + ex.Message;
                response.P_MESSAGE = "Error en el servidor.";
                LogControl.save("InsReingresarTransact", ex.ToString(), "3");
            }
            return response;
        }

        /// <summary>
        /// Obtiene la información estructurada e indicadores de obligatoriedad asociados al corredor (broker) según el ramo seleccionado.
        /// </summary>
        /// <param name="nbranch">Código del ramo comercial a consultar.</param>
        /// <returns>Retorna el listado de reglas y datos requeridos para el broker en ese ramo.</returns>
        [Route("GetBrokerObl")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<BrokerObl> GetBrokerObl([FromQuery] int nbranch)
        {
            return transactCORE.GetBrokerObl(nbranch);
        }

        /// <summary>
        /// Obtiene el catálogo de motivos o tipificaciones de rechazo y observaciones disponibles para los trámites.
        /// </summary>
        /// <returns>Retorna la lista de motivos paramétricos configurados en la BD.</returns>
        [Route("MotivoRechazoTransact")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<MotivoRechazoVM> GetMotivoRechazoTransact()
        {
            return transactCORE.GetMotivoRechazoTransact();
        }

        /// <summary>
        /// Ejecuta reglas de validación específicas para determinar si es posible aplicar un rechazo al trámite desde el rol de Ejecutivo Comercial.
        /// </summary>
        /// <param name="data">Objeto con la data del ejecutivo y del trámite que pretende rechazar.</param>
        /// <returns>Retorna el indicador de aprobación o rechazo sobre dicha acción.</returns>
        [Route("ValidarRechazoEjecutivo")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public TransactResponse ValidarRechazoEjecutivo(ValidateEjecutivoTransac data)
        {
            var response = new TransactResponse();

            try
            {
                response = transactCORE.ValidarRechazoEjecutivo(data);
            }
            catch (Exception ex)
            {
                LogControl.save("ValidarRechazoEjecutivo", ex.ToString(), "3");
            }

            return response;
        }
    }
}