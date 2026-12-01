using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Cumplimiento VIGP: resultados de Idecon, Registro Negativo y World Check por cliente, y origen PEP por cotización.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/ProspectDA.cs (paquete PKG_PD_PROSPECTS).
    /// </summary>
    /// <remarks>
    /// Aquí solo se guarda y consulta lo que ya devolvieron los servicios externos (las consultas a Idecon,
    /// World Check y Registro Negativo las hace el front). Paridad con el legado: mismos SPs, parámetros,
    /// tipos y manejo de errores (las consultas se tragan la excepción y devuelven el objeto vacío;
    /// las grabaciones devuelven P_NCODE = 1 con el detalle).
    /// </remarks>
    public class ComplianceDA : VidaInversionDABase
    {
        // =====================================================================
        // Consultas
        // =====================================================================

        /// <summary>Último resultado de Idecon guardado para el cliente. SP PKG_PD_PROSPECTS.SP_VIGP_CONS_IDECON.</summary>
        public ConsultaIdeconVM ConsultaIdecon(ConsultaIdeconBM data)
        {
            var response = new ConsultaIdeconVM();
            ReadByClient("ConsultaIdecon", "SP_VIGP_CONS_IDECON", data.P_SCLIENT, odr =>
            {
                response.P_SCLIENT = GetString(odr, "SCLIENT");
                response.P_NOTHERLIST = GetInt(odr, "NOTHERLIST");
                response.P_NISPEP = GetInt(odr, "NISPEP");
                response.P_NISFAMPEP = GetInt(odr, "NISFAMPEP");
                response.P_NNUMBERFAMPEP = GetInt(odr, "NNUMBERFAMPEP");
                response.P_SUPDCLIENT = GetInt(odr, "SUPDCLIENT");
            }, (code, message) => { response.P_NCODE = code; response.P_SMESSAGE = message; });
            return response;
        }

        /// <summary>Último resultado de Registro Negativo guardado para el cliente. SP PKG_PD_PROSPECTS.SP_VIGP_CONS_RN.</summary>
        public ConsultaRNVM ConsultaRegistroNegativo(ConsultaRegistroNegativoBM data)
        {
            var response = new ConsultaRNVM();
            ReadByClient("ConsultaRegistroNegativo", "SP_VIGP_CONS_RN", data.P_SCLIENT, odr =>
            {
                response.P_SCLIENT = GetString(odr, "SCLIENT");
                response.P_NOTHERLIST = GetInt(odr, "NISRN");
                response.P_SUPDCLIENT = GetInt(odr, "SUPDCLIENT");
            }, (code, message) => { response.P_NCODE = code; response.P_SMESSAGE = message; });
            return response;
        }

        /// <summary>Último resultado de World Check guardado para el cliente. SP PKG_PD_PROSPECTS.SP_VIGP_CONS_WORLDCHECK.</summary>
        public ConsultaWorldCheckVM ConsultaWorldCheck(ConsultaWorldCheckBM data)
        {
            var response = new ConsultaWorldCheckVM();
            ReadByClient("ConsultaWorldCheck", "SP_VIGP_CONS_WORLDCHECK", data.P_SCLIENT, odr =>
            {
                response.P_SCLIENT = GetString(odr, "SCLIENT");
                response.P_NOTHERLIST = GetInt(odr, "NOTHERLIST");
                response.P_NISPEP = GetInt(odr, "NISPEP");
                response.P_SUPDCLIENT = GetInt(odr, "SUPDCLIENT");
            }, (code, message) => { response.P_NCODE = code; response.P_SMESSAGE = message; });
            return response;
        }

        /// <summary>Origen PEP guardado para el cliente en la cotización. SP PKG_PD_PROSPECTS.SP_VIGP_CONS_ORIGIN_PEP.</summary>
        public ConsultaOriginPepVM ConsultaOriginPep(ConsultaOriginPepBM data)
        {
            var response = new ConsultaOriginPepVM();
            var procedure = ProcedureName.pkg_Prospect + ".SP_VIGP_CONS_ORIGIN_PEP";
            OracleDataReader odr = null;

            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                // Paridad: el legado manda el id de cotización como Int32 aunque el BM es long.
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Int32, data.P_NTYPE_CLIENT, ParameterDirection.Input),
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, data.P_SCLIENT, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                P_NCODE, P_SMESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                while (odr.Read())
                {
                    response.P_ID1 = GetInt(odr, "ID_1");
                    response.P_ID2 = GetInt(odr, "ID_2");
                    response.P_ID3 = GetInt(odr, "ID_3");
                    response.P_WC1 = GetInt(odr, "WC_1");
                    response.P_WC2 = GetInt(odr, "WC_2");
                    response.P_EX1 = GetInt(odr, "EX_1");
                    response.P_DC1 = GetInt(odr, "DC_1");
                }

                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("ConsultaOriginPep", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Grabación
        // =====================================================================

        /// <summary>Guarda el resultado de Idecon del cliente. SP PKG_PD_PROSPECTS.SP_VIGP_INSUPD_IDECON.</summary>
        public ResponseVM InsUpdIdecon(InsUpdIdeconBM data)
        {
            return Save("SP_VIGP_INSUPD_IDECON", "P_NCODE", "P_SMESSAGE", new List<OracleParameter>
            {
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, data.P_SCLIENT, ParameterDirection.Input),
                new OracleParameter("P_NOTHERLIST", OracleDbType.Int32, data.P_NOTHERLIST, ParameterDirection.Input),
                new OracleParameter("P_NISPEP", OracleDbType.Int32, data.P_NISPEP, ParameterDirection.Input),
                new OracleParameter("P_NISFAMPEP", OracleDbType.Int32, data.P_NISFAMPEP, ParameterDirection.Input),
                new OracleParameter("P_NNUMBERFAMPEP", OracleDbType.Int32, data.P_NNUMBERFAMPEP, ParameterDirection.Input),
                new OracleParameter("P_SUPDCLIENT", OracleDbType.NVarchar2, data.P_SUPDCLIENT, ParameterDirection.Input),
            });
        }

        /// <summary>Guarda el resultado de Registro Negativo del cliente. SP PKG_PD_PROSPECTS.SP_VIGP_INSUPD_RN.</summary>
        public ResponseVM InsUpdRegistroNegativo(InsUpdRegistroNegativoBM data)
        {
            return Save("SP_VIGP_INSUPD_RN", "P_NCODE", "P_SMESSAGE", new List<OracleParameter>
            {
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, data.P_SCLIENT, ParameterDirection.Input),
                new OracleParameter("P_NOTHERLIST", OracleDbType.Int32, data.P_NOTHERLIST, ParameterDirection.Input),
                new OracleParameter("P_SUPDCLIENT", OracleDbType.NVarchar2, data.P_SUPDCLIENT, ParameterDirection.Input),
            });
        }

        /// <summary>Guarda el resultado de World Check del cliente. SP PKG_PD_PROSPECTS.SP_VIGP_INSUPD_WORLDCHECK.</summary>
        public ResponseVM InsUpdWorldCheck(InsUpdWorldCheckBM data)
        {
            return Save("SP_VIGP_INSUPD_WORLDCHECK", "P_NCODE", "P_SMESSAGE", new List<OracleParameter>
            {
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, data.P_SCLIENT, ParameterDirection.Input),
                new OracleParameter("P_NOTHERLIST", OracleDbType.Int32, data.P_NOTHERLIST, ParameterDirection.Input),
                new OracleParameter("P_NISPEP", OracleDbType.Int32, data.P_NISPEP, ParameterDirection.Input),
                new OracleParameter("P_SUPDCLIENT", OracleDbType.NVarchar2, data.P_SUPDCLIENT, ParameterDirection.Input),
            });
        }

        /// <summary>
        /// Guarda el origen PEP del cliente en la cotización. SP PKG_PD_PROSPECTS.INS_DATA_COTIZACION_ORIGEN_PEP.
        /// En el legado también lo llama GenerateQuotation internamente (fase 3).
        /// </summary>
        public ResponseVM InsUpdQOPep(InsUpdQOPep data)
        {
            // Este SP devuelve NCOD_ERR / P_MESSAGE (no P_NCODE / P_SMESSAGE) y en ese orden.
            return Save("INS_DATA_COTIZACION_ORIGEN_PEP", "NCOD_ERR", "P_MESSAGE", new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Int32, data.P_NTYPE_CLIENT, ParameterDirection.Input),
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, data.P_SCLIENT, ParameterDirection.Input),
                new OracleParameter("P_IOTHERL", OracleDbType.Int32, data.P_IOTHERL, ParameterDirection.Input),
                new OracleParameter("P_IPEP", OracleDbType.Int32, data.P_IPEP, ParameterDirection.Input),
                new OracleParameter("P_IFAMPEP", OracleDbType.Int32, data.P_IFAMPEP, ParameterDirection.Input),
                new OracleParameter("P_WOTHERL", OracleDbType.Int32, data.P_WOTHERL, ParameterDirection.Input),
                new OracleParameter("P_WPEP", OracleDbType.Int32, data.P_WPEP, ParameterDirection.Input),
                new OracleParameter("P_ERISKYC", OracleDbType.Int32, data.P_ERISKYC, ParameterDirection.Input),
                new OracleParameter("P_DCISPEP", OracleDbType.Int32, data.P_DCISPEP, ParameterDirection.Input),
            }, messageFirst: true);
        }

        // =====================================================================
        // Helpers
        // =====================================================================

        /// <summary>
        /// Patrón de las consultas por cliente: entrada P_SCLIENT, salida C_TABLE + P_NCODE + P_SMESSAGE.
        /// Si falla, se registra en el log y el objeto queda vacío (paridad con el legado).
        /// </summary>
        private void ReadByClient(string logName, string spName, string sclient,
            Action<OracleDataReader> readRow, Action<int, string> setResult)
        {
            OracleDataReader odr = null;
            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, sclient, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                P_NCODE, P_SMESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_Prospect + "." + spName, parameters);
                while (odr.Read())
                {
                    readRow(odr);
                }

                setResult(Convert.ToInt32(P_NCODE.Value.ToString()), P_SMESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                LogControl.save(logName, ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }
        }

        /// <summary>
        /// Patrón de las grabaciones: entradas + código y mensaje de salida.
        /// Si falla, devuelve P_NCODE = 1 con la excepción en P_SMESSAGE (paridad con el legado).
        /// </summary>
        private ResponseVM Save(string spName, string codeName, string messageName,
            List<OracleParameter> inputs, bool messageFirst = false)
        {
            var response = new ResponseVM();
            OracleDataReader odr = null;
            var code = new OracleParameter(codeName, OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var message = new OracleParameter(messageName, OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);

            // Oracle enlaza por posición: se respeta el orden de salida de cada SP.
            if (messageFirst) { inputs.Add(message); inputs.Add(code); }
            else { inputs.Add(code); inputs.Add(message); }

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_Prospect + "." + spName, inputs);
                response.P_NCODE = Convert.ToInt32(code.Value.ToString());
                response.P_SMESSAGE = message.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }
    }
}
