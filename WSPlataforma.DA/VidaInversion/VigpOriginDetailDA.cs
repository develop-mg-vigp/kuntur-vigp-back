using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.OriginDetailModel;
using WSPlataforma.Entities.ProviderModel.BindingModel;
using WSPlataforma.Entities.ProviderModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Detalle de origen de fondos de la cotización VIGP: cabecera (sistema privado de pensiones y cuentas de ahorro),
    /// detalle (% por origen) y lista de instituciones financieras.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (paquete PKG_PD_PROCCES_QUOTATION_VIGP).
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros (Oracle enlaza por posición: no cambiar el orden), tipos y manejo
    /// de errores. Las consultas devuelven la lista vacía si fallan (el legado ni siquiera registraba el error; aquí se
    /// agrega el log sin cambiar la respuesta). Las grabaciones devuelven ErrorCode = 1 con la excepción en MessageError.
    /// </remarks>
    public class VigpOriginDetailDA : VidaInversionDABase
    {
        // =====================================================================
        // Cabecera
        // =====================================================================

        /// <summary>Graba la cabecera del origen de fondos. SP PKG_PD_PROCCES_QUOTATION_VIGP.INS_TBL_PD_ORIGIN_DETAIL_CAB.</summary>
        public GenericResponseVM InsUpdOriginDetailCab(OriginDetailBM data)
        {
            return Save("InsUpdOriginDetailCab", "INS_TBL_PD_ORIGIN_DETAIL_CAB", new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("P_NPRIVATE_PENSION_SYSTEM", OracleDbType.Int32, data.P_NPRIVATE_PENSION_SYSTEM, ParameterDirection.Input),
                // P_NCUSPP: comentado en el legado (no se manda).
                new OracleParameter("P_NSAVING_FINANCIAL_INSTITUTION1", OracleDbType.NVarchar2, data.P_NSAVING_FINANCIAL_INSTITUTION1, ParameterDirection.Input),
                new OracleParameter("P_SACCOUNT_NUMBER1", OracleDbType.NVarchar2, data.P_SACCOUNT_NUMBER1, ParameterDirection.Input),
                new OracleParameter("P_NSAVING_FINANCIAL_INSTITUTION2", OracleDbType.NVarchar2, data.P_NSAVING_FINANCIAL_INSTITUTION2, ParameterDirection.Input),
                new OracleParameter("P_SACCOUNT_NUMBER2", OracleDbType.NVarchar2, data.P_SACCOUNT_NUMBER2, ParameterDirection.Input),
                new OracleParameter("P_NSAVING_FINANCIAL_INSTITUTION3", OracleDbType.NVarchar2, data.P_NSAVING_FINANCIAL_INSTITUTION3, ParameterDirection.Input),
                new OracleParameter("P_SACCOUNT_NUMBER3", OracleDbType.NVarchar2, data.P_SACCOUNT_NUMBER3, ParameterDirection.Input),
                new OracleParameter("P_NSAVING_FINANCIAL_INSTITUTION4", OracleDbType.NVarchar2, data.P_NSAVING_FINANCIAL_INSTITUTION4, ParameterDirection.Input),
                new OracleParameter("P_SACCOUNT_NUMBER4", OracleDbType.NVarchar2, data.P_SACCOUNT_NUMBER4, ParameterDirection.Input),
                new OracleParameter("P_SCOMMENT", OracleDbType.NVarchar2, data.P_SCOMMENT, ParameterDirection.Input),
            });
        }

        /// <summary>Cabecera del origen de fondos de la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.GET_TBL_PD_ORIGIN_DETAIL_CAB.</summary>
        /// <remarks>Solo se llenan los campos de cabecera; los de detalle quedan nulos (y no se serializan).</remarks>
        public List<OriginDetailBM> GetOriginDetailCab(OriginDetailBM data)
        {
            return ReadByQuotation("GetOriginDetailCab", "GET_TBL_PD_ORIGIN_DETAIL_CAB", data.P_NID_COTIZACION, odr => new OriginDetailBM
            {
                P_NID_COTIZACION = GetInt(odr, "NID_COTIZACION"),
                P_NPRIVATE_PENSION_SYSTEM = GetInt(odr, "NPRIVATE_PENSION_SYSTEM"),
                P_NSAVING_FINANCIAL_INSTITUTION1 = GetString(odr, "NSAVING_FINANCIAL_INSTITUTION1"),
                P_SACCOUNT_NUMBER1 = GetString(odr, "SACCOUNT_NUMBER1"),
                P_NSAVING_FINANCIAL_INSTITUTION2 = GetString(odr, "NSAVING_FINANCIAL_INSTITUTION2"),
                P_SACCOUNT_NUMBER2 = GetString(odr, "SACCOUNT_NUMBER2"),
                P_NSAVING_FINANCIAL_INSTITUTION3 = GetString(odr, "NSAVING_FINANCIAL_INSTITUTION3"),
                P_SACCOUNT_NUMBER3 = GetString(odr, "SACCOUNT_NUMBER3"),
                P_NSAVING_FINANCIAL_INSTITUTION4 = GetString(odr, "NSAVING_FINANCIAL_INSTITUTION4"),
                P_SACCOUNT_NUMBER4 = GetString(odr, "SACCOUNT_NUMBER4"),
                P_SCOMMENT = GetString(odr, "SCOMMENT"),
            });
        }

        // =====================================================================
        // Detalle
        // =====================================================================

        /// <summary>Graba el detalle (% por origen de fondos). SP PKG_PD_PROCCES_QUOTATION_VIGP.INS_TBL_PD_ORIGIN_DETAIL_DET.</summary>
        public GenericResponseVM InsUpdOriginDetailDet(OriginDetailBM data)
        {
            return Save("InsUpdOriginDetailDet", "INS_TBL_PD_ORIGIN_DETAIL_DET", new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("P_NBUSINESS_INCOME", OracleDbType.Double, data.P_NBUSINESS_INCOME, ParameterDirection.Input),
                new OracleParameter("P_NREMUNERATIONS", OracleDbType.Double, data.P_NREMUNERATIONS, ParameterDirection.Input),
                new OracleParameter("P_NGRATIFICATIONS", OracleDbType.Double, data.P_NGRATIFICATIONS, ParameterDirection.Input),
                new OracleParameter("P_NBUSINESS_DIVIDENS", OracleDbType.Double, data.P_NBUSINESS_DIVIDENS, ParameterDirection.Input),
                new OracleParameter("P_NSALE_SECURITIES", OracleDbType.Double, data.P_NSALE_SECURITIES, ParameterDirection.Input),
                new OracleParameter("P_NCANCELED_BANK_CERTIFICATES", OracleDbType.Double, data.P_NCANCELED_BANK_CERTIFICATES, ParameterDirection.Input),
                new OracleParameter("P_NLOAN", OracleDbType.Double, data.P_NLOAN, ParameterDirection.Input),
                new OracleParameter("P_NINCOME_PERSONAL_FEES", OracleDbType.Double, data.P_NINCOME_PERSONAL_FEES, ParameterDirection.Input),
                new OracleParameter("P_NCOMPENSATION_SERVICE_TIME", OracleDbType.Double, data.P_NCOMPENSATION_SERVICE_TIME, ParameterDirection.Input),
                new OracleParameter("P_NLABOR_PROFITS", OracleDbType.Double, data.P_NLABOR_PROFITS, ParameterDirection.Input),
                new OracleParameter("P_NSALES_ESTATES", OracleDbType.Double, data.P_NSALES_ESTATES, ParameterDirection.Input),
                new OracleParameter("P_NINHERITANCE", OracleDbType.Double, data.P_NINHERITANCE, ParameterDirection.Input),
                new OracleParameter("P_NCANCELLATION_TERM_DEPOSITS", OracleDbType.Double, data.P_NCANCELLATION_TERM_DEPOSITS, ParameterDirection.Input),
                new OracleParameter("P_NOTHERS", OracleDbType.Double, data.P_NOTHERS, ParameterDirection.Input),
            });
        }

        /// <summary>Detalle (% por origen de fondos) de la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.GET_TBL_PD_ORIGIN_DETAIL_DET.</summary>
        /// <remarks>
        /// Solo se llenan los campos de detalle; los de cabecera quedan nulos (y no se serializan). El legado convertía
        /// con decimal.Parse(valor.ToString()) (depende de la cultura); aquí se convierte sin pasar por texto (mismo valor).
        /// </remarks>
        public List<OriginDetailBM> GetOriginDetailDet(OriginDetailBM data)
        {
            return ReadByQuotation("GetOriginDetailDet", "GET_TBL_PD_ORIGIN_DETAIL_DET", data.P_NID_COTIZACION, odr => new OriginDetailBM
            {
                P_NID_COTIZACION = GetInt(odr, "NID_COTIZACION"),
                P_NBUSINESS_INCOME = odr["NBUSINESS_INCOME"] == DBNull.Value ? 0.0 : Convert.ToDouble(odr["NBUSINESS_INCOME"]),
                P_NREMUNERATIONS = GetDecimal(odr, "NREMUNERATIONS"),
                P_NGRATIFICATIONS = GetDecimal(odr, "NGRATIFICATIONS"),
                P_NBUSINESS_DIVIDENS = GetDecimal(odr, "NBUSINESS_DIVIDENS"),
                P_NSALE_SECURITIES = GetDecimal(odr, "NSALE_SECURITIES"),
                P_NCANCELED_BANK_CERTIFICATES = GetDecimal(odr, "NCANCELED_BANK_CERTIFICATES"),
                P_NLOAN = GetDecimal(odr, "NLOAN"),
                P_NINCOME_PERSONAL_FEES = GetDecimal(odr, "NINCOME_PERSONAL_FEES"),
                P_NCOMPENSATION_SERVICE_TIME = GetDecimal(odr, "NCOMPENSATION_SERVICE_TIME"),
                P_NLABOR_PROFITS = GetDecimal(odr, "NLABOR_PROFITS"),
                P_NSALES_ESTATES = GetDecimal(odr, "NSALES_ESTATES"),
                P_NINHERITANCE = GetDecimal(odr, "NINHERITANCE"),
                P_NCANCELLATION_TERM_DEPOSITS = GetDecimal(odr, "NCANCELLATION_TERM_DEPOSITS"),
                P_NOTHERS = GetDecimal(odr, "NOTHERS"),
            });
        }

        /// <summary>
        /// Borra el detalle de origen de fondos de la cotización (al reabrir el modal). SP PKG_PD_PROCCES_QUOTATION_VIGP.DELETE_ORIGIN_DETAIL.
        /// </summary>
        /// <remarks>Respuesta en ErrorCode / MessageError (el front valida ErrorCode == 0).</remarks>
        public GenericResponseVM DeleteOriginDetail(OriginDetailBM data)
        {
            return Save("DeleteOriginDetail", "DELETE_ORIGIN_DETAIL", new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
            });
        }

        // =====================================================================
        // Catálogo
        // =====================================================================

        /// <summary>Instituciones financieras (proveedores) del ramo. SP PKG_PD_PROCCES_QUOTATION_VIGP.GET_INSTITUCIONES_FINANCIERAS.</summary>
        /// <remarks>Paridad: si falla devuelve cod_error 0 y la lista vacía (el legado no informaba el error).</remarks>
        public ResponseProvider GetProviderListVIGP(ProviderBM data)
        {
            var response = new ResponseProvider();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.ramo, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_INSTITUCIONES_FINANCIERAS", parameters);
                while (odr.Read())
                {
                    response.providerList.Add(new Provider
                    {
                        tipo_documento = GetInt(odr, "NTYPCLIENTDOC"),
                        documento = GetString(odr, "SCLINUMDOCU"),
                        nombre_legal = GetString(odr, "SLEGALNAME"),
                        cod_proveedor = GetString(odr, "SCLIENT_PROVIDER"),
                        cod_tabla = GetInt(odr, "NID_TABLE"),
                        cod_detalle = GetInt(odr, "NID_DETAIL"),
                        descripcionTp = GetString(odr, "SDESCRIPT_TP"),
                        cod_voucher = GetInt(odr, "SBILLTYPE"),
                        descripcionCp = GetString(odr, "SDESCRIPT_CP"),
                    });
                }
            }
            catch (Exception ex)
            {
                response = new ResponseProvider();
                LogControl.save("GetProviderListVIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Helpers
        // =====================================================================

        private static decimal GetDecimal(OracleDataReader reader, string column)
        {
            var value = reader[column];
            return value == DBNull.Value ? 0 : Convert.ToDecimal(value);
        }

        /// <summary>Patrón de las consultas por cotización: entrada P_NID_COTIZACION, salida C_TABLE. Si falla, lista vacía.</summary>
        private List<OriginDetailBM> ReadByQuotation(string logName, string spName, int idCotizacion,
            Func<OracleDataReader, OriginDetailBM> readRow)
        {
            var response = new List<OriginDetailBM>();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, idCotizacion, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + "." + spName, parameters);
                while (odr.Read())
                {
                    response.Add(readRow(odr));
                }
            }
            catch (Exception ex)
            {
                response = new List<OriginDetailBM>();
                LogControl.save(logName, ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Patrón de las grabaciones: entradas + P_NCODE (Int32) + P_SMESSAGE (Varchar2). El resultado va en
        /// ErrorCode / MessageError del GenericResponseVM (paridad con el legado).
        /// </summary>
        private GenericResponseVM Save(string logName, string spName, List<OracleParameter> inputs)
        {
            var result = new GenericResponseVM();
            OracleDataReader odr = null;
            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
            inputs.Add(P_NCODE);
            inputs.Add(P_SMESSAGE);

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + "." + spName, inputs);
                result.ErrorCode = Convert.ToInt32(P_NCODE.Value.ToString());
                result.MessageError = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.ErrorCode = 1;
                result.MessageError = ex.ToString();
                LogControl.save(logName, ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }
    }
}
