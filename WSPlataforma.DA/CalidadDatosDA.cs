
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;
using WSPlataforma.Entities.CalidadDatosModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class CalidadDatosDA : ConnectionBase
    {
        public async Task<TokenResponseVM> getTokenCDatos(TokenDatosrequestBM data)
        {
            try
            {
                string urlBase = new QuotationDA().GetParamConfig("CDATOS_SERVICE");

                if (string.IsNullOrEmpty(urlBase))
                {
                    return new TokenResponseVM
                    {
                        Code = 500,
                        Message = "No se encuentra la url configurada en la base de datos",
                        Token = null
                    };
                }

                string urlServicio = urlBase + "Auth/GetToken";
                string jsonPayload = JsonHelper.Serialize(data);
                string json = await new WebServiceUtil().invocarServicioV2(jsonPayload, urlServicio).ConfigureAwait(false);

                if (!string.IsNullOrEmpty(json))
                {
                    return JsonHelper.Deserialize<TokenResponseVM>(json);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("getTokenCDatos", ex.Message, "3");
            }

            return new TokenResponseVM { Code = 500, Message = "Ocurrió un error al intentar obtener el token." };
        }

        public async Task<CalidadDatosResponseVM> postGestionarDatosIns(string data, string token)
        {
            try
            {
                string urlBase = new QuotationDA().GetParamConfig("CDATOS_SERVICE");
                if (string.IsNullOrEmpty(urlBase))
                {
                    return CreateErrorResponse("No se encuentra la url configurada en la base de datos");
                }

                string urlServicio = urlBase + "Cliente/Manage/GestionarCliente";
                LogControl.save("gestionCalidadDatos", data, "2");

                string json = await new WebServiceUtil().invocarServicioV2(data, urlServicio, token).ConfigureAwait(false);
                LogControl.save("gestionCalidadDatos", json, "2");

                if (string.IsNullOrEmpty(json))
                {
                    return CreateErrorResponse("No se encontró información");
                }

                var response = JsonHelper.Deserialize<CalidadDatosResponseVM>(json);

                if (response?.EListClient != null)
                {
                    foreach (var client in response.EListClient)
                    {
                        if (client?.EListEmailClient != null && client.EListEmailClient.Count > 0)
                        {
                            client.EListEmailClient = client.EListEmailClient
                                .Where(x => !string.IsNullOrWhiteSpace(x?.P_SE_MAIL))
                                .GroupBy(x => x.P_SE_MAIL.Trim().ToUpperInvariant())
                                .Select(group =>
                                {

                                    if (group.Count() == 1) return group.First();

                                    return group
                                        .Select(x => new
                                        {
                                            EmailObj = x,
                                            ParsedDate = DateTime.TryParse(x.P_DEFFECDATE, out DateTime d) ? d : DateTime.MinValue
                                        })
                                        .OrderByDescending(x => x.ParsedDate)
                                        .First()
                                        .EmailObj;
                                })
                                .ToList();
                        }
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                LogControl.save("gestionCalidadDatos", ex.ToString(), "3");
                return CreateErrorResponse("Ocurrió un error al consultar el servicio de calidad de datos");
            }
        }


        private CalidadDatosResponseVM CreateErrorResponse(string message)
        {
            return new CalidadDatosResponseVM
            {
                P_NCODE = "1",
                P_NORIGIN = "-1",
                P_SMESSAGE = message
            };
        }


        public async Task<CalidadDatosResponseVM> postGestionarDatos(string data, string token)
        {
            var response = new CalidadDatosResponseVM();

            try
            {
                string urlBase = new QuotationDA().GetParamConfig("CDATOS_SERVICE");

                if (!string.IsNullOrEmpty(urlBase))
                {
                    string urlServicio = urlBase + "Cliente/Manage/GestionarCliente";

                    LogControl.save("gestionCalidadDatos", data, "2");
                    var json = await new WebServiceUtil().invocarServicio(data, urlServicio, token);
                    LogControl.save("gestionCalidadDatos", json, "2");

                    if (!string.IsNullOrEmpty(json))
                    {
                        response = JsonHelper.Deserialize<CalidadDatosResponseVM>(json);
                    }
                    else
                    {
                        response.P_NCODE = "1";
                        response.P_NORIGIN = "-1";
                        response.P_SMESSAGE = "No se encontró información";
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("gestionCalidadDatos", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }

        public string GetDocumentType(string param)
        {
            string result = string.Empty;

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = "SP_REA_NIDDOC_TYPE";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Varchar2, param, ParameterDirection.Input));
                        var P_NTYPE = new OracleParameter("P_NTYPE", OracleDbType.Int32, null, ParameterDirection.Output);
                        P_NTYPE.Size = 100;
                        cmd.Parameters.Add(P_NTYPE);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                        result = P_NTYPE.Value.ToString();
                        dr.Close();
                    }
                    catch (Exception ex)
                    {
                        result = string.Empty;
                        LogControl.save("GetDocumentType", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return result;
        }

    }
}
