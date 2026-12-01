using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.SharedModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Validaciones compartidas de VIGP (descarga de documentos de la cotización).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/SharedDA.cs.
    /// </summary>
    /// <remarks>
    /// En el legado ValidateUserXProductChannel usa ExecuteByStoredProcedureVT (INSUDB@VISUALTIME7);
    /// aquí <see cref="VidaInversionDABase.ExecuteVigp"/>.
    /// </remarks>
    public class VigpSharedDA : VidaInversionDABase
    {
        /// <summary>Valida que el usuario tenga acceso al canal-producto (P_COD_ERR 0 = permitido).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.VALIDATE_USER_X_PRODUCT_CHANNEL</remarks>
        public ErrorCode ValidateUserXProductChannel(FileDownloadBM data)
        {
            var parameter = new List<OracleParameter>();
            var errorCode = new ErrorCode();
            var sPackageName = ProcedureName.pkg_quotation_process_vigp + ".VALIDATE_USER_X_PRODUCT_CHANNEL";
            OracleDataReader odr = null;

            try
            {
                // INPUT (el legado pasa NidUser como texto en un parámetro Int32; Oracle lo convierte)
                parameter.Add(new OracleParameter("P_NIDUSER", OracleDbType.Int32, data.NidUser, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT_CH", OracleDbType.Varchar2, data.CodProfileCh, ParameterDirection.Input));

                // OUTPUT
                var P_COD_ERR = new OracleParameter("P_NERROR", OracleDbType.Int32, 9000, errorCode.P_COD_ERR, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 900, errorCode.P_MESSAGE, ParameterDirection.Output);

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                odr = (OracleDataReader)ExecuteVigp(sPackageName, parameter);

                errorCode.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                errorCode.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                // Paridad: el legado devuelve el detalle de la excepción como mensaje (y el controlador lo manda en el 400).
                errorCode.P_COD_ERR = 1;
                errorCode.P_MESSAGE = ex.ToString();
                LogControl.save("ValidateUserXProductChannel", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return errorCode;
        }
    }
}
