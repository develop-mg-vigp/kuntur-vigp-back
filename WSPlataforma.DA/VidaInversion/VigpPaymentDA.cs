using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Pago (voucher) de la cotización VIGP: combo de bancos y estado del pago total.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (GetBancosVigp, GetStatusPaymentQuotationVigp,
    /// UpdateStatusTotalPayment).
    /// </summary>
    /// <remarks>
    /// En el legado GetStatusPaymentQuotationVigp y UpdateStatusTotalPayment abrían su propia OracleConnection con
    /// cnxStringOracleTIMEP (= INSUDB@VISUALTIME7 allí); aquí van por <see cref="VidaInversionDABase.ExecuteVigp"/>,
    /// que apunta al mismo esquema. Firmas verificadas contra ALL_ARGUMENTS de VISUALTIME7 (2026-12-01): coinciden.
    /// </remarks>
    public class VigpPaymentDA : VidaInversionDABase
    {
        /// <summary>Bancos para el pago de la cotización.</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_BANCOS_VIGP. Paridad: si falla devuelve lista vacía
        /// (el legado no registraba el error; aquí se agrega el log para poder diagnosticar).
        /// </remarks>
        public List<BancosVigpVM> GetBancosVigp()
        {
            var response = new List<BancosVigpVM>();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_GET_BANCOS_VIGP";
            OracleDataReader odr = null;

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("C_CURSOR", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                while (odr.Read())
                {
                    response.Add(new BancosVigpVM
                    {
                        // Mismo int.Parse del legado: un ID no numérico lanza y se devuelve la lista vacía.
                        Id_entidad = odr["ID_ENTIDAD"] == DBNull.Value ? 0 : int.Parse(odr["ID_ENTIDAD"].ToString()),
                        Entidad_descript = GetString(odr, "VC_NOMBRE_LARGO"),
                    });
                }
            }
            catch (Exception ex)
            {
                response.Clear();
                LogControl.save("GetBancosVigp", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Estado del pago total (1 = pagado) y banco registrados para la cotización.</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_STATUS_PAYMENT_QUOTATION_VIGP.
        /// Paridad: si el SP devuelve P_STATUS_TOTAL_PAYMENT o P_BANK_PAYMENT nulos (cotización sin pago registrado),
        /// Convert.ToInt32("null") lanza y se responde Cod_error 1 con la excepción, Status_total_payment ya
        /// asignado o nulo. El legado tenía comentada la versión que devolvía null en esos casos.
        /// </remarks>
        public StatusPaymentQuotationVigpVM GetStatusPaymentQuotationVigp(StatusPaymentQuotationVigpBM request)
        {
            var response = new StatusPaymentQuotationVigpVM();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_STATUS_PAYMENT_QUOTATION_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_STATUS_TOTAL_PAYMENT = new OracleParameter("P_STATUS_TOTAL_PAYMENT", OracleDbType.Int32, ParameterDirection.Output);
                var P_BANK_PAYMENT = new OracleParameter("P_BANK_PAYMENT", OracleDbType.Int32, ParameterDirection.Output);
                var P_COD_ERROR = new OracleParameter("P_COD_ERROR", OracleDbType.Int32, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NIDPROD", OracleDbType.Varchar2, request.P_NIDPROD, ParameterDirection.Input),
                    P_STATUS_TOTAL_PAYMENT,
                    P_BANK_PAYMENT,
                    P_COD_ERROR,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);

                response.Cod_error = Convert.ToInt32(P_COD_ERROR.Value.ToString());
                response.Message_error = P_MESSAGE.Value.ToString();
                response.Status_total_payment = Convert.ToInt32(P_STATUS_TOTAL_PAYMENT.Value.ToString());
                response.Bank_payment_id = Convert.ToInt32(P_BANK_PAYMENT.Value.ToString());
            }
            catch (Exception ex)
            {
                response.Cod_error = 1;
                response.Message_error = ex.ToString();
                LogControl.save("GetStatusPaymentQuotationVigp", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Registra el estado del pago total y el banco de la cotización (P_COD_ERR 0 = OK).</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPDATE_STATUS_TOTAL_PAYMENT. Los nulos del request se envían como NULL.
        /// Si falla: P_COD_ERR 1 con la excepción (paridad).
        /// </remarks>
        public UpdateStatusTotalPaymentVM UpdateStatusTotalPayment(UpdateStatusTotalPaymentBM request)
        {
            var response = new UpdateStatusTotalPaymentVM();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_UPDATE_STATUS_TOTAL_PAYMENT";
            OracleDataReader odr = null;

            try
            {
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NIDPROD", OracleDbType.Varchar2, request.P_NIDPROD, ParameterDirection.Input),
                    new OracleParameter("P_STATUS_TOTAL_PAYMENT", OracleDbType.Int32, request.P_STATUS_TOTAL_PAYMENT, ParameterDirection.Input),
                    new OracleParameter("P_BANK_PAYMENT", OracleDbType.Int32, request.P_BANK_PAYMENT, ParameterDirection.Input),
                    P_COD_ERR,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("UpdateStatusTotalPayment", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }
    }
}
