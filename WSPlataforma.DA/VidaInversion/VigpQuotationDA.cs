using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using WSPlataforma.Entities.Cliente360.BindingModel;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.ProspectModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Núcleo de cotización VIGP: fondos, planes del tarifario, fechas, cotizaciones vigentes/no vigentes y anulación.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (paquetes PKG_PD_PROCCES_QUOTATION_VIGP y PKG_PD_PROSPECTS).
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros, tipos y manejo de errores. Cambia el ejecutor
    /// (<see cref="VidaInversionDABase.ExecuteVigp"/>) y la lectura de fechas, que en el legado dependía de la
    /// cultura es-MX del servidor (ver <see cref="VidaInversionDABase.LegacyCulture"/>).
    /// </remarks>
    public class VigpQuotationDA : VidaInversionDABase
    {
        private readonly WebServiceUtil _webServiceUtil = new WebServiceUtil();

        // =====================================================================
        // Catálogos y tarifario
        // =====================================================================

        /// <summary>Fondos de inversión. SP PKG_PD_PROSPECTS.SP_LIST_INVESTMENT_FUNDS.</summary>
        public List<InvestmentFundsVM> InvestmentFunds()
        {
            var response = new List<InvestmentFundsVM>();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("C_CURSOR", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_Prospect + ".SP_LIST_INVESTMENT_FUNDS", parameters);
                while (odr.Read())
                {
                    response.Add(new InvestmentFundsVM
                    {
                        NFUNDS = GetInt(odr, "NFUNDS"),
                        SDESCRIPT = GetString(odr, "SDESCRIPT"),
                        NQUAN_AVAIL = GetInt(odr, "NQUAN_AVAIL"),
                        NQUAN_MAX = GetInt(odr, "NQUAN_MAX"),
                        NQUAN_MIN = GetInt(odr, "NQUAN_MIN"),
                        SSTATREGT = GetString(odr, "SSTATREGT"),
                        NCOUNTRY = GetInt(odr, "NCOUNTRY"),
                        NSERIES = GetInt(odr, "NSERIES"),
                        NRUN = GetInt(odr, "NRUN"),
                        STICKER = GetString(odr, "STICKER"),
                        SISIN_CODE = GetString(odr, "SISIN_CODE"),
                        SGUARANTEED = GetString(odr, "SGUARANTEED"),
                        SROUTINE = GetString(odr, "SROUTINE"),
                        SCREDIT = GetString(odr, "SCREDIT"),
                        SLARGE_DES = GetString(odr, "SLARGE_DES"),
                        SSHORT_DES = GetString(odr, "SSHORT_DES"),
                    });
                }
            }
            catch (Exception ex)
            {
                response = new List<InvestmentFundsVM>();
                LogControl.save("InvestmentFunds", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Planes del tarifario VIGP (servicio externo; URL en la clave planesTarifarioVIGP, con "0" como id de tarifario).
        /// Si el ramo/producto no es VIGP devuelve la respuesta vacía, igual que el legado.
        /// </summary>
        public async Task<TariffPlanListVM> GetListaPlanes(TariffPlanListBM data)
        {
            var response = new TariffPlanListVM();

            try
            {
                if (ELog.obtainConfig("vidaIndividualBranch") == data.Nbranch.ToString()
                    && data.Nproduct == int.Parse(ELog.obtainConfig("vigpCodProduct")))
                {
                    string url = string.Format(ELog.obtainConfig("planesTarifarioVIGP"), "0");
                    string requestJson = JsonHelper.Serialize(data);
                    LogControl.save("GetListaPlanes-Request-Json", requestJson, "2");

                    string serviceResponse = await _webServiceUtil.InvocarTarifario(url, requestJson);
                    LogControl.save("GetListaPlanes-Reponse", serviceResponse, "2");

                    response = JsonHelper.Deserialize<TariffPlanListVM>(serviceResponse);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetListaPlanes", ex.ToString(), "3");
                response.IsSuccessful = false;
                response.Message = ex.ToString();
            }

            return response;
        }

        // =====================================================================
        // Cotizaciones del cliente
        // =====================================================================

        /// <summary>Cotizaciones vigentes del cliente. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_CURRENT_QUOTATIONS_VIGP.</summary>
        public List<QuotationVM> GetCotizacionesVigentesVIGP(ProspectClientBM usu)
        {
            return ReadQuotationsByClient("SP_GET_CURRENT_QUOTATIONS_VIGP", usu.P_SCLIENT, odr => new QuotationVM
            {
                QuotationNumber = GetString(odr, "NID_COTIZACION"),
                SAVING_TIME = GetString(odr, "SAVING_TIME"),
                CURRENCY_DESC = GetString(odr, "CURRENCY_DESC").Trim(),
                NCONTRIBUTION = odr["CONTRIBUTION"] == DBNull.Value ? 0 : Convert.ToDouble(odr["CONTRIBUTION"]),
                TYPE_FUND_DESC = GetString(odr, "TYPE_FUND").Trim(),
                DEFFECT_PRELIMINARY = GetString(odr, "DEFFECT_PRELIMINARY"),
                SDESC_STATE = GetString(odr, "DESC_STATE"),
                ContractorSclient = GetString(odr, "SCLIENT"),
                IdProspect = GetInt(odr, "NID_PROSPECT"),
                ISPEP = GetInt(odr, "ISPEP"),
                ISFAMPEP = GetInt(odr, "ISFAMPEP"),
                WSPEP = GetInt(odr, "WSPEP"),
                DCISPEP = GetInt(odr, "DCISPEP"),
            });
        }

        /// <summary>Cotizaciones no vigentes (anuladas) del cliente. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_CANCEL_QUOTATIONS_VIGP.</summary>
        public List<QuotationVM> GetCotizacionesNoVigentesVIGP(ProspectClientBM usu)
        {
            return ReadQuotationsByClient("SP_GET_CANCEL_QUOTATIONS_VIGP", usu.P_SCLIENT, odr => new QuotationVM
            {
                QuotationNumber = GetString(odr, "NID_COTIZACION"),
                CURRENCY_DESC = GetString(odr, "CURRENCY_DESC").Trim(),
                NCONTRIBUTION = odr["CONTRIBUTION"] == DBNull.Value ? 0 : Convert.ToDouble(odr["CONTRIBUTION"]),
                TYPE_FUND_DESC = GetString(odr, "TYPE_FUND").Trim(),
                DEFFECT_PRELIMINARY = GetString(odr, "DEFFECT_PRELIMINARY"),
            });
        }

        /// <summary>Anula la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_CANCEL_QUOTATIO_VIGP.</summary>
        public QuotationResponseVM CancelQuote(QuotationVM usu)
        {
            var result = new QuotationResponseVM();
            OracleDataReader odr = null;

            try
            {
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    // Paridad: en el legado la conversión está dentro del try (un número inválido devuelve P_COD_ERR = 1).
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, Convert.ToInt32(usu.QuotationNumber), ParameterDirection.Input),
                    P_MESSAGE, P_COD_ERR
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_CANCEL_QUOTATIO_VIGP", parameters);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("CancelQuote", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>
        /// Datos de la cotización preliminar (aporte, fondo, plazo, firmas, scoring y beneficiarios).
        /// SP PKG_PD_PROCCES_QUOTATION_VIGP.GET_INFO_COTIZACION_PRE.
        /// </summary>
        /// <remarks>
        /// Antes estaba en el QuotationController compartido de este repo, pero ejecutaba con cnxStringOracleTIMEP
        /// (= DBNCVL) y no encontraba las cotizaciones VIGP. Se movió aquí; la acción compartida quedó comentada.
        /// </remarks>
        public QuotationVM GetCotizacionPre(QuotationCabBM data)
        {
            var result = new QuotationVM();
            var itemsList = new List<aseguradoMas>();
            OracleDataReader odr = null;

            try
            {
                var P_NSAVING_TIME = new OracleParameter("P_NSAVING_TIME", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_CONTRIBUTION = new OracleParameter("P_CONTRIBUTION", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_NFUNDS = new OracleParameter("P_NFUNDS", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_NCURRENCY = new OracleParameter("P_NCURRENCY", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_DDATE_FUND = new OracleParameter("P_DDATE_FUND", OracleDbType.Date, ParameterDirection.Output) { Size = 9000 };
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_NIDPROD = new OracleParameter("P_NIDPROD", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_PAYFREQ_SDESCRIPT = new OracleParameter("P_PAYFREQ_SDESCRIPT", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_DDERIV_FIRMAS = new OracleParameter("P_DDERIV_FIRMAS", OracleDbType.Date, ParameterDirection.Output) { Size = 9000 };
                var P_NSTATE = new OracleParameter("P_NSTATE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_NSCORE = new OracleParameter("P_NSCORE", OracleDbType.Double, ParameterDirection.Output) { Size = 9000 };
                var P_NSCORE_INSU = new OracleParameter("P_NSCORE_INSU", OracleDbType.Double, ParameterDirection.Output);
                var P_NINTENTOS_CAMBIO_FIRMA = new OracleParameter("P_NINTENTOS_CAMBIO_FIRMA", OracleDbType.Int32, ParameterDirection.Output);
                var P_NINSDOC_CHANGSIGN = new OracleParameter("P_NINSDOC_CHANGSIGN", OracleDbType.Int32, ParameterDirection.Output);
                var P_NSIGNATURE_TYPE = new OracleParameter("P_NSIGNATURE_TYPE", OracleDbType.Int32, ParameterDirection.Output);
                var P_NDERIVFIRM_CHANGSIGN = new OracleParameter("P_NDERIVFIRM_CHANGSIGN", OracleDbType.Int32, ParameterDirection.Output);

                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_QUOTATIONNUMBER, ParameterDirection.Input),
                    P_NSAVING_TIME, P_CONTRIBUTION, P_NFUNDS, P_NCURRENCY, P_DDATE_FUND, P_NCODE, P_NIDPROD,
                    P_PAYFREQ_SDESCRIPT, P_DDERIV_FIRMAS, P_NSTATE, P_NSCORE, P_NSCORE_INSU,
                    P_NINTENTOS_CAMBIO_FIRMA, P_NINSDOC_CHANGSIGN, P_NSIGNATURE_TYPE, P_NDERIVFIRM_CHANGSIGN,
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_INFO_COTIZACION_PRE", parameters);

                while (odr.Read())
                {
                    itemsList.Add(new aseguradoMas
                    {
                        niddoc_type_beneficiary = GetString(odr, "NIDDOC_TYPE_PADRE"),
                        sclient = GetString(odr, "SCLIENT").Trim(),
                        sdesc_doc = GetString(odr, "DESC_TYPE_DOC").Trim(),
                        siddoc_beneficiary = GetString(odr, "SIDDOC_PADRE").Trim(),
                        nnationality = GetString(odr, "NNATIONALITY").Trim(),
                        sdesc_nationality = GetString(odr, "DESC_NATIONALITY").Trim(),
                        sfirstname = GetString(odr, "SFIRSTNAME"),
                        slastname = GetString(odr, "SLASTNAME"),
                        slastname2 = GetString(odr, "SLASTNAME2"),
                        sdesc_srelation = GetString(odr, "DESC_RELATION").Trim(),
                        dbirthdat = GetDate(odr, "DBIRTHDAT", "dd/MM/yyyy"),
                        ssexclien = GetString(odr, "SSEXCLIEN"),
                        srelation = GetString(odr, "NRELATION"),
                        percen_participation = GetString(odr, "PERCEN_PARTICIPATION"),
                        se_mail = GetString(odr, "SE_MAIL"),
                        sphone = GetString(odr, "SPHONE"),
                        IsLegalAge = GetInt(odr, "IS_LEGAL_AGE"),
                    });
                }

                result.P_NSAVING_TIME = Convert.ToInt32(P_NSAVING_TIME.Value.ToString());
                result.P_CONTRIBUTION = Convert.ToInt32(P_CONTRIBUTION.Value.ToString());
                result.P_NFUNDS = Convert.ToInt32(P_NFUNDS.Value.ToString());
                result.NCURRENCY = Convert.ToInt32(P_NCURRENCY.Value.ToString());
                // Paridad: si la fecha de abono viene nula el legado lanza (Convert.ToDateTime("null")) y responde P_COD_ERROR = 1.
                result.P_DDATE_FUND = FormatOutDate(P_DDATE_FUND.Value, "dd/MM/yyyy")
                    ?? throw new FormatException("P_DDATE_FUND nulo");
                result.P_COD_ERROR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.CodigoProceso = P_NIDPROD.Value.ToString();
                result.PAYFREQ_SDESCRIPT = P_PAYFREQ_SDESCRIPT.Value.ToString();
                result.P_DDERIV_FIRMAS = FormatOutDate(P_DDERIV_FIRMAS.Value, "dd/MM/yyyy") ?? "";
                result.P_NSTATE = Convert.ToInt32(P_NSTATE.Value.ToString());
                result.NINTENTOS_CAMBIO_FIRMA = Convert.ToInt32(P_NINTENTOS_CAMBIO_FIRMA.Value.ToString());
                result.NINSDOC_CHANGSIGN = Convert.ToInt32(P_NINSDOC_CHANGSIGN.Value.ToString());
                result.P_NSCORE = P_NSCORE.Value.ToString() == "null" ? 0.0 : Convert.ToDouble(P_NSCORE.Value.ToString(), System.Globalization.CultureInfo.InvariantCulture);
                result.P_NSCORE_INSU = P_NSCORE_INSU.Value.ToString() == "null" ? 0.0 : Convert.ToDouble(P_NSCORE_INSU.Value.ToString(), System.Globalization.CultureInfo.InvariantCulture);
                result.NSIGNATURE_TYPE = P_NSIGNATURE_TYPE.Value.ToString() == "null" ? 0 : Convert.ToInt32(P_NSIGNATURE_TYPE.Value.ToString());
                result.P_NDERIVFIRM_CHANGSIGN = P_NDERIVFIRM_CHANGSIGN.Value.ToString() == "null" ? 0 : Convert.ToInt32(P_NDERIVFIRM_CHANGSIGN.Value.ToString());
                result.List_beneficiary = itemsList;
            }
            catch (Exception ex)
            {
                result = new QuotationVM { P_COD_ERROR = 1 };
                LogControl.save("GetCotizacionPre", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        // =====================================================================
        // Fechas de la cotización
        // =====================================================================

        /// <summary>
        /// Fin de vigencia de la póliza vigente del cliente (texto). "1" si falla (paridad).
        /// SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_OBTENER_FECHA_FIN_VIGENCIA_POLIZA.
        /// </summary>
        public string GetFechaFinVigenciaPoliza(QuotationCabBM request)
        {
            OracleDataReader odr = null;
            try
            {
                var P_DATE_END = new OracleParameter("P_DATE_END", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, request.P_SCLIENT, ParameterDirection.Input),
                    P_DATE_END
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_OBTENER_FECHA_FIN_VIGENCIA_POLIZA", parameters);
                return P_DATE_END.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("GetFechaFinVigenciaPoliza", ex.ToString(), "3");
                return "1";
            }
            finally { ELog.CloseConnection(odr); }
        }

        /// <summary>
        /// Indica si la fecha cae en los últimos días del mes (regla de derivación a firmas/operaciones).
        /// SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDATE_LASTS_DAYS_MONTHS. Si falla, todo en 2 (paridad).
        /// </summary>
        /// <param name="valDate">Fecha en texto dd/MM/yyyy (query string del front).</param>
        public ValidateLastsDaysMonthsVM ValidateLastsDaysMonths(string valDate)
        {
            var result = new ValidateLastsDaysMonthsVM();
            OracleDataReader odr = null;

            try
            {
                var P_IS_LAST_DAY = new OracleParameter("P_IS_LAST_DAY", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_IS_PENULTIMATE_DAY = new OracleParameter("P_IS_PENULTIMATE_DAY", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_IS_SECOND_TO_LAST_DAY = new OracleParameter("P_IS_SECOND_TO_LAST_DAY", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_IS_PASSING_SECOND_TO_LAST_DAY = new OracleParameter("P_IS_PASSING_SECOND_TO_LAST_DAY", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_DATE", OracleDbType.Date, ParseLegacyDate(valDate), ParameterDirection.Input),
                    P_IS_LAST_DAY, P_IS_PENULTIMATE_DAY, P_IS_SECOND_TO_LAST_DAY, P_IS_PASSING_SECOND_TO_LAST_DAY
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VALIDATE_LASTS_DAYS_MONTHS", parameters);

                result.P_IS_LAST_DAY = Convert.ToInt32(P_IS_LAST_DAY.Value.ToString());
                result.P_IS_PENULTIMATE_DAY = Convert.ToInt32(P_IS_PENULTIMATE_DAY.Value.ToString());
                result.P_IS_SECOND_TO_LAST_DAY = Convert.ToInt32(P_IS_SECOND_TO_LAST_DAY.Value.ToString());
                result.P_IS_PASSING_SECOND_TO_LAST_DAY = Convert.ToInt32(P_IS_PASSING_SECOND_TO_LAST_DAY.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_IS_LAST_DAY = 2;
                result.P_IS_PENULTIMATE_DAY = 2;
                result.P_IS_SECOND_TO_LAST_DAY = 2;
                result.P_IS_PASSING_SECOND_TO_LAST_DAY = 2;
                LogControl.save("ValidateLastsDaysMonths", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>Fin de vigencia calculado para la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.GET_EXPIR_DATE_POL.</summary>
        public ExpirDateVM GetExpirDate(ExpirDateBM request)
        {
            var result = new ExpirDateVM();
            OracleDataReader odr = null;

            try
            {
                var P_EXPIR_DATE_FORMATTED = new OracleParameter("P_EXPIR_DATE_FORMATTED", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.Nid_cotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.Nidproc, ParameterDirection.Input),
                    P_EXPIR_DATE_FORMATTED
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_EXPIR_DATE_POL", parameters);
                result.P_EXPIR_DATE_FORMATTED = P_EXPIR_DATE_FORMATTED.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_EXPIR_DATE_FORMATTED = "";
                LogControl.save("GetExpirDate", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>
        /// Valida la fecha de abono del fondo. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDAR_FECHA_ABONO (P_RESULTADO 1 = válida).
        /// </summary>
        public ValidateFundDateVM ValidateFundDate(ValidateFundDateBM data)
        {
            var response = new ValidateFundDateVM();
            OracleDataReader odr = null;

            try
            {
                var P_RESULTADO = new OracleParameter("P_RESULTADO", OracleDbType.Int32, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_FECHA_ABONO", OracleDbType.Date, data.P_FECHA_ABONO, ParameterDirection.Input),
                    P_RESULTADO
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VALIDAR_FECHA_ABONO", parameters);

                response.P_NCODE = 0;
                response.IS_VALID = Convert.ToInt32(P_RESULTADO.Value.ToString()) == 1;
                response.P_SMESSAGE = response.IS_VALID ? "Fecha de abono válida." : "Fecha de abono inválida.";
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("ValidateFundDate", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Actualiza la fecha de abono de la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.UPD_DATE_FUND_QUOTATION.
        /// La validación previa de la fecha la hace el CORE.
        /// </summary>
        public QuotationResponseVM UpdDateFundQuotation(QuotationCabBM request)
        {
            var result = new QuotationResponseVM();
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.NumeroCotizacion, ParameterDirection.Input),
                    new OracleParameter("P_DDATE_FUND", OracleDbType.Varchar2,
                        ParseLegacyDate(request.P_DDATE_FUND).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture), ParameterDirection.Input),
                    P_NCODE, P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".UPD_DATE_FUND_QUOTATION", parameters);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SMENSAJE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_SMENSAJE = ex.ToString();
                LogControl.save("UpdDateFundQuotation", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        // =====================================================================
        // Catálogos de la pantalla de cotización
        // =====================================================================

        /// <summary>
        /// Relaciones del beneficiario con el asegurado (combo). SP PKG_PD_PROSPECTS.SP_GET_RELATION_BENEFECIARIES.
        /// Si falla devuelve la lista vacía (paridad).
        /// </summary>
        public List<RelationBenefeciariesVM> GetRelationBenefeciaries()
        {
            var response = new List<RelationBenefeciariesVM>();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_Prospect + ".SP_GET_RELATION_BENEFECIARIES", parameters);
                while (odr.Read())
                {
                    response.Add(new RelationBenefeciariesVM
                    {
                        COD_ELEMENTO = GetString(odr, "COD_ELEMENTO"),
                        GLS_ELEMENTO = GetString(odr, "GLS_ELEMENTO"),
                    });
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetRelationBenefeciaries", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Opciones del cuestionario de perfilamiento (scoring): pregunta, opción y valor.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_SCORING_OPTIONS. Si falla devuelve lista vacía (paridad).</remarks>
        public List<PefilamietoItemVM> GetScoringOptions()
        {
            var response = new List<PefilamietoItemVM>();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_SCORING_OPTIONS", parameters);
                while (odr.Read())
                {
                    response.Add(new PefilamietoItemVM
                    {
                        P_NQUESTION = GetInt(odr, "NQUESTION"),
                        P_NOPTION = GetString(odr, "NOPTION"),
                        P_NVALUE = GetInt(odr, "NVALUE"),
                    });
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetScoringOptions", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Indica si la validación de calidad de datos está activa para el ramo (1 = activa).
        /// SP PKG_PD_TRAMA_CTL_PD.VAL_DATA_QUALITY. Si falla devuelve 0 (paridad).
        /// </summary>
        /// <remarks>El legado abría su propia conexión a cnxStringOracleTIMEP (= VISUALTIME7); aquí va por la conexión de VIGP.</remarks>
        public int ValidateDataQuality(string nbranch)
        {
            try
            {
                int.TryParse(nbranch, out int branchId);
                var paramActive = new OracleParameter("P_NACTIVE", OracleDbType.Int32, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, branchId, ParameterDirection.Input),
                    paramActive
                };

                ExecuteVigp(ProcedureName.pkg_trama_CTL + ".VAL_DATA_QUALITY", parameters, enuTypeExecute.ExecuteNonQuery);
                int.TryParse(paramActive.Value?.ToString(), out int nactive);
                return nactive;
            }
            catch (Exception ex)
            {
                LogControl.save("validateDataQualityAsync", ex.Message, "3");
                return 0;
            }
        }

        // =====================================================================
        // Helpers
        // =====================================================================

        /// <summary>
        /// Consultas de cotizaciones por cliente: entrada P_SCLIENT, salida C_TABLE.
        /// Si falla devuelve la lista vacía sin registrar en el log (paridad con el legado).
        /// </summary>
        private List<QuotationVM> ReadQuotationsByClient(string spName, string sclient, Func<OracleDataReader, QuotationVM> map)
        {
            var response = new List<QuotationVM>();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, sclient, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + "." + spName, parameters);
                while (odr.Read())
                {
                    response.Add(map(odr));
                }
            }
            catch (Exception)
            {
                response = new List<QuotationVM>();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }
    }
}
