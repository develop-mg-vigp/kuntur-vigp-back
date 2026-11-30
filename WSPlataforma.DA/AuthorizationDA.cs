using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using WSPlataforma.Entities.AuthorizationModel.BindingModel;
using WSPlataforma.Entities.AuthorizationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class AuthorizationDA
    {
        public PermissionCheckVM CheckUserPermission(PermissionCheckBM data)
        {
            var response = new PermissionCheckVM
            {
                NAUTHORIZED = 0,
                NCODE = 1,
                SMESSAGE = "No autorizado."
            };

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    cmd.Connection = cn;
                    cmd.CommandText = ProcedureName.pkg_Authorization + ".SP_CHECK_ROLE_PERMISSION";
                    cmd.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        cmd.Parameters.Add("P_NUSER_ID", OracleDbType.Int32, data.NUSER_ID, ParameterDirection.Input);
                        cmd.Parameters.Add("P_SPERMISSION_CODE", OracleDbType.Varchar2, data.SPERMISSION_CODE, ParameterDirection.Input);

                        var pAuthorized = new OracleParameter("P_NAUTHORIZED", OracleDbType.Int32, ParameterDirection.Output);
                        var pCode = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                        var pMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 2000 };

                        cmd.Parameters.Add(pAuthorized);
                        cmd.Parameters.Add(pCode);
                        cmd.Parameters.Add(pMessage);

                        cn.Open();
                        cmd.ExecuteNonQuerySafe();

                        response.NAUTHORIZED = Convert.ToInt32(pAuthorized.Value.ToString());
                        response.NCODE = Convert.ToInt32(pCode.Value.ToString());
                        response.SMESSAGE = pMessage.Value == null ? string.Empty : pMessage.Value.ToString();
                    }
                    catch (Exception ex)
                    {
                        response.NAUTHORIZED = 0;
                        response.NCODE = 1;
                        response.SMESSAGE = "Error al validar permisos.";
                        LogControl.save("CheckUserPermission", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open)
                        {
                            cn.Close();
                        }
                    }
                }
            }

            return response;
        }
    }
}
