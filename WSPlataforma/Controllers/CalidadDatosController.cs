using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SpreadsheetLight;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WSPlataforma.Core;
using WSPlataforma.DA.PrintPolicyPDF;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;
using WSPlataforma.Entities.CalidadDatosModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util;

namespace WSPlataforma.Controllers
{
    /// <summary>
    /// Controlador API para la gestión de calidad de datos:
    /// expone servicios para validar e insertar datos, generar reportes/excel y consultar Reniec.
    /// </summary>
    [ApiController]
    [Route("Api/CalidadDatos")]
    public class CalidadDatosController : ControllerBase
    {
        private static readonly string UserEcommerceConfig = new QuotationCORE().GetParamConfig("USER_ECOM");
        private readonly Dictionary<string, string> _docTypeCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Servicio encargado de traer la información del contratante a nivel de Reniec o BD del servicio de Cliente360.
        /// </summary>
        /// <remarks>
        /// Valida si el ramo y el tipo de documento están autorizados y, de ser así, obtiene el token respectivo para realizar la consulta de gestión de datos. Caso contrario, se apoya en el servicio de Cliente360.
        /// </remarks>
        /// <param name="request">Objeto que contiene los datos de la solicitud (ramo, tipo de operación, documento, etc.) para realizar la consulta.</param>
        /// <returns>Retorna un objeto con la información validada del contratante.</returns>
        [Route("gestionarDatos")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public async Task<CalidadDatosResponseVM> gestionarDatos([FromBody] CalidadDatosRequestBM request)
        {
            var response = new CalidadDatosResponseVM();

            var branchAuthorized = new QuotationCORE().GetParamConfig("CDATOS_RAMOS").Split(';');
            var typeDocumentAuthorized = new QuotationCORE().GetParamConfig("CDATOS_TIPOS_DOCUMENTOS").Split(';');

            if (branchAuthorized.Contains(request.P_NBRANCH))
            {
                if (request.P_TIPOPER == "VAL")
                {
                    if (typeDocumentAuthorized.Contains(request.P_NIDDOC_TYPE))
                    {
                        var dataToken = await getTokenCDatos();
                        response = await processDataManagement(request, dataToken);
                    }
                    else
                    {
                        response.P_NCODE = "0";
                        response.P_SMESSAGE = "Validación correcta";
                    }
                }
                else
                {
                    var dataToken = await getTokenCDatos();
                    response = await processDataManagement(request, dataToken);
                }

            }
            else
            {
                request.P_CODAPLICACION = ELog.obtainConfig("codAppCliente");
                response = await new QuotationCORE().GesCliente360(request, "");
            }

            return response;
        }

        /// <summary>
        /// Servicio encargado de insertar la información del contratante según lo obtenido a nivel de Reniec o si se ha actualizado algún dato adicional para la BD del servicio de Cliente360.
        /// </summary>
        /// <remarks>
        /// Procesa la inserción o actualización de la información del cliente, validando previamente los permisos por ramo y tipo de documento.
        /// </remarks>
        /// <param name="request">Objeto que contiene la estructura con los datos actualizados del cliente a insertar/modificar.</param>
        /// <returns>Retorna un objeto indicando el código de respuesta y el mensaje del proceso de inserción.</returns>
        [Route("gestionarDatosIns")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<CalidadDatosResponseVM> gestionarDatosIns([FromBody] CalidadadDatosInsBM request)
        {
            var response = new CalidadDatosResponseVM();

            var branchAuthorized = new QuotationCORE().GetParamConfig("CDATOS_RAMOS").Split(';');
            var typeDocumentAuthorized = new QuotationCORE().GetParamConfig("CDATOS_TIPOS_DOCUMENTOS").Split(';');

            if (branchAuthorized.Contains(request.P_NBRANCH))
            {
                if (typeDocumentAuthorized.Contains(request.P_NIDDOC_TYPE))
                {
                    var dataToken = await getTokenCDatos();
                    response = await processDataManagement(request, dataToken);
                }
                else
                {
                    request.P_CODAPLICACION = ELog.obtainConfig("codAppCliente");
                    response = await new QuotationCORE().GesCliente360(request);
                }
            }
            else
            {
                request.P_CODAPLICACION = ELog.obtainConfig("codAppCliente");
                response = await new QuotationCORE().GesCliente360(request);
            }

            return response;
        }

        private async Task<CalidadDatosResponseVM> processDataManagement(CalidadDatosRequestBM request, TokenResponseVM dataToken)
        {
            if (dataToken == null)
            {
                return new CalidadDatosResponseVM
                {
                    P_NCODE = "1",
                    P_SMESSAGE = "No se pudo generar el token para la consulta"
                };
            }

            if (string.IsNullOrEmpty(dataToken.Token))
            {
                return new CalidadDatosResponseVM
                {
                    P_NCODE = "1",
                    P_SMESSAGE = dataToken.Message
                };
            }

            string codeApp = getCodeAplication(request.P_NBRANCH, request.P_TIPOPER, request.P_NUSERCODE);
            var quotationCore = new QuotationCORE();

            request.P_CODAPLICACION = quotationCore.GetParamConfig(codeApp);
            request.P_NUSERCODE = quotationCore.GetParamConfig("CDATOS_USERCODE");

            return await new CalidadDatosCORE().postGestionarDatos(request, dataToken.Token).ConfigureAwait(false);
        }

        private async Task<CalidadDatosResponseVM> processDataManagement(CalidadadDatosInsBM request, TokenResponseVM dataToken)
        {
            var response = new CalidadDatosResponseVM();

            if (dataToken != null)
            {
                if (!string.IsNullOrEmpty(dataToken.Token))
                {
                    string codeApp = getCodeAplication(request.P_NBRANCH, request.P_TIPOPER, request.P_NUSERCODE);
                    request.P_CODAPLICACION = new QuotationCORE().GetParamConfig(codeApp);
                    request.P_NUSERCODE = new QuotationCORE().GetParamConfig("CDATOS_USERCODE");
                    response = await new CalidadDatosCORE().postGestionarDatosIns(request, dataToken.Token);
                }
                else
                {
                    response.P_NCODE = "1";
                    response.P_SMESSAGE = dataToken.Message;
                }
            }
            else
            {
                response.P_NCODE = "1";
                response.P_SMESSAGE = "No se pudo generar el token para la consulta";
            }

            return response;
        }

        private string getCodeAplication(string nbranch, string soperacion, string suser)
        {
            if (soperacion != "VAL" && soperacion != "INS")
            {
                return "CDATOS_APLICATION";
            }

            string saplication = (suser == UserEcommerceConfig) ? "ECOMMERCE" : "PD";

            if (!string.IsNullOrEmpty(nbranch))
            {
                return $"CDATOS_APLICATION_{saplication}_{nbranch}";
            }

            return $"CDATOS_APLICATION_{saplication}";
        }

        private async Task<TokenResponseVM> getTokenCDatos()
        {
            try
            {
                var quoteCore = new QuotationCORE();

                var requestToken = new TokenDatosrequestBM
                {
                    username = quoteCore.GetParamConfig("CDATOS_USER"),
                    password = quoteCore.GetParamConfig("CDATOS_PASSWORD"),
                    plataforma = quoteCore.GetParamConfig("CDATOS_PLATAFORM")
                };

                return await new CalidadDatosCORE().getTokenCDatos(requestToken);
            }
            catch (Exception ex)
            {
                return new TokenResponseVM
                {
                    Code = 500,
                    Message = ex.Message,
                    Token = null
                };
            }
        }

        [NonAction]
        public async Task<InsuredDataQuality> validateDataQuality(DataTable dataTable, validaTramaVM objValida)
        {
            var response = new InsuredDataQuality() { P_NCOD_ERROR = 0, P_SMESSAGE = "Validado correctamente" };

            try
            {
                var insuredList = prepareInsuredToValidate(dataTable, objValida);
                var dataToken = await getTokenCDatos();

                foreach (var item in insuredList)
                {
                    var resValidation = await processDataManagement(item, dataToken); // Validacion de datos
                    bool flagError = new string[] { "1", "2", "" }.Contains(item.P_NIDDOC_TYPE) ? true : new string[] { "4" }.Contains(item.P_NIDDOC_TYPE) && resValidation.P_NCODE == "1" ? true : false;

                    if (new string[] { "1", "2", "3" }.Contains(resValidation.P_NCODE) && flagError)
                    {
                        var error = new ErrorDataQuality();
                        error.NID_REG = item.P_NID_REG;
                        error.SERROR_TYPE = getTypeErrorValidate(resValidation);
                        error.SERROR_MESSAGE = getErrorsValidate(resValidation, item);
                        error.SFIRSTNAME_FIX = resValidation.VALIDERROR != null ? resValidation.VALIDERROR.SPRINOM + " " + resValidation.VALIDERROR.SSEGNOM : string.Empty;
                        error.SLASTNAME_FIX = resValidation.VALIDERROR != null ? resValidation.VALIDERROR.SAPEPAT : string.Empty;
                        error.SLASTNAME2_FIX = resValidation.VALIDERROR != null ? resValidation.VALIDERROR.SAPEMAT : string.Empty;
                        error.SSEXCLIEN_FIX = resValidation.VALIDERROR != null ? getSexString(resValidation.VALIDERROR.SGENERO) : string.Empty;
                        error.DBIRTHDAT_FIX = resValidation.VALIDERROR != null ? resValidation.VALIDERROR.SFECHNAC : string.Empty;
                        response.insuredErrorList.Add(error);
                    }

                    //resValidation = resValidation.P_NCODE == "0" ? await updateInsuredDataQuality(item, dataToken, objValida) : resValidation; // Actualizacion de info
                }
            }
            catch (Exception ex)
            {
                response.P_NCOD_ERROR = 1;
                response.P_SMESSAGE = ex.ToString();
            }

            return response;
        }

        private string getTypeErrorValidate(CalidadDatosResponseVM resValidation)
        {
            bool hasValidError = resValidation.VALIDERROR != null;
            bool hasListErrors = resValidation.EListErrores != null && resValidation.EListErrores.Count > 0;

            if (hasValidError && hasListErrors)
            {
                return $"{resValidation.VALIDERROR.SVAL} / ERROR";
            }

            if (hasValidError)
            {
                return resValidation.VALIDERROR.SVAL;
            }

            return "ERROR";
        }

        private string getErrorsValidate(CalidadDatosResponseVM resValidation, CalidadDatosRequestBM item)
        {
            if (resValidation.P_NCODE == "1")
            {
                return generarErrorInfo(resValidation);
            }

            if (item.P_NIDDOC_TYPE == "1" || item.P_NIDDOC_TYPE == "2")
            {
                string fuente = item.P_NIDDOC_TYPE == "1" ? "SUNAT" : "RENIEC";
                return $"El número de documento {item.P_SIDDOC} no se encontró en las fuentes de {fuente}\n{generarErrorInfo(resValidation, "1")}";
            }

            return string.Empty;
        }

        private string generarErrorInfo(CalidadDatosResponseVM resValidation, string externo = "0")
        {
            bool hasListErrors = resValidation.EListErrores != null && resValidation.EListErrores.Count > 0;
            bool hasValidError = resValidation.VALIDERROR != null;

            if (!hasListErrors && !hasValidError)
            {
                return externo == "0" ? $"{resValidation.P_SMESSAGE}\n" : string.Empty;
            }

            var sb = new StringBuilder();

            if (hasListErrors)
            {
                foreach (var eItem in resValidation.EListErrores)
                {
                    sb.Append(eItem.MENSAJE_ERROR).Append('\n');
                }
            }

            if (hasValidError)
            {
                sb.Append(resValidation.VALIDERROR.SERROR.Replace('\r', '\n'));
            }

            return sb.ToString();
        }

        private List<CalidadDatosRequestBM> prepareInsuredToValidate(DataTable dataTable, validaTramaVM objValida)
        {
            bool flagRole = objValida.codRamo == "61" || objValida.codRamo == "72";

            int cFirstName = dataTable.Columns.IndexOf("SFIRSTNAME");
            int cLastName = dataTable.Columns.IndexOf("SLASTNAME");
            int cLastName2 = dataTable.Columns.IndexOf("SLASTNAME2");
            int cDocType = dataTable.Columns.IndexOf("NIDDOC_TYPE");
            int cDocTypeB = dataTable.Columns.IndexOf("NIDDOC_TYPE_BENEFICIARY");
            int cDoc = dataTable.Columns.IndexOf("SIDDOC");
            int cDocB = dataTable.Columns.IndexOf("SIDDOC_BENEFICIARY");
            int cRole = flagRole ? dataTable.Columns.IndexOf("SROLE") : -1;
            int cBirthDate = dataTable.Columns.IndexOf("DBIRTHDAT");
            int cSex = dataTable.Columns.IndexOf("SSEXCLIEN");
            int cIdProc = dataTable.Columns.IndexOf("NID_PROC");
            int cIdReg = dataTable.Columns.IndexOf("NID_REG");

            int rowCount = dataTable.Rows.Count;
            var insuredList = new List<CalidadDatosRequestBM>(rowCount);

            string ramo = objValida.codRamo;
            string user = objValida.codUsuario;

            for (int i = 0; i < rowCount; i++)
            {
                DataRow dr = dataTable.Rows[i];

                string firstName = dr[cFirstName]?.ToString()?.Trim()?.ToUpper(CultureInfo.InvariantCulture) ?? string.Empty;
                string lastName = dr[cLastName]?.ToString()?.Trim()?.ToUpper(CultureInfo.InvariantCulture) ?? string.Empty;
                string lastName2 = dr[cLastName2]?.ToString()?.Trim()?.ToUpper(CultureInfo.InvariantCulture) ?? string.Empty;

                string docType = dr[cDocType]?.ToString() ?? string.Empty;
                string docTypeB = dr[cDocTypeB]?.ToString() ?? string.Empty;
                string doc = dr[cDoc]?.ToString() ?? string.Empty;
                string docB = dr[cDocB]?.ToString() ?? string.Empty;

                string currentRole = (flagRole && cRole >= 0) ? (dr[cRole]?.ToString() ?? string.Empty) : "ASEGURADO";
                string idReg = dr[cIdReg]?.ToString() ?? string.Empty;

                insuredList.Add(new CalidadDatosRequestBM
                {
                    P_TIPOPER = "VAL",
                    P_NBRANCH = ramo,
                    P_NPRODUCT = null,
                    P_SFIRSTNAME = firstName,
                    P_SLASTNAME = lastName,
                    P_SLASTNAME2 = lastName2,
                    P_NIDDOC_TYPE = getDocumentTypeCode(docType, docTypeB, currentRole),
                    P_SIDDOC = getDocument(doc, docB, currentRole),
                    P_DBIRTHDAT = dr[cBirthDate]?.ToString() ?? string.Empty,
                    P_SSEXCLIEN = getSexType(dr[cSex]?.ToString() ?? string.Empty),
                    P_SLEGALNAME = getLegalName(firstName, lastName, lastName2),
                    P_NID_PROC = dr[cIdProc]?.ToString() ?? string.Empty,
                    P_NIDDOC_STYPE = getDocumentType(docType, docTypeB, currentRole),
                    P_NID_REG = idReg,
                    P_NORDER = idReg.PadLeft(2, '0'),
                    P_NUSERCODE = user
                });
            }

            insuredList.Sort((a, b) => string.CompareOrdinal(a.P_NORDER, b.P_NORDER));

            return insuredList;
        }

        [NonAction]
        public List<ErrorDataQuality> prepareErrorInsured(DataTable dataTable, validaTramaVM objValida = null)
        {
            if (dataTable == null || dataTable.Rows.Count == 0)
            {
                return new List<ErrorDataQuality>();
            }

            string GetColValue(DataRow row, string columnName, string defaultValue = "")
            {
                if (dataTable.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                {
                    return row[columnName].ToString() ?? defaultValue;
                }
                return defaultValue;
            }

            var insuredList = (from DataRow dr in dataTable.Rows
                               select new ErrorDataQuality()
                               {
                                   NID_REG = GetColValue(dr, "NID_REG"),
                                   NORDER = GetColValue(dr, "NID_REG").PadLeft(2, '0'),
                                   NIDDOC_TYPE = getDocumentType(
                                       GetColValue(dr, "NIDDOC_TYPE"),
                                       GetColValue(dr, "NIDDOC_TYPE_BENEFICIARY"),
                                       "ASEGURADO"),
                                   SIDDOC = getDocument(
                                       GetColValue(dr, "SIDDOC"),
                                       GetColValue(dr, "SIDDOC_BENEFICIARY"),
                                       "ASEGURADO"),
                                   SLASTNAME = GetColValue(dr, "SLASTNAME").Trim().ToUpper(CultureInfo.InvariantCulture),
                                   SLASTNAME2 = GetColValue(dr, "SLASTNAME2").Trim().ToUpper(CultureInfo.InvariantCulture),
                                   SFIRSTNAME = GetColValue(dr, "SFIRSTNAME").Trim().ToUpper(CultureInfo.InvariantCulture),
                                   SSEXCLIEN = GetColValue(dr, "SSEXCLIEN"),
                                   DBIRTHDAT = GetColValue(dr, "DBIRTHDAT"),
                                   NMODULEC = GetColValue(dr, "NMODULEC") == "NULL" ? "" : GetColValue(dr, "NMODULEC"),
                                   NREMUNERACION = GetColValue(dr, "NREMUNERACION"),
                                   SE_MAIL = GetColValue(dr, "SE_MAIL"),
                                   SPHONE = GetColValue(dr, "SPHONE"),
                                   NIDCLIENTLOCATION = GetColValue(dr, "NIDCLIENTLOCATION"),
                                   NCOD_NETEO = GetColValue(dr, "NCOD_NETEO"),
                                   NNATIONALITY = GetColValue(dr, "NNATIONALITY").Trim()
                               }).OrderBy(item => item.NORDER).ToList();

            return insuredList;
        }

        private string getDocument(string sdocumentAseg, string sdocumentBen, string srole)
        {
            return srole.ToUpper() == "ASEGURADO" ? !String.IsNullOrEmpty(sdocumentAseg) ? sdocumentAseg.Trim() : null : !String.IsNullOrEmpty(sdocumentBen) ? sdocumentBen.Trim() : null;
        }

        private string getLegalName(string sname, string slastName, string slastName2)
        {
            string snameClean = !string.IsNullOrEmpty(sname) ? sname.Trim().ToUpper(CultureInfo.InvariantCulture) : "";
            string slastNameClean = !string.IsNullOrEmpty(slastName) ? slastName.Trim().ToUpper(CultureInfo.InvariantCulture) + " " : "";
            string slastName2Clean = !string.IsNullOrEmpty(slastName2) ? slastName2.Trim().ToUpper(CultureInfo.InvariantCulture) + " " : "";

            return slastNameClean + slastName2Clean + snameClean;
        }

        private string getSexString(string ssexclien)
        {
            if (string.IsNullOrEmpty(ssexclien))
            {
                return null;
            }

            switch (ssexclien)
            {
                case "1": return "F";
                case "2": return "M";
                case "3": return "NO DEFINIDO";
                default: return ssexclien;
            }
        }

        private string getSexType(string ssexclien)
        {
            string sexType = string.Empty;
            int result;

            if (!string.IsNullOrEmpty(ssexclien.Trim()))
            {
                if (int.TryParse(ssexclien, out result))
                {
                    sexType = "ERROR";
                }
                else
                {
                    sexType = ssexclien.Trim().ToUpper(CultureInfo.InvariantCulture) == "F" ? "1" : ssexclien.Trim().ToUpper(CultureInfo.InvariantCulture) == "M" ? "2" : ssexclien.Trim().ToUpper(CultureInfo.InvariantCulture);
                }
            }

            return sexType;
        }

        private string getDocumentTypeCode(string sdocumentTypeAseg, string sdocumentTypeBen, string srole)
        {
            var sdocumentType = getDocumentType(sdocumentTypeAseg, sdocumentTypeBen, srole);
            if (string.IsNullOrEmpty(sdocumentType)) return "";

            if (!_docTypeCache.TryGetValue(sdocumentType, out var docTypeCode))
            {
                docTypeCode = new CalidadDatosCORE().GetDocumentType(sdocumentType);
                _docTypeCache[sdocumentType] = docTypeCode;
            }

            return docTypeCode;
        }

        [NonAction]
        public string getDocumentType(string sdocumentTypeAseg, string sdocumentTypeBen, string srole)
        {
            return srole.ToUpper(CultureInfo.InvariantCulture) == "ASEGURADO" ? sdocumentTypeAseg : sdocumentTypeBen;
        }

        [NonAction]
        public void manageErrorDataQualityVL(DataTable dtable, validaTramaVM objValida, InsuredDataQuality errorList, ref SalidaTramaBaseVM response)
        {
            response.insuredError = new InsuredDataQuality();

            try
            {
                var insuredList = prepareErrorInsured(dtable, objValida);

                foreach (var error in errorList.insuredErrorList)
                {
                    var insuredError = insuredList.FirstOrDefault(x => x.NID_REG == error.NID_REG);

                    if (error != null && insuredError != null)
                    {
                        error.NIDDOC_TYPE = insuredError.NIDDOC_TYPE;
                        error.SIDDOC = insuredError.SIDDOC;
                        error.SLASTNAME = insuredError.SLASTNAME;
                        error.SLASTNAME2 = insuredError.SLASTNAME2;
                        error.SFIRSTNAME = insuredError.SFIRSTNAME;
                        error.SSEXCLIEN = insuredError.SSEXCLIEN;
                        error.DBIRTHDAT = insuredError.DBIRTHDAT;
                        error.NMODULEC = insuredError.NMODULEC;
                        error.NREMUNERACION = insuredError.NREMUNERACION;
                        error.SE_MAIL = insuredError.SE_MAIL;
                        error.SPHONE = insuredError.SPHONE;
                        error.NIDCLIENTLOCATION = insuredError.NIDCLIENTLOCATION;
                        error.NCOD_NETEO = insuredError.NCOD_NETEO;
                        error.NNATIONALITY = insuredError.NNATIONALITY;
                        error.NORDER = insuredError.NORDER;
                        response.insuredError.insuredErrorList.Add(error);
                    }
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.Message;
            }

        }

        [NonAction]
        public void manageErrorDataQualityEcommerce(DataTable dtable, validaTramaVM objValida, InsuredDataQuality errorList, ref detTrama response)
        {
            response.insuredError = new InsuredDataQuality();

            try
            {
                var insuredList = prepareErrorInsured(dtable, objValida);

                var errorFilterList = errorList.insuredErrorList.Where(x => x.NERROR == 1).ToList();

                foreach (var error in errorFilterList)
                {
                    var insuredError = insuredList.FirstOrDefault(x => x.NID_REG == error.NID_REG);

                    if (insuredError != null)
                    {
                        error.NIDDOC_TYPE = insuredError.NIDDOC_TYPE;
                        error.SIDDOC = insuredError.SIDDOC;
                        error.SLASTNAME = insuredError.SLASTNAME;
                        error.SLASTNAME2 = insuredError.SLASTNAME2;
                        error.SFIRSTNAME = insuredError.SFIRSTNAME;
                        error.SSEXCLIEN = insuredError.SSEXCLIEN;
                        error.DBIRTHDAT = insuredError.DBIRTHDAT;
                        error.NMODULEC = insuredError.NMODULEC;
                        error.NREMUNERACION = insuredError.NREMUNERACION;
                        error.SE_MAIL = insuredError.SE_MAIL;
                        error.SPHONE = insuredError.SPHONE;
                        error.NIDCLIENTLOCATION = insuredError.NIDCLIENTLOCATION;
                        error.NCOD_NETEO = insuredError.NCOD_NETEO;
                        error.NNATIONALITY = insuredError.NNATIONALITY;
                        error.NERROR = insuredError.NERROR;
                        response.insuredError.insuredErrorList.Add(error);
                    }
                    else
                    {
                        response.insuredError.insuredErrorList.Add(error);
                    }
                }
            }
            catch (Exception ex)
            {
                response.cod_error = 1;
                response.mensaje = ex.Message;
            }

        }

        [NonAction]
        public void manageErrorDataQualityEcommerce(DataTable dtable, validaTramaVM objValida, InsuredDataQuality errorList, ref SalidaTramaEcommerce response)
        {
            response.insuredError = new InsuredDataQuality();

            try
            {
                var insuredList = prepareErrorInsured(dtable, objValida);

                var errorFilterList = errorList.insuredErrorList.Where(x => x.NERROR == 0).ToList();

                foreach (var error in errorFilterList)
                {
                    var insuredError = insuredList.FirstOrDefault(x => x.NID_REG == error.NID_REG);

                    if (insuredError != null)
                    {
                        error.NIDDOC_TYPE = insuredError.NIDDOC_TYPE;
                        error.SIDDOC = insuredError.SIDDOC;
                        error.SLASTNAME = insuredError.SLASTNAME;
                        error.SLASTNAME2 = insuredError.SLASTNAME2;
                        error.SFIRSTNAME = insuredError.SFIRSTNAME;
                        error.SSEXCLIEN = insuredError.SSEXCLIEN;
                        error.DBIRTHDAT = insuredError.DBIRTHDAT;
                        error.NMODULEC = insuredError.NMODULEC;
                        error.NREMUNERACION = insuredError.NREMUNERACION;
                        error.SE_MAIL = insuredError.SE_MAIL;
                        error.SPHONE = insuredError.SPHONE;
                        error.NIDCLIENTLOCATION = insuredError.NIDCLIENTLOCATION;
                        error.NCOD_NETEO = insuredError.NCOD_NETEO;
                        error.NNATIONALITY = insuredError.NNATIONALITY;
                        error.NERROR = insuredError.NERROR;
                        response.insuredError.insuredErrorList.Add(error);
                    }
                    else
                    {
                        response.insuredError.insuredErrorList.Add(error);
                    }
                }
            }
            catch (Exception ex)
            {
                response.cod_error = 1;
                response.mensaje = ex.Message;
            }

        }

        [NonAction]
        public void generateExcelDataQuality(validaTramaVM objValida, ref SalidaTramaBaseVM response)
        {
            try
            {
                var fileTemplate = getFileTemplate(objValida);

                if (!string.IsNullOrEmpty(fileTemplate))
                {
                    response.insuredError.P_SFILE = generateErrorExcel(objValida, response.insuredError.insuredErrorList, fileTemplate);

                    if (string.IsNullOrEmpty(response.insuredError.P_SFILE))
                    {
                        response.P_COD_ERR = "1";
                        response.P_MESSAGE = "No se generó el archivo de errores";
                    }
                }
                else
                {
                    response.P_COD_ERR = "1";
                    response.P_MESSAGE = "No se encontro información en el path";

                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.Message;
                LogControl.save("generateExcelDataQuality", ex.ToString(), "3");
            }

        }

        [NonAction]
        public void generateExcelDataQualityEcommerce(validaTramaVM objValida, ref detTrama response)
        {
            try
            {
                var fileTemplate = getFileTemplate(objValida);

                if (!string.IsNullOrEmpty(fileTemplate))
                {
                    response.insuredError.P_SFILE = generateErrorExcel(objValida, response.insuredError.insuredErrorList, fileTemplate);

                    if (string.IsNullOrEmpty(response.insuredError.P_SFILE))
                    {
                        response.cod_error = 1;
                        response.mensaje = "No se generó el archivo de errores";
                    }
                }
                else
                {
                    response.cod_error = 1;
                    response.mensaje = "No se encontro información en el path";

                }
            }
            catch (Exception ex)
            {
                response.cod_error = 1;
                response.mensaje = ex.Message;
                LogControl.save("generateExcelDataQuality", ex.ToString(), "3");
            }

        }

        [NonAction]
        public void generateExcelDataQualityEcommerce(validaTramaVM objValida, ref SalidaTramaEcommerce response)
        {
            try
            {
                var fileTemplate = getFileTemplate(objValida);

                if (!string.IsNullOrEmpty(fileTemplate))
                {
                    response.insuredError.P_SFILE = generateErrorExcel(objValida, response.insuredError.insuredErrorList, fileTemplate);

                    if (string.IsNullOrEmpty(response.insuredError.P_SFILE))
                    {
                        response.cod_error = 1;
                        response.mensaje = "No se generó el archivo de errores";
                    }
                }
                else
                {
                    response.cod_error = 1;
                    response.mensaje = "No se encontro información en el path";

                }
            }
            catch (Exception ex)
            {
                response.cod_error = 1;
                response.mensaje = ex.Message;
                LogControl.save("generateExcelDataQuality", ex.ToString(), "3");
            }

        }

        [NonAction]
        public string getFileTemplate(validaTramaVM objValida, int flagEndoso = 0)
        {
            string fileTemplate = string.Empty;

            try
            {

                var path = new PrintPolicyDA().GetPathsPrint(28).FirstOrDefault();
                if (path == null) return fileTemplate;

                string paramPrefix = (flagEndoso == 0) ? "CDATOS_TEMPLATE_" : "CDATOS_TEMPLATE_ENDOSO_";
                string configKey = string.Concat(paramPrefix, objValida.codRamo);
                string templateName = new QuotationCORE().GetParamConfig(configKey);

                if (!string.IsNullOrEmpty(templateName))
                {
                    fileTemplate = string.Concat(path.SRUTA_TEMPLATE, templateName);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("getFileTemplate", ex.Message, "3");
                fileTemplate = string.Empty;
            }

            return fileTemplate;
        }

        [NonAction]
        public string generateErrorExcel(validaTramaVM objValida, List<ErrorDataQuality> insuredErrorList, string fileTemplate)
        {
            string fileBase64 = string.Empty;
            try
            {
                if (!System.IO.File.Exists(fileTemplate))
                {
                    return string.Empty;
                }

                using (var workbook = new XLWorkbook(fileTemplate))
                {
                    var worksheet = workbook.Worksheet(1);
                    int indicador = 3;
                    var orderedList = insuredErrorList?.OrderBy(item => item.NORDER).ToList() ?? new List<ErrorDataQuality>();

                    // Ahora acepta 'worksheet' correctamente
                    FillExcelVley(worksheet, orderedList, ref indicador);

                    using (var stre = new MemoryStream())
                    {
                        workbook.SaveAs(stre);
                        stre.Flush();
                        fileBase64 = Convert.ToBase64String(stre.ToArray());
                    }
                }
            }
            catch (Exception)
            {
                fileBase64 = string.Empty;
            }

            return fileBase64;
        }

        private void FillExcelVley(IXLWorksheet worksheet, List<ErrorDataQuality> insuredErrorList, ref int rowIndex)
        {
            if (insuredErrorList == null || !insuredErrorList.Any()) return;

            insuredErrorList = insuredErrorList
                .OrderBy(x => int.TryParse(x.NID_REG, out int n) ? n : int.MaxValue)
                .ToList();

            foreach (var item in insuredErrorList)
            {
                string[] values = {
                    item.NID_REG, item.NIDDOC_TYPE, item.SIDDOC, item.SLASTNAME,
                    item.SLASTNAME2, item.SFIRSTNAME, item.SSEXCLIEN, item.DBIRTHDAT,
                    item.NMODULEC, item.NREMUNERACION, item.SE_MAIL, item.SPHONE,
                    item.NIDCLIENTLOCATION, item.NCOD_NETEO, item.NNATIONALITY,
                    item.SERROR_TYPE, item.SERROR_MESSAGE, item.SLASTNAME_FIX,
                    item.SLASTNAME2_FIX, item.SFIRSTNAME_FIX, item.SSEXCLIEN_FIX,
                    item.DBIRTHDAT_FIX
                };

                // En ClosedXML las columnas van desde 1 (A) hasta 22 (V)
                for (int i = 0; i < values.Length; i++)
                {
                    worksheet.Cell(rowIndex, i + 1).Value = values[i] ?? string.Empty;
                }

                rowIndex++;
            }
        }

        private void FillExcelAPyVG(SLDocument sl, List<ErrorDataQuality> insuredErrorList, ref int rowIndex)
        {
            string[] columns = {
                "A", "B", "C", "D", "E", "F", "G", "H",
                "I", "J", "K", "L", "M", "N", "O", "P",
                "Q", "R", "S", "T", "U", "V", "W", "X"
            };

            insuredErrorList = insuredErrorList
                .OrderBy(x =>
                {
                    int n;
                    return int.TryParse(x.NID_REG, out n) ? n : int.MaxValue;
                })
                .ToList();

            foreach (var item in insuredErrorList)
            {
                string[] values = {
                    item.NID_REG, item.SROLE, item.NIDDOC_TYPE, item.SIDDOC, item.SLASTNAME,
                    item.SLASTNAME2, item.SFIRSTNAME, item.SSEXCLIEN, item.DBIRTHDAT,
                    item.NREMUNERACION, item.SE_MAIL, item.SPHONE, item.NIDDOC_TYPE_ASEG,
                    item.SIDDOC_ASEG, item.NPARTICIPATION, item.SRELATION, item.NNATIONALITY,
                    item.SERROR_TYPE, item.SERROR_MESSAGE, item.SLASTNAME_FIX,
                    item.SLASTNAME2_FIX, item.SFIRSTNAME_FIX, item.SSEXCLIEN_FIX,
                    item.DBIRTHDAT_FIX
                };

                for (int i = 0; i < columns.Length; i++)
                {
                    sl.SetCellValue($"{columns[i]}{rowIndex}", values[i]);
                }

                rowIndex++;
            }
        }

        [NonAction]
        public void manageEndosoDataQuality(validaTramaVM objValida, InsuredDataQuality errorList, ref SalidaTramaBaseVM response)
        {
            response.insuredError = new InsuredDataQuality();

            try
            {

                if (errorList.changeList.Count > 0)
                {
                    response.insuredError.changeList = errorList.changeList;
                    new CalidadDatosController().generateExcelEndosoDataQuality(objValida, ref response);
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.Message;
            }

        }

        [NonAction]
        public void generateExcelEndosoDataQuality(validaTramaVM objValida, ref SalidaTramaBaseVM response)
        {
            try
            {
                var fileTemplate = getFileTemplate(objValida, 1);

                if (!string.IsNullOrEmpty(fileTemplate))
                {
                    response.insuredError.P_SFILE = generateErrorEndosoExcel(objValida, response.insuredError.changeList, fileTemplate);

                    if (string.IsNullOrEmpty(response.insuredError.P_SFILE))
                    {
                        response.P_COD_ERR = "1";
                        response.P_MESSAGE = "No se generó el archivo de errores";
                    }
                }
                else
                {
                    response.P_COD_ERR = "1";
                    response.P_MESSAGE = "No se encontro información en el path";

                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.Message;
                LogControl.save("generateExcelDataQuality", ex.ToString(), "3");
            }

        }

        [NonAction]
        public string generateErrorEndosoExcel(validaTramaVM objValida, List<ChangesVM> changeList, string fileTemplate)
        {
            try
            {
                using var wb = new XLWorkbook(fileTemplate);
                var ws = wb.Worksheet(1);

                int indicador = 3;
                FillExcelEndosoVley(ws, changeList, ref indicador);

                using var msOutput = new MemoryStream();
                wb.SaveAs(msOutput);

                return Convert.ToBase64String(msOutput.ToArray());
            }
            catch (Exception ex)
            {
                LogControl.save("generateErrorEndosoExcel", ex.ToString(), "3");
                return string.Empty;
            }
        }

        private void FillExcelEndosoVley(IXLWorksheet ws, List<ChangesVM> changeList, ref int rowIndex)
        {
            foreach (var item in changeList)
            {
                ws.Cell(rowIndex, 1).Value = item.NIDDOC_TYPE;
                ws.Cell(rowIndex, 2).Value = item.SIDDOC;
                ws.Cell(rowIndex, 3).Value = item.SLASTNAME;
                ws.Cell(rowIndex, 4).Value = item.SLASTNAME2;
                ws.Cell(rowIndex, 5).Value = item.SFIRSTNAME;
                ws.Cell(rowIndex, 6).Value = item.SSEXCLIEN;
                ws.Cell(rowIndex, 7).Value = item.DBIRTHDAT;
                ws.Cell(rowIndex, 8).Value = item.NREMUNERACION;
                ws.Cell(rowIndex, 9).Value = item.SE_MAIL;
                ws.Cell(rowIndex, 10).Value = item.SPHONE;

                ws.Cell(rowIndex, 11).Value = item.SLASTNAME_NEW;
                ws.Cell(rowIndex, 12).Value = item.SLASTNAME2_NEW;
                ws.Cell(rowIndex, 13).Value = item.SFIRSTNAME_NEW;
                ws.Cell(rowIndex, 14).Value = item.SSEXCLIEN_NEW;
                ws.Cell(rowIndex, 15).Value = item.SE_MAIL_NEW;
                ws.Cell(rowIndex, 16).Value = item.SPHONE_NEW;
                ws.Cell(rowIndex, 17).Value = item.NREMUNERACION_NEW;
                ws.Cell(rowIndex, 18).Value = item.DBIRTHDAT_NEW;

                rowIndex++;
            }
        }

        /// <summary>
        /// Servicio encargado de devolver la información de Reniec, tanto a nivel externo como a nivel BD de lo que se tiene guardado.
        /// </summary>
        /// <remarks>
        /// Realiza la consulta directa de los datos utilizando un token de autenticación previo para conectarse con las fuentes de Reniec.
        /// </remarks>
        /// <param name="request">Objeto con los parámetros de búsqueda del documento en Reniec.</param>
        /// <param name="dataToken">Objeto que provee el token de autorización necesario para consumir el servicio.</param>
        /// <returns>Retorna la información detallada obtenida desde Reniec o la base de datos local.</returns>
        [Route("GestionarDatosReniec")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<CalidadDatosResponseVM> GestionarDatosReniec([FromBody] DataQualityReniecBM request, [FromQuery] TokenResponseVM dataToken)
        {
            var response = new CalidadDatosResponseVM();

            if (dataToken != null)
            {
                if (!string.IsNullOrEmpty(dataToken.Token))
                {
                    response = await new QuotationCORE().GesCliente360Reniec(request, dataToken.Token);
                }
            }

            return response;
        }
    }
}