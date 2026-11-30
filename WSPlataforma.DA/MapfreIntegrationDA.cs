using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using WSPlataforma.Entities.MapfreIntegrationModel.BindingModel;
using WSPlataforma.Entities.MapfreIntegrationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class MapfreIntegrationDA : ConnectionBase
    {
        private WebServiceUtil WebServiceUtil = new WebServiceUtil();

        public async Task<EquivalenteVM> EquivalenciaMapfre(EquivalenteBM data)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            var response = new EquivalenteVM();
            var storeName = ProcedureName.pkg_IntegraSCTR + "." + ELog.obtainConfig(data.keyStore);

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("p_snomtbl", OracleDbType.Varchar2, ELog.obtainConfig(data.keyTable), ParameterDirection.Input));
                parameter.Add(new OracleParameter("p_scodprt", OracleDbType.Varchar2, data.codProtecta, ParameterDirection.Input));

                //OUTPUT
                OracleParameter p_result = new OracleParameter("p_result", OracleDbType.Varchar2, response.codMapfre, ParameterDirection.Output);
                OracleParameter p_mensaje = new OracleParameter("p_mensaje", OracleDbType.Varchar2, response.mensaje, ParameterDirection.Output);

                p_result.Size = 4000;
                p_mensaje.Size = 4000;
                parameter.Add(p_result);
                parameter.Add(p_mensaje);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeName, parameter);
                ELog.CloseConnection(odr);

                response.codMapfre = p_result.Value.ToString();
                response.codError = response.codMapfre == ELog.obtainConfig("codigo_NO_EPS") ? ELog.obtainConfig("codigo_NO") : ELog.obtainConfig("codigo_OK");
                response.mensaje = p_mensaje.Value == DBNull.Value ? string.Empty : p_mensaje.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("EquivalenciaMapfre", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }

    }
}
