using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Acceso a BD de la firma electrónica VIGP (InsFirmaElectronicaVIGP): firmantes, estado del documento en el proveedor
    /// (TOC) y el log de monitoreo (MONITORPKG).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (GetIntermedsFirmasVIGP, UpdateDocumentoTocStatus)
    /// y WSPlataforma.Util/ELog.cs (LogControl.SaveMonitor / GetApiCode).
    /// </summary>
    /// <remarks>
    /// Todo va por <see cref="VidaInversionDABase.ExecuteVigp"/> (INSUDB@VISUALTIME7), donde el legado ejecutaba estos SPs
    /// (ExecuteByStoredProcedureVT). Firmas verificadas contra ALL_ARGUMENTS el 2026-12-01: coinciden con el legado.
    /// Se reutilizan: el estado de firma (SP_UPD_SIGNATURE_STATUS) de <see cref="VigpDocumentDA.UpdateSignatureStatus"/> y
    /// SP_VALIDAR_LISTO_PARA_EMITIR de <see cref="VigpWorkflowDA.ValidarListoParaEmitir"/>.
    /// </remarks>
    public class VigpSignatureDA : VidaInversionDABase
    {
        /// <summary>Firmantes de la cotización (asesor, supervisor, contratante y, si aplica, asegurado).</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_SEL_INTERMED_VIGP.
        /// Si falla: P_NCODE 1 y P_SMESSAGE = excepción completa (paridad), C_TABLE queda null.
        /// </remarks>
        public DatosFirmanteVIGPVM GetIntermedsFirmasVIGP(string cot, int boss)
        {
            var response = new DatosFirmanteVIGPVM();
            var list = new List<DatosFirmanteVIGPVM.DatosFirmanteVIGP>();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_SEL_INTERMED_VIGP";
            OracleDataReader odr = null;

            try
            {
                // Orden de parámetros = el del legado (Oracle enlaza por posición).
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                // El legado no fijaba Size; se fija 4000 (como el resto del módulo) para que el driver administrado no
                // corte el mensaje de salida.
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COT", OracleDbType.Varchar2, cot, ParameterDirection.Input),
                    new OracleParameter("P_IS_BOSS", OracleDbType.Int16, boss, ParameterDirection.Input),
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                while (odr.Read())
                {
                    list.Add(new DatosFirmanteVIGPVM.DatosFirmanteVIGP
                    {
                        FIRMATIPO = GetString(odr, "FIRMATIPO"),
                        TIPODOCUMENTO = GetString(odr, "TIPODOCUMENTO"),
                        NUMERODOCUMENTO = GetString(odr, "NUMERODOCUMENTO"),
                        NOMBRES = GetString(odr, "NOMBRES"),
                        APELLIDOS = GetString(odr, "APELLIDOS"),
                        CORREO = GetString(odr, "CORREO"),
                        CELULAR = GetString(odr, "CELULAR"),
                        DIRECCION = GetString(odr, "DIRECCION"),
                        SEXO = GetString(odr, "SEXO"),
                        NACIONALIDAD = GetString(odr, "NACIONALIDAD"),
                        DEPARTAMENTO = GetString(odr, "DEPARTAMENTO"),
                        PROVINCIA = GetString(odr, "PROVINCIA"),
                        DISTRITO = GetString(odr, "DISTRITO")
                    });
                }

                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                response.C_TABLE = list;
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("GetiIntermedsFirmasVIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Actualiza el id y el estado del documento en el proveedor de firma (TOC) para la cotización.</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_DOCUMENTO_TOC_VIGP. No lanza: si falla devuelve P_NCODE 1 y ex.Message.
        /// <para>
        /// Paridad (rareza del legado): en P_NADD_INTENTOS se envía P_NSTATE_DOC_TOC, no P_NADD_INTENTO. El SP solo suma
        /// el intento (NINTENTOS_CAMBIO_FIRMA + 1 y NINSDOC_CHANGSIGN = 1) cuando P_NADD_INTENTOS = 1, así que el intento se
        /// cuenta al registrar el documento (estado 1) y no al iniciar el proceso de firma (estado 2, P_NADD_INTENTO 1).
        /// Se mantiene igual para no cambiar el contador que ve la pantalla de consulta.
        /// </para>
        /// </remarks>
        public GenericResponseVIGPVM UpdateDocumentoTocStatus(UpdateDocumentoTocBM data)
        {
            var response = new GenericResponseVIGPVM();
            var procedure = ProcedureName.pkg_quotation_process_vigp + ".SP_UPD_DOCUMENTO_TOC_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NIDDOCUMENTO_TOC", OracleDbType.Varchar2,
                        string.IsNullOrEmpty(data.P_NIDDOCUMENTO_TOC) ? (object)DBNull.Value : data.P_NIDDOCUMENTO_TOC, ParameterDirection.Input),
                    new OracleParameter("P_NSTATE_DOC_TOC", OracleDbType.Int32,
                        data.P_NSTATE_DOC_TOC.HasValue ? (object)data.P_NSTATE_DOC_TOC.Value : DBNull.Value, ParameterDirection.Input),
                    // Paridad: el legado manda el estado (ver remarks). Con P_NSTATE_DOC_TOC null lanzaría (todas las llamadas lo envían).
                    new OracleParameter("P_NADD_INTENTOS", OracleDbType.Int32, data.P_NSTATE_DOC_TOC.Value, ParameterDirection.Input),
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("UpdateDocumentoTocStatus", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.Message;
            }
            finally { ELog.CloseConnection(odr); } // el legado no cerraba el reader aquí

            return response;
        }

        // ---------------------------------------------------------------- Monitoreo (MONITORPKG)

        /// <summary>
        /// Registra un paso del flujo en el log de monitoreo (equivalente a LogControl.SaveMonitor del legado).
        /// </summary>
        /// <remarks>
        /// SP: MONITORPKG.INSERT_LOG_SP. El legado lo ejecutaba en INSUDB@VISUALTIME7 (ExecuteByStoredProcedureVT); el
        /// LogControl.SaveMonitor de este repo usa cnxStringOracleTIMEP (= DBNCVL), por eso aquí va por ExecuteVigp.
        /// Diferencia con el legado: no lanza. Allí un fallo del log abortaba la firma (y si fallaba dentro del catch,
        /// respondía 500); aquí se registra en el log de archivo y el flujo sigue.
        /// </remarks>
        public void SaveMonitor(string level, string message, string exception, long? entityId, int? apiCodeId, string api, string procedure)
        {
            OracleDataReader odr = null;

            try
            {
                // Orden de parámetros = el del legado (Oracle enlaza por posición). P_NID_JOB / P_SJOB no se usan en este flujo.
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_ENTITY", OracleDbType.Int64, (object)entityId ?? DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_NID_JOB", OracleDbType.Int32, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_SJOB", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_NID_API_CODE", OracleDbType.Int32, (object)apiCodeId ?? DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_SAPI", OracleDbType.Varchar2, (object)api ?? DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_SPROCEDURE", OracleDbType.Varchar2, (object)procedure ?? DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_SEXCEPTION_LEVEL", OracleDbType.Varchar2, (object)level ?? DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, (object)message ?? DBNull.Value, ParameterDirection.Input),
                    new OracleParameter("P_SSTACKTRACE", OracleDbType.Varchar2, (object)exception ?? DBNull.Value, ParameterDirection.Input)
                };

                odr = (OracleDataReader)ExecuteVigp("MONITORPKG.INSERT_LOG_SP", parameters);
            }
            catch (Exception ex)
            {
                LogControl.save("SaveMonitorVIGP", $"{api} | {message} | {ex}", "3");
            }
            finally { ELog.CloseConnection(odr); }
        }

        /// <summary>Siguiente código de llamada para agrupar los registros de monitoreo (MAX + 1).</summary>
        /// <remarks>
        /// SP: MONITORPKG.GET_MAX_API_CODE_MNTR (VISUALTIME7, como el legado). Diferencia: si falla devuelve 0 en lugar de lanzar
        /// (en el legado la excepción salía antes del try del flujo y respondía 500).
        /// </remarks>
        public int GetApiCode()
        {
            OracleDataReader odr = null;

            try
            {
                var P_MAX_API_CODE = new OracleParameter("P_MAX_API_CODE", OracleDbType.Int64, ParameterDirection.Output);
                odr = (OracleDataReader)ExecuteVigp("MONITORPKG.GET_MAX_API_CODE_MNTR", new List<OracleParameter> { P_MAX_API_CODE });
                return Convert.ToInt32(P_MAX_API_CODE.Value.ToString()) + 1;
            }
            catch (Exception ex)
            {
                LogControl.save("GetApiCodeVIGP", ex.ToString(), "3");
                return 0;
            }
            finally { ELog.CloseConnection(odr); }
        }
    }
}
