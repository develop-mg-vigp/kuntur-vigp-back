using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Autorización de promociones de la cotización VIGP (VIGP-485).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (ObtenerDocumentoDetalleVIGP, GetCurrentPromotionValue).
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros (Oracle enlaza por posición: no cambiar el orden), tipos y
    /// manejo de errores.
    /// </remarks>
    public class VigpPromotionDA : VidaInversionDABase
    {
        /// <summary>
        /// Graba la respuesta de autorización de promociones. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_DOCUMENTO_DET_VIGP.
        /// </summary>
        /// <remarks>
        /// Origen: QuotationDA.ObtenerDocumentoDetalleVIGP (la acción AcceptPromotions del legado llamaba a ese método).
        /// P_DTIMESTAMP va nulo: desde VIGP-485 la fecha y hora la pone la BD. Si falla: P_NCODE = 1 y ex.Message.
        /// </remarks>
        public GenericResponseVIGPVM AcceptPromotions(ObtenerDocumentoDetVIGPBM data)
        {
            var response = new GenericResponseVIGPVM();
            var procedure = ProcedureName.pkg_quotation_process_vigp + ".SP_INS_DOCUMENTO_DET_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.NVarchar2, data.cotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NID_DOCUMENTO", OracleDbType.NVarchar2, data.iddocumento, ParameterDirection.Input),
                    new OracleParameter("P_DTIMESTAMP", OracleDbType.Date, null, ParameterDirection.Input), // VIGP-485: la fecha y hora la controla la BD
                    new OracleParameter("P_SCLIENTE", OracleDbType.NVarchar2, data.cliente, ParameterDirection.Input),
                    new OracleParameter("P_SAUTORIZA", OracleDbType.Clob, data.autoriza, ParameterDirection.Input), // VIGP-485
                    new OracleParameter("P_SORIGEN", OracleDbType.NVarchar2, data.origen, ParameterDirection.Input),
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("ObtenerDocumentoDetalleVIGP", $"Cotizacion {data.cotizacion} " + ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.Message;
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Autorización de promociones vigente de la cotización y si ya tiene póliza.
        /// SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_CURRENT_PROMOTIONS_VALUE.
        /// </summary>
        /// <remarks>
        /// Paridad: SAUTORIZA se toma con OracleString.ToString(), que da el texto "null" si el SP la devuelve nula
        /// (el front compara contra "null" para saber si ya respondió). Si falla, SAUTORIZA = "" e ISPOLICY = false.
        /// </remarks>
        public GetCurrentPromotionValueVM GetCurrentPromotionValue(string nidCotizacion)
        {
            var response = new GetCurrentPromotionValueVM();
            string procedure = ProcedureName.pkg_quotation_process_vigp + ".SP_GET_CURRENT_PROMOTIONS_VALUE";
            OracleDataReader odr = null;

            try
            {
                var P_SAUTORIZA = new OracleParameter("P_SAUTORIZA", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 6000 };
                var P_EXIST_POL = new OracleParameter("P_EXIST_POL", OracleDbType.Int16, ParameterDirection.Output) { Size = 6000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, nidCotizacion, ParameterDirection.Input),
                    P_SAUTORIZA,
                    P_EXIST_POL
                };

                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);

                response.SAUTORIZA = P_SAUTORIZA.Value.ToString();
                response.ISPOLICY = Convert.ToInt32(P_EXIST_POL.Value.ToString()) > 0;
            }
            catch (Exception ex)
            {
                LogControl.save("GetCurrentPromotionValue", ex.ToString(), "3");
                response.SAUTORIZA = "";
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }
    }
}
