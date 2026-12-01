using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Comentarios (derivaciones) de la cotización VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (InsCommentsCotiVIGP, GetCommentsCotiVIGP,
    /// ValidarListoParaEmitir y SendPepEvaluationNotification).
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros (Oracle enlaza por posición: no cambiar el orden), tipos y
    /// manejo de errores (P_NCODE = 1 con el detalle de la excepción).
    /// </remarks>
    public class VigpCommentDA : VidaInversionDABase
    {
        private readonly WebServiceUtil _webServiceUtil = new WebServiceUtil();

        /// <summary>Estado "derivado a operaciones": tras grabar se valida si la cotización queda lista para emitir.</summary>
        private const int StateDerivadoOperaciones = 14;
        /// <summary>Estado "aprobado por soporte (PEP)": se notifica la evaluación PEP aprobada.</summary>
        private const int StateAprobadoSoportePep = 15;
        /// <summary>Estado "derivado a soporte (PEP)": se notifica la evaluación PEP pendiente.</summary>
        private const int StateDerivadoSoportePep = 17;

        /// <summary>
        /// Graba el comentario de la derivación y, según el estado destino, valida "listo para emitir" (14) o envía
        /// la notificación de evaluación PEP (15 / 17). SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_COMMENT_COTI_VIGP.
        /// </summary>
        /// <remarks>
        /// Paridad: la validación y la notificación corren aunque el SP devuelva P_NCODE distinto de 0 (solo se
        /// saltan si el SP lanza excepción), y sus errores no cambian la respuesta (solo se registran en el log).
        /// En el legado la notificación era síncrona (Task.Run(...).GetResult()); aquí se espera con await.
        /// </remarks>
        public async Task<ResponseVIGPVM> InsCommentsCotiVIGP(QuotationAddStateVIGPBM data)
        {
            var response = new ResponseVIGPVM();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_INS_COMMENT_COTI_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    // P_NID_PROC: comentado en el legado (no se manda).
                    new OracleParameter("P_NID_STATE", OracleDbType.Int32, data.P_NID_STATE_DER, ParameterDirection.Input),
                    new OracleParameter("P_SCOMMENT", OracleDbType.NVarchar2, data.P_SCOMMENT, ParameterDirection.Input),
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.P_NUSERCODE, ParameterDirection.Input),
                    new OracleParameter("P_NFLAG_COTIZACION", OracleDbType.Int32, data.P_NFLAG_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_FLAG_FILE_CLIENTE", OracleDbType.Varchar2, data.P_FLAG_FILE_CLIENTE, ParameterDirection.Input),
                    P_NCODE,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();

                if (data.P_NID_STATE_DER == StateDerivadoOperaciones)
                {
                    // Verificar si la cotización está lista para emitir (el SP la marca en estado 34).
                    try
                    {
                        if (ValidarListoParaEmitir(data.P_NID_COTIZACION))
                        {
                            // Paridad: el legado registraba con la etiqueta "SaveDocumentsVIGP" (código copiado de ahí).
                            LogControl.save("SaveDocumentsVIGP",
                                $"Cotización {data.P_NID_COTIZACION} validada y marcada como LISTA PARA EMITIR", "1");
                        }
                    }
                    catch (Exception ex)
                    {
                        LogControl.save("SaveDocumentsVIGP_ValidarEmitir",
                            $"Error al validar estado LISTO PARA EMITIR: {ex.Message}", "3");
                    }
                }

                try
                {
                    if (data.P_NID_STATE_DER == StateDerivadoSoportePep)
                    {
                        await SendPepEvaluationNotification(data.P_NID_COTIZACION, false);
                    }

                    if (data.P_NID_STATE_DER == StateAprobadoSoportePep)
                    {
                        await SendPepEvaluationNotification(data.P_NID_COTIZACION, true);
                    }
                }
                catch (Exception ex)
                {
                    LogControl.save("SendPepEvaluationNotification", $"Error al enviar notificacion PEP: {ex.Message}", "3");
                }
            }
            catch (Exception ex)
            {
                LogControl.save("InsCommentsCotiVIGP", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_MESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Comentarios / movimientos de la cotización (todas las columnas como texto, "" si son nulas).
        /// SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_SEL_COMMENT_COTI_VIGP.
        /// </summary>
        /// <remarks>
        /// Paridad: si falla, P_NCODE = 1 con la excepción en P_SMESSAGE y C_TABLE nulo (en NET10 la propiedad nula se
        /// omite del JSON; el front solo lee C_TABLE cuando P_NCODE es 0).
        /// </remarks>
        public QuotationStateVIGPVM GetCommentsCotiVIGP(QuotationStateVIGPBM data)
        {
            var response = new QuotationStateVIGPVM();
            var list = new List<QuotationStateVIGPVM.StatesVIGP>();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_SEL_COMMENT_COTI_VIGP";
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                // El legado no fijaba Size; se fija 4000 para que un mensaje del SP no exceda el buffer de salida.
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.P_NID_PROC, ParameterDirection.Input),
                    P_NCODE,
                    P_SMESSAGE,
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                while (odr.Read())
                {
                    list.Add(new QuotationStateVIGPVM.StatesVIGP
                    {
                        NID_COTIZACION = GetString(odr, "NID_COTIZACION"),
                        NMOVEMENT = GetString(odr, "NMOVEMENT"),
                        NID_STATE = GetString(odr, "NID_STATE"),
                        // Paridad: el legado convertía las fechas con ToString() (cultura del servidor, es-MX en ambos).
                        DEFFECDATE = GetString(odr, "DEFFECDATE"),
                        DCOMPDATE = GetString(odr, "DCOMPDATE"),
                        DNULLDATE = GetString(odr, "DNULLDATE"),
                        NUSERCODE = GetString(odr, "NUSERCODE"),
                        SCOMMENT = GetString(odr, "SCOMMENT"),
                        SNAME = GetString(odr, "SNAME"),
                        SDESCRIPTION = GetString(odr, "SDESCRIPTION"),
                        FLAG_FILE_CLIENTE = GetString(odr, "FLAG_FILE_CLIENTE"),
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
                LogControl.save("GetCommentsCotiVIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Auxiliares de InsCommentsCotiVIGP
        // =====================================================================

        /// <summary>
        /// Valida si la cotización cumple los requisitos para emitir (el SP la marca como lista, estado 34).
        /// SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDAR_LISTO_PARA_EMITIR.
        /// </summary>
        /// <remarks>
        /// Origen: QuotationDA.ValidarListoParaEmitir del legado; aquí solo se devuelve RESULTADO (lo único que usa
        /// InsCommentsCotiVIGP). Si falla, registra el error y devuelve false (igual que el legado).
        /// </remarks>
        private bool ValidarListoParaEmitir(int nidCotizacion)
        {
            OracleDataReader odr = null;

            try
            {
                var p_result = new OracleParameter("p_result", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("p_nid_cotizacion", OracleDbType.Int32, nidCotizacion, ParameterDirection.Input),
                    new OracleParameter("p_nusercode", OracleDbType.Int32, DBNull.Value, ParameterDirection.Input),
                    p_result
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VALIDAR_LISTO_PARA_EMITIR", parameters);

                return Convert.ToInt32(p_result.Value.ToString()) == 1;
            }
            catch (Exception ex)
            {
                LogControl.save("ValidarListoParaEmitir", ex.ToString(), "3");
                return false;
            }
            finally { ELog.CloseConnection(odr); }
        }

        /// <summary>
        /// Notifica la evaluación PEP (aprobada o pendiente) al backend de VIGP: POST { nidCotizacion, isApproved }
        /// a la URL de la clave SendPepEvaluationNotificationVIGP (appConfig.xml). Nunca lanza.
        /// </summary>
        /// <remarks>
        /// [MIGRACIÓN VIGP] Desviación consciente: el legado usaba como respaldo la URL de PRODUCCIÓN
        /// (https://protectavigp.protectasecurity.pe/backend/api/notification/pep-evaluation/send) si la clave venía
        /// vacía. Pero su obtainConfig, cuando la clave no existe, devuelve el texto de la excepción (no vacío), así
        /// que con el appConfig.xml del repo legado (que no tiene la clave) la llamada fallaba y nunca se enviaba nada.
        /// Aquí obtainConfig devuelve "" si falta la clave: para no notificar a producción desde DEV/QA, sin clave no
        /// se envía (se registra en el log). Para activarla, agregar la clave en appConfig.xml de cada ambiente.
        /// </remarks>
        private async Task SendPepEvaluationNotification(int nidCotizacion, bool isApproved = true)
        {
            try
            {
                LogControl.save("SendPepEvaluationNotification", $"Iniciando consumo API PEP Evaluation para cotizacion {nidCotizacion}", "1");

                string url = ELog.obtainConfig("SendPepEvaluationNotificationVIGP");
                if (string.IsNullOrEmpty(url))
                {
                    LogControl.save("SendPepEvaluationNotification",
                        $"Cotizacion {nidCotizacion} - No se envía: falta la clave SendPepEvaluationNotificationVIGP en appConfig.xml", "3");
                    return;
                }

                var requestPayload = new
                {
                    nidCotizacion = nidCotizacion,
                    isApproved = isApproved
                };

                string jsonRequest = JsonHelper.Serialize(requestPayload);

                string responseContent = await _webServiceUtil.InvocarServicioEmail(jsonRequest, url);

                LogControl.save("SendPepEvaluationNotification", $"Cotizacion {nidCotizacion} - Respuesta API: {responseContent}", "1");
            }
            catch (Exception ex)
            {
                LogControl.save("SendPepEvaluationNotification", $"Error al consumir API PEP Evaluation para cotizacion {nidCotizacion}: {ex.Message}", "3");
            }
        }
    }
}
