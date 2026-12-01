using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Consulta de cotizaciones VIGP (pantalla "Consulta de cotizaciones"): bandeja, estados y cambio de tipo de firma.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (GetQuotationsVIGP, GetStatusList, UpdateCambioFirma,
    /// GetQuotationDefinitiveConsult, GetFileClientStates).
    /// </summary>
    public class VigpQueryDA : VidaInversionDABase
    {
        /// <summary>Bandeja de cotizaciones VIGP con los filtros de la pantalla y la jerarquía del usuario.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_CONSULTA_COTI. Si falla: ErrorCode = 1 y MessageError = excepción (paridad).</remarks>
        public GenericResponseVM GetQuotationsVIGP(QuotationSearchBM data)
        {
            var resultPackage = new GenericResponseVM();
            var list = new List<QuotationVM>();
            OracleDataReader odr = null;

            try
            {
                // Mismas conversiones que el legado (Convert.ToInt32 de los textos del filtro): un valor vacío lanza y cae en el catch.
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, Convert.ToInt32(data.Nbranch), ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, Convert.ToInt32(data.ProductType), ParameterDirection.Input),
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int32, Convert.ToInt32(data.User), ParameterDirection.Input),
                    new OracleParameter("P_NCANAL", OracleDbType.Int64, Convert.ToInt64(data.Channel), ParameterDirection.Input),
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, Convert.ToInt32(data.QuotationNumber), ParameterDirection.Input),
                    new OracleParameter("P_NTIPO_STATE", OracleDbType.Int32, Convert.ToInt32(data.StateType), ParameterDirection.Input),
                    new OracleParameter("P_NTIPO_CLI", OracleDbType.Int32, Convert.ToInt32(data.ClientType), ParameterDirection.Input),
                    new OracleParameter("P_NTIPO_DOC", OracleDbType.Int32, Convert.ToInt32(data.ContractorDocumentType), ParameterDirection.Input),
                    new OracleParameter("P_SNUMERO_DOC", OracleDbType.Varchar2, data.ContractorDocumentNumber, ParameterDirection.Input),
                    new OracleParameter("P_SNOMBRES", OracleDbType.Varchar2, data.ContractorFirstName, ParameterDirection.Input),
                    new OracleParameter("P_SAPELLIDO_PAT", OracleDbType.Varchar2, data.ContractorPaternalLastName, ParameterDirection.Input),
                    new OracleParameter("P_SAPELLIDO_MAT", OracleDbType.Varchar2, data.ContractorMaternalLastName, ParameterDirection.Input),
                    new OracleParameter("P_NPROFILE", OracleDbType.Int32, data.NumberProfile, ParameterDirection.Input),
                    new OracleParameter("P_NADVISER", OracleDbType.Int32, data.AdviserType, ParameterDirection.Input),
                    new OracleParameter("P_NSUPERVISOR", OracleDbType.Int64, data.SupervisorType, ParameterDirection.Input),
                    new OracleParameter("P_NBOSS", OracleDbType.Int64, data.BossType, ParameterDirection.Input),
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                    new OracleParameter("P_NCODE", OracleDbType.Int64, ParameterDirection.Output),
                    new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VIGP_CONSULTA_COTI", parameters);
                while (odr.Read())
                {
                    list.Add(new QuotationVM
                    {
                        QuotationNumber = GetString(odr, "NRO_COTIZACION").Trim(),
                        IdProspect = GetInt(odr, "NID_PROSPECT"),
                        ContractorDocumentNumber = GetString(odr, "DOC_CONTRATANTE").Trim(),
                        ContractorFullName = GetString(odr, "NOMBRE_CONTRATANTE").Trim(),
                        ContractorSclient = GetString(odr, "SCLIENT_CONTRATANTE").Trim(),
                        InsuredDocumentNumber = GetString(odr, "DOC_ASEGURADO").Trim(),
                        InsuredFullName = GetString(odr, "NOMBRE_ASEGURADO").Trim(),
                        InsuredSclient = GetString(odr, "SCLIENT_ASEGURADO").Trim(),
                        NCURRENCY = GetInt(odr, "MONEDA"),
                        CURRENCY_DESC = GetString(odr, "DESC_MONEDA").Trim(),
                        NCONTRIBUTION = GetInt(odr, "APORTE"),
                        TYPE_FUND_DESC = GetString(odr, "FONDO").Trim(),
                        AseosrComercial = GetString(odr, "SNAME").Trim(),
                        SDESC_STATE = GetString(odr, "ESTADO").Trim(),
                        SSTATREGT = GetInt(odr, "SSTATREGT"),
                        NSTATE_DOC_TOC = GetInt(odr, "NSTATE_DOC_TOC"),
                        // El legado hacía ToString() de lo que devuelva el cursor (texto con el formato de la BD).
                        DEFFECT_PRELIMINARY = GetString(odr, "FECHA_PRELIMINAR").Trim(),
                        DEFFECT_DEFINITIVE = GetString(odr, "FECHA_DEFINITIVA").Trim(),
                        StatusPreleminary = GetInt(odr, "AVANCE_PRELIMINAR"),
                        RemainingDaysPre = GetInt(odr, "DIAS_FALTANTES_PRE"),
                        StatusDefinitive = GetInt(odr, "AVANCE_DEFINITIVO"),
                        RemainingDaysDef = GetInt(odr, "DIAS_FALTANTES_DEF"),
                        NID_STATE = GetInt(odr, "NID_STATE"),
                        FLAG_FILE_CLIENTE = GetString(odr, "FLAG_FILE_CLIENTE").Trim(),
                        ISPEP = GetInt(odr, "ISPEP"),
                        ISFAMPEP = GetInt(odr, "ISFAMPEP"),
                        WSPEP = GetInt(odr, "WSPEP"),
                        DCISPEP = GetInt(odr, "DCISPEP"),
                        INSU_ISPEP = GetInt(odr, "INSU_ISPEP"),
                        INSU_ISFAMPEP = GetInt(odr, "INSU_ISFAMPEP"),
                        INSU_WSPEP = GetInt(odr, "INSU_WSPEP"),
                        INSU_DCISPEP = GetInt(odr, "INSU_DCISPEP"),
                        NINTENTOS_CAMBIO_FIRMA = GetInt(odr, "NINTENTOS_CAMBIO_FIRMA"),
                        NSIGNATURE_TYPE = GetInt(odr, "NSIGNATURE_TYPE"),
                        NSTATE_SIGN = GetInt(odr, "NSTATE_SIGN"),
                        NDAYS_DEF = odr["NDAYS_DEF"] == DBNull.Value ? (int?)null : Convert.ToInt32(odr["NDAYS_DEF"]),
                    });
                }

                resultPackage.StatusCode = 0;
                resultPackage.GenericResponse = list;
            }
            catch (Exception ex)
            {
                resultPackage.MessageError = ex.ToString();
                resultPackage.ErrorCode = 1;
                LogControl.save("GetQuotationsVIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return resultPackage;
        }

        /// <summary>
        /// Estados de cotización para el combo, filtrados por la clave statusList{certype}{codProduct} de appConfig
        /// (VIGP: statusList318 en la consulta de cotizaciones, statusList418 en la definitiva).
        /// </summary>
        /// <remarks>
        /// SP: PKG_PV_COTIZACION.REA_EST_COTIZA. Antes en el QuotationController compartido de NET10, que lo ejecutaba
        /// en DBNCVL (cnxStringOracleTIMEP). Aquí va por la conexión de VIGP (VISUALTIME7).
        /// Si falla, el legado registraba el error y devolvía la lista armada hasta ese punto (sin filtrar).
        /// </remarks>
        public List<StatusVM> GetStatusList(string certype, string codProduct)
        {
            var list = new List<StatusVM>();
            OracleDataReader odr = null;

            try
            {
                string[] statusList = ELog.obtainConfig("statusList" + certype + codProduct).Split(';');
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_SCERTYPE", OracleDbType.Varchar2, certype, ParameterDirection.Input),
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_Cotizacion + ".REA_EST_COTIZA", parameters);
                while (odr.Read())
                {
                    list.Add(new StatusVM
                    {
                        Id = odr["COD_ESTADO"].ToString(),
                        Name = odr["DES_ESTADO"].ToString(),
                    });
                }

                list = list.Where(x => statusList.Contains(x.Id)).ToList();
            }
            catch (Exception ex)
            {
                LogControl.save("GetStatusList", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return list;
        }

        /// <summary>Estado actual (P_NID_STATE), preliminar (P_PRE_STATE) y definitivo (P_DEF_STATE) de la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_NID_STATE_AND_DEF_STATE. Si falla devuelve todo en 0 (paridad).</remarks>
        public NidStateAndDefStateVM GetNidStateAndDefState(int nidCotizacion)
        {
            var response = new NidStateAndDefStateVM();
            OracleDataReader odr = null;

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nidCotizacion, ParameterDirection.Input),
                    new OracleParameter("C_TABLE_WORK", OracleDbType.RefCursor, ParameterDirection.Output),
                    new OracleParameter("P_NSECCION", OracleDbType.Int32, ParameterDirection.Output),
                    new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output),
                    new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VIGP_GET_NID_STATE_AND_DEF_STATE", parameters);
                if (odr.Read())
                {
                    response.P_DEF_STATE = GetInt(odr, "P_DEF_STATE");
                    response.P_NID_STATE = GetInt(odr, "P_NID_STATE");
                    response.P_PRE_STATE = GetInt(odr, "P_PRE_STATE");
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetNidStateAndDefState", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Estado actual de la cotización (P_NID_STATE).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_NID_STATE_COTIZAC. Si falla devuelve 0 (paridad).</remarks>
        public NidStateCotizacVM GetNidStateCotizac(int nidCotizacion)
        {
            var response = new NidStateCotizacVM();
            OracleDataReader odr = null;

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nidCotizacion, ParameterDirection.Input),
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                    new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output),
                    new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VIGP_NID_STATE_COTIZAC", parameters);
                if (odr.Read())
                {
                    response.P_NID_STATE = GetInt(odr, "P_NID_STATE");
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetNidStateCotizac", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Bandeja "Solicitudes de cotización" (cotizaciones definitivas VIGP) con los filtros de la pantalla.</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_CONSULTA_COTI_DEF. Paridad: las fechas del filtro llegan como texto
        /// dd/MM/yyyy y se convierten como el legado (Convert.ToDateTime con su cultura es-MX); si fallan, P_NCODE = 1 y
        /// P_SMESSAGE = excepción. P_STIP_CLI va como Varchar2 aunque en BD es NUMBER (igual que el legado).
        /// </remarks>
        public ResponseQuotationDefinitiveVM GetQuotationDefinitiveConsult(QuotationDefinitiveConsultBM data)
        {
            var response = new ResponseQuotationDefinitiveVM();
            var list = new List<ListQuotationDefinitiveVM>();
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.P_NBRANCH, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCT, ParameterDirection.Input),
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_DFECHA_DESDE", OracleDbType.Date, ParseLegacyDate(data.P_DFECHA_DESDE), ParameterDirection.Input),
                    new OracleParameter("P_DFECHA_HASTA", OracleDbType.Date, ParseLegacyDate(data.P_DFECHA_HASTA), ParameterDirection.Input),
                    new OracleParameter("P_STIP_CLI", OracleDbType.Varchar2, data.P_STIP_CLI, ParameterDirection.Input),
                    new OracleParameter("P_NTIP_DOC", OracleDbType.Int32, data.P_NTIP_DOC, ParameterDirection.Input),
                    new OracleParameter("P_SNUM_DOC", OracleDbType.Varchar2, data.P_SNUM_DOC, ParameterDirection.Input),
                    new OracleParameter("P_SNOMBRES", OracleDbType.Varchar2, data.P_SNOMBRES, ParameterDirection.Input),
                    new OracleParameter("P_APELLIDO_PAT", OracleDbType.Varchar2, data.P_APELLIDO_PAT, ParameterDirection.Input),
                    new OracleParameter("P_APELLIDO_MAT", OracleDbType.Varchar2, data.P_APELLIDO_MAT, ParameterDirection.Input),
                    new OracleParameter("P_QUOTATION_STATES", OracleDbType.Int32, data.P_QUOTATION_STATES, ParameterDirection.Input),
                    new OracleParameter("P_STATUS_FILE", OracleDbType.Int64, data.P_STATUS_FILE, ParameterDirection.Input),
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VIGP_CONSULTA_COTI_DEF", parameters);
                while (odr.Read())
                {
                    list.Add(new ListQuotationDefinitiveVM
                    {
                        NCOTIZACION = GetString(odr, "NCOTIZACION"),
                        NID_PROSPECT = GetString(odr, "NID_PROSPECT"),
                        NPOLIZA = odr["NPOLIZA"] == DBNull.Value ? "-" : odr["NPOLIZA"].ToString(),
                        SDOC_CON = GetString(odr, "SDOC_CON"),
                        SNOMBRE_CONTRATANTE = GetString(odr, "SNOMBRE_CONTRATANTE"),
                        SDOC_ASE = GetString(odr, "SDOC_ASE"),
                        SNOMBRE_ASEGURADO = GetString(odr, "SNOMBRE_ASEGURADO"),
                        // El legado hacía ToString() del valor; si el cursor trae DATE se formatea con la cultura del legado.
                        DFECHA_COT_DEF = odr["DFECHA_COT_DEF"] is DateTime fecha ? fecha.ToString(LegacyCulture) : GetString(odr, "DFECHA_COT_DEF"),
                        SEST_COT = GetString(odr, "SEST_COT"),
                        SEST_FILE = GetString(odr, "SEST_FILE"),
                        SSTATREGT = GetInt(odr, "SSTATREGT"),
                        SMODE = GetString(odr, "SMODE"),
                    });
                }

                response.C_TABLE = list;
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("GetQuotationDefinitiveConsult", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Estados del file del cliente para el combo de "Solicitudes de cotización".</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_STATUS_FILE_CLIENT. Si falla devuelve la lista armada hasta ese punto (paridad).</remarks>
        public List<StatusFileClientVM> GetFileClientStates()
        {
            var list = new List<StatusFileClientVM>();
            OracleDataReader odr = null;

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_STATUS_FILE_CLIENT", parameters);
                while (odr.Read())
                {
                    list.Add(new StatusFileClientVM
                    {
                        Ncode = int.Parse(odr["NCODE"].ToString()),
                        Sdescripction = odr["SDESCRIPCTION"].ToString(),
                    });
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetFileClientStates", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return list;
        }

        /// <summary>Rescate, rescate parcial, DPS y coberturas de la cotización (pantalla de evaluación).</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_ADDITIONAL_INFORMATION_POLICY. Paridad: si falla devuelve un objeto vacío
        /// (sin CoverList) y solo registra el error.
        /// </remarks>
        public AdditionalInformationPolicyVM GetAdditionalInformationPolicy(AdditionalInformationPolicyBM request)
        {
            var result = new AdditionalInformationPolicyVM();
            var items = new List<CoverItem>();
            OracleDataReader odr = null;

            try
            {
                var P_RESCUE = new OracleParameter("P_RESCUE", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output);
                var P_PARTIAL_RESCUE = new OracleParameter("P_PARTIAL_RESCUE", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output);
                var P_DPS = new OracleParameter("P_DPS", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.Nid_cotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.Nid_proc, ParameterDirection.Input),
                    P_RESCUE,
                    P_PARTIAL_RESCUE,
                    P_DPS,
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_ADDITIONAL_INFORMATION_POLICY", parameters);
                while (odr.Read())
                {
                    items.Add(new CoverItem
                    {
                        Sdescript = GetString(odr, "SDESCRIPT"),
                        Ncapital = odr["NCAPITAL"] == DBNull.Value ? "" : odr["NCAPITAL"],
                        Nagemining = GetInt(odr, "NAGEMINING"),
                        Nagemaxing = GetInt(odr, "NAGEMAXING"),
                        Nageper = GetInt(odr, "NAGEPER"),
                    });
                }

                result.Rescue = P_RESCUE.Value.ToString();
                result.Partial_rescue = P_PARTIAL_RESCUE.Value.ToString();
                result.Dps = P_DPS.Value.ToString();
                result.CoverList = items;
            }
            catch (Exception ex)
            {
                result = new AdditionalInformationPolicyVM();
                LogControl.save("GetAdditionalInformationPolicy", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>Historial de evaluaciones de la cotización (pantalla de evaluación).</summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_HISTORIAL_EVALUACIONES. Paridad: Comentario siempre "-" (el legado no
        /// mostraba SCOMMENT); si falla, P_NCODE = 1 y P_SMESSAGE = excepción, con las filas leídas hasta ese punto.
        /// </remarks>
        public HistorialEvaluacionesVM GetHistorialEvaluaciones(HistorialEvaluacionesBM request)
        {
            var result = new HistorialEvaluacionesVM { Evaluaciones = new List<HistorialEvaluacionItemVM>() };
            OracleDataReader odr = null;

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("p_nid_cotizacion", OracleDbType.Int64, request.NumeroCotizacion, ParameterDirection.Input),
                    new OracleParameter("p_cursor", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_GET_HISTORIAL_EVALUACIONES", parameters);
                while (odr.Read())
                {
                    result.Evaluaciones.Add(new HistorialEvaluacionItemVM
                    {
                        Descripcion = odr["SDESCRIPT"].ToString(),
                        Fecha = Convert.ToDateTime(odr["DCOMPDATE"]),
                        Comentario = "-",
                        NombreUsuario = odr["USER_NAME"].ToString(),
                        Perfil = odr["SNAME"].ToString(),
                    });
                }

                result.P_NCODE = 0;
                result.P_SMESSAGE = "Consulta exitosa";
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("GetHistorialEvaluaciones", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>Registra el cambio de tipo de firma de la cotización.</summary>
        /// <remarks>
        /// SP: PKG_PD_PROSPECTS.SP_UPDATE_CAMBIO_FIRMA. Paridad: si falla responde P_NCODE = 0 y P_COD_ERR = 0 con
        /// P_SMESSAGE = "Error: ..." (el legado no marcaba el error en los códigos).
        /// </remarks>
        public QuotationResponseVM UpdateCambioFirma(QuotationCambioFirmaBM request)
        {
            var result = new QuotationResponseVM();

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NCAMBIO_FIRMA", OracleDbType.Int32, request.NCAMBIO_FIRMA, ParameterDirection.Input),
                    P_NCODE,
                    P_SMESSAGE
                };

                ExecuteVigp(ProcedureName.pkg_Prospect + ".SP_UPDATE_CAMBIO_FIRMA", parameters, enuTypeExecute.ExecuteNonQuery);
                result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_NCODE = 0;
                result.P_COD_ERR = 0;
                result.P_SMESSAGE = $"Error: {ex.Message}";
                LogControl.save("UpdateCambioFirma", ex.ToString(), "3");
            }

            return result;
        }
    }
}
