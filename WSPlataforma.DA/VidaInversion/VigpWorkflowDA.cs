using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Flujo de estados de la cotización VIGP: acciones por perfil (máquina de estados), cambios de estado,
    /// tipo de firma y validación "listo para emitir".
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (InsUpdCotiStatesVIGP, InsUpdCotiStatesVIGPDoc,
    /// GetQuotationActionsVigp, ValQuoatationActionVigp, UpdateSignatureType, ValidarListoParaEmitir).
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros (Oracle enlaza por posición: no cambiar el orden), tipos y
    /// manejo de errores. Firmas verificadas contra ALL_ARGUMENTS de INSUDB@VISUALTIME7 (2026-12-01): coinciden.
    /// El borrado del file del cliente firmado que InsUpdCotiStatesVIGP hacía en el DA pasa a VigpWorkflowCORE.
    /// </remarks>
    public class VigpWorkflowDA : VidaInversionDABase
    {
        /// <summary>Cambia el estado de la cotización (solo el SP; la lógica posterior está en VigpWorkflowCORE).</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_COTI_STATE_VIGP.
        /// P_DDERIV_FIRMAS es DATE en la BD; el legado lo manda como texto dd/MM/yyyy (Convert.ToDateTime con es-MX) y
        /// Oracle lo convierte con el formato de la sesión. Se mantiene igual (mismo criterio que UPD_DATE_FUND_QUOTATION
        /// en VigpQuotationDA). Si la fecha no es válida lanza FormatException y se responde P_NCODE 1 (paridad).
        /// </remarks>
        public ResponseVIGPVM InsUpdCotiStatesVIGP(QuotationSaveStateVIGPBM data)
        {
            var response = new ResponseVIGPVM();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_INS_UPD_COTI_STATE_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_SSTATREGT_COT", OracleDbType.Int32, data.P_SSTATREGT_COT, ParameterDirection.Input),
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.P_NUSERCODE, ParameterDirection.Input),
                    new OracleParameter("P_DDERIV_FIRMAS", OracleDbType.NVarchar2,
                        data.P_DDERIV_FIRMAS == null ? null : ParseLegacyDate(data.P_DDERIV_FIRMAS).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                        ParameterDirection.Input),
                    P_NCODE,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                // Paridad: el legado registraba con la etiqueta "InsCotiStatesVIGP".
                LogControl.save("InsCotiStatesVIGP", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_MESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Pasa la cotización a definitiva y genera el file del cliente (P_NCODE 0 = OK).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_COTI_VIGP_DOC. Si falla: P_NCODE 1 con la excepción (paridad).</remarks>
        public ResponseVIGPVM InsUpdCotiStatesVIGPDoc(QuotationSaveStateVIGPDOC data)
        {
            var response = new ResponseVIGPVM();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_INS_UPD_COTI_VIGP_DOC";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    // P_SSTATREGT_COT: comentado en el legado (el SP no lo recibe).
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.P_NUSERCODE, ParameterDirection.Input),
                    P_NCODE,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("InsCotiStatesVIGPDoc", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_MESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Acciones que el perfil puede ejecutar sobre la cotización según su estado actual.</summary>
        /// <remarks>
        /// SP: PKG_PD_FSM_VIGP.SP_PD_GET_ACTIONS_VIGP. P_NCODE nulo = 1 y P_SMESSAGE nulo = "No se encontro informacion"
        /// (paridad). Si falla: P_NCODE 1 con la excepción y C_TABLE con lo leído hasta ese punto.
        /// </remarks>
        public QuotationGetActionsVIGPVM GetQuotationActionsVigp(QuotationGetActionsVIGPBM data)
        {
            var response = new QuotationGetActionsVIGPVM { C_TABLE = new List<QuotationGetActionsVIGPVM.ActionsVIGP>() };
            string storedProcedureName = ProcedureName.pkg_pd_fsm_vigp + ".SP_PD_GET_ACTIONS_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_PROFILE_ID", OracleDbType.Int32, data.P_PROFILE_ID, ParameterDirection.Input),
                    new OracleParameter("P_RESULT", OracleDbType.RefCursor, ParameterDirection.Output),
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                while (odr.Read())
                {
                    response.C_TABLE.Add(new QuotationGetActionsVIGPVM.ActionsVIGP
                    {
                        ACTION_CODE = GetString(odr, "ACTION_CODE"),
                        ACTION_LABEL = GetString(odr, "ACTION_LABEL"),
                        HANDLER_NAME = GetString(odr, "HANDLER_NAME"),
                        TO_NSTATE = GetInt(odr, "TO_NSTATE"),
                        TO_STATE_NAME = GetString(odr, "TO_STATE_NAME"),
                    });
                }

                response.P_NCODE = IsNullOut(P_NCODE.Value) ? 1 : Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = IsNullOut(P_SMESSAGE.Value) ? "No se encontro informacion" : P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("SP_PD_GET_ACTIONS_VIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Valida si el perfil puede ejecutar la acción y devuelve el estado destino (P_TO_NSTATE).</summary>
        /// <remarks>
        /// SP: PKG_PD_FSM_VIGP.SP_PD_VALIDATE_ACTION_VIGP. Salidas nulas: P_NCODE = 1, P_SMESSAGE = "No se encontro
        /// informacion", P_TO_NSTATE = 0 (paridad). Si falla: P_NCODE 1 con la excepción.
        /// </remarks>
        public QuotationValidateActionVIGPVM ValQuoatationActionVigp(QuotationValidateActionVIGPBM data)
        {
            var response = new QuotationValidateActionVIGPVM();
            string storedProcedureName = ProcedureName.pkg_pd_fsm_vigp + ".SP_PD_VALIDATE_ACTION_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_TO_NSTATE = new OracleParameter("P_TO_NSTATE", OracleDbType.Int32, ParameterDirection.Output);
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_PROFILE_ID", OracleDbType.Int32, data.P_PROFILE_ID, ParameterDirection.Input),
                    new OracleParameter("P_ACTION_CODE", OracleDbType.Varchar2, data.P_ACTION_CODE, ParameterDirection.Input),
                    P_TO_NSTATE,
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                response.P_NCODE = IsNullOut(P_NCODE.Value) ? 1 : Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = IsNullOut(P_SMESSAGE.Value) ? "No se encontro informacion" : P_SMESSAGE.Value.ToString();
                response.P_TO_NSTATE = IsNullOut(P_TO_NSTATE.Value) ? 0 : Convert.ToInt32(P_TO_NSTATE.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("SP_PD_VALIDATE_ACTION_VIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Graba el tipo de firma de la cotización (1 = manuscrita, 2 = electrónica).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.UPDATE_SIGNATURE_TYPE. Si falla: P_NCODE 1 con la excepción (paridad).</remarks>
        public UpdateSignatureTypeVM UpdateSignatureType(UpdateSignatureTypeBM data)
        {
            var response = new UpdateSignatureTypeVM();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".UPDATE_SIGNATURE_TYPE";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    // Ojo: el SP recibe primero el tipo de firma y luego la cotización.
                    new OracleParameter("P_NSIGNATURE_TYPE", OracleDbType.Int32, data.P_NSIGNATURE_TYPE, ParameterDirection.Input),
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    P_NCODE,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("UpdateSignatureType", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_MESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Valida si la cotización cumple los requisitos para emitir; si los cumple el SP la marca como lista (estado 34).
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDAR_LISTO_PARA_EMITIR (p_nusercode tiene DEFAULT en la BD).
        /// Paridad: p_nusercode se manda siempre NULL aunque el request traiga P_NUSERCODE (el legado lo ignoraba).
        /// Si falla: P_NCODE 1, RESULTADO false y la excepción en P_SMESSAGE.
        /// VigpCommentDA tiene su propia versión privada (solo devuelve RESULTADO) con el mismo SP y parámetros.
        /// InsFirmaElectronicaVIGP del legado también llama a este método.
        /// </remarks>
        public ListoParaEmitirVM ValidarListoParaEmitir(ListoParaEmitirBM request)
        {
            var result = new ListoParaEmitirVM();
            string storedProcedure = ProcedureName.pkg_quotation_process_vigp + ".SP_VALIDAR_LISTO_PARA_EMITIR";
            OracleDataReader odr = null;

            try
            {
                var p_result = new OracleParameter("p_result", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("p_nid_cotizacion", OracleDbType.Int32, request.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("p_nusercode", OracleDbType.Int32, DBNull.Value, ParameterDirection.Input),
                    p_result
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedure, parameters);

                result.P_NCODE = 0;
                result.RESULTADO = Convert.ToInt32(p_result.Value.ToString()) == 1;
                result.P_SMESSAGE = result.RESULTADO ? "Cotización validada exitosamente" : "La cotización no cumple con los requisitos para emitir";
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.RESULTADO = false;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("ValidarListoParaEmitir", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>
        /// Salida nula de Oracle. El legado comparaba con DBNull.Value, pero ODP.NET devuelve OracleDecimal/OracleString
        /// con IsNull = true (nunca DBNull) en los OUT numéricos y de texto, así que esa rama no se cumplía y
        /// Convert.ToInt32("null") lanzaba (P_NCODE 1 con la excepción). Aquí se detecta el nulo de verdad: con salida
        /// nula se responde lo que el legado pretendía (1 / "No se encontro informacion" / 0) en vez de la excepción.
        /// </summary>
        private static bool IsNullOut(object value) =>
            value == null || value == DBNull.Value || (value is Oracle.ManagedDataAccess.Types.INullable n && n.IsNull);
    }
}
