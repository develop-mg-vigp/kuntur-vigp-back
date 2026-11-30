using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WSPlataforma.DA.PrintPolicyPDF;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;
using WSPlataforma.Entities.CalidadDatosModel.ViewModel;
using WSPlataforma.Entities.Cliente360.BindingModel;
using WSPlataforma.Entities.Graphql;
using WSPlataforma.Entities.HistoryCreditServiceModel.BindingModel;
using WSPlataforma.Entities.HistoryCreditServiceModel.ViewModel;
using WSPlataforma.Entities.PerfilamientoModel.BindingModel;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.PolicyModel.BindingModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel.QuotationModification;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.ViewModel;
using WSPlataforma.Entities.TramaCTLModel;
using WSPlataforma.Entities.TransactModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class QuotationDA : ConnectionBase
    {
        private WebServiceUtil WebServiceUtil = new WebServiceUtil();
        private SharedMethods sharedMethods = new SharedMethods();
        private TransactDA transactDA = new TransactDA();

        public QuotationResponseVM ApproveQuotation(QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION";
            var tipo_factRmv = request.P_FACT_ACUMULADA == 1 ? 1 : request.P_FACT_MIXTA == 2 ? 2 : 0;
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ESTADO", OracleDbType.Int32, request.P_ESTADO != null ? request.P_ESTADO : 2, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, request.P_SCOMMENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STRANSAC", OracleDbType.Varchar2, request.TrxCode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, Convert.ToDateTime(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, request.P_DEXPIRDAT != null ? Convert.ToDateTime(request.P_DEXPIRDAT) : Convert.ToDateTime(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, request.P_NTIP_RENOV == 0 ? null : request.P_NTIP_RENOV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, request.P_DEXPIRDAT_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.P_NPAYFREQ == 0 ? null : request.P_NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.P_SRUTA, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NIDPLAN", OracleDbType.Int32, request.planId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC_TARIFARIO", OracleDbType.Int32, request.P_NMODULEC_TARIFARIO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SDESCRIPT_TARIFARIO", OracleDbType.Varchar2, request.P_SDESCRIPT_TARIFARIO, ParameterDirection.Input));
                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 6000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                // mejoras CIIU VL 
                parameter.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, request.P_SCOD_ACTIVITY_TEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_CIUU", OracleDbType.Varchar2, request.P_SCOD_CIUU, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFLAG_UPD", OracleDbType.Int32, request.P_NFLAG_UPD, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_COMMISSION", OracleDbType.Int32, request.P_NTIP_NCOMISSION, ParameterDirection.Input)); // COMISIONES VL JTV 26042023
                parameter.Add(new OracleParameter("P_NSCOPE", OracleDbType.Int32, request.P_NSCOPE, ParameterDirection.Input)); //AVS - RENTAS
                parameter.Add(new OracleParameter("P_NTEMPORALITY", OracleDbType.Int32, request.P_NTEMPORALITY, ParameterDirection.Input)); //AVS - RENTAS
                parameter.Add(new OracleParameter("P_NFACTURA_ANTICIPADA", OracleDbType.Int32, request.P_NFACTURA_ANTICIPADA, ParameterDirection.Input)); // JDD - NO RENTAS
                parameter.Add(new OracleParameter("P_SFLAG_SIN_TRAMA", OracleDbType.Int32, request.P_SFLAG_SIN_TRAMA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMERCIALNAME", OracleDbType.Varchar2, request.P_SCUSTOM_NAME, ParameterDirection.Input)); //RQ2024-180
                parameter.Add(new OracleParameter("P_NFLAG_DOC", OracleDbType.Varchar2, request.P_NFLAG_DOC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLIZA_MATRIZ", OracleDbType.Varchar2, request.P_NPOLIZA_MATRIZ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input)); //SCTR-1199
                parameter.Add(new OracleParameter("P_TIPO_FACT", OracleDbType.Varchar2, tipo_factRmv, ParameterDirection.Input)); //--FIX-RMV-AVS

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("ApproveQuotation", ex.ToString(), "3");
            }

            return result;
        }

        public GenericResponseVM NullQuotationCIP(QuotationCabBM request)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            GenericResponseVM resultPackage = new GenericResponseVM();
            List<QuotationResponseVM> list = new List<QuotationResponseVM>();
            string storedProcedureName = ProcedureName.pkg_pv_otros_procesos + ".SP_ANULA_CIP";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SOPERATIONNUMBER", OracleDbType.Int32, request.NumeroOperacion, ParameterDirection.Input));
                //OUTPUT
                var P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                parameter.Add(P_COD_ERR);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                parameter.Add(P_MESSAGE);

                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.ErrorCode = Convert.ToInt32(P_COD_ERR.Value.ToString()); //int.Parse(P_COD_ERR.ToString());
                resultPackage.MessageError = P_MESSAGE.Value.ToString();

                resultPackage.StatusCode = 0;
                resultPackage.GenericResponse = list;

            }
            catch (Exception ex)
            {
                resultPackage.MessageError = ex.ToString();
                LogControl.save("NullQuotationCIP", ex.ToString(), "3");
                //return resultPackage;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public SalidaInfoAuthBaseVM GetInfoQuotationAuth(InfoAuthBM infoAuth)
        {
            SalidaInfoAuthBaseVM response = new SalidaInfoAuthBaseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.sp_DetalleMontos;
            OracleDataReader dr = null;

            try
            {
                List<CategoryRateBM> listCategoryRate = new List<CategoryRateBM>();
                foreach (var item1 in infoAuth.AuthorizedList)
                {
                    listCategoryRate.Add(new CategoryRateBM() { NMODULEC = item1.CategoryCode, SDESCRIPT = item1.CategoryAuthorized, P_NTASA_AUT = item1.RateAuthorized });
                }
                foreach (var item2 in infoAuth.ProposalList)
                {
                    listCategoryRate.Add(new CategoryRateBM() { NMODULEC = item2.CategoryCode, SDESCRIPT = item2.CategoryProposal, P_NTASA_PR = item2.RateProposal });
                }
                string json = JsonHelper.Serialize(listCategoryRate).ToString();
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, infoAuth.QuotationNumber, ParameterDirection.Input));
                /*parameter.Add(new OracleParameter("P_NTASA_AUT_EMP", OracleDbType.Double, infoAuth.RateAuthorizedEmp, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_AUT_OBR", OracleDbType.Double, infoAuth.RateAuthorizedObr, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_AUT_OAR", OracleDbType.Double, infoAuth.RateAuthorizedOar, ParameterDirection.Input));*/
                parameter.Add(new OracleParameter("P_NCOMISION_AUT", OracleDbType.Double, infoAuth.AuthorizedCommission, ParameterDirection.Input));
                /*parameter.Add(new OracleParameter("P_NTASA_PR_EMP", OracleDbType.Double, infoAuth.RateProposedEmp, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_PR_OBR", OracleDbType.Double, infoAuth.RateProposedObr, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_PR_OAR", OracleDbType.Double, infoAuth.RateProposedOar, ParameterDirection.Input));*/
                parameter.Add(new OracleParameter("P_NCOMISION_PR", OracleDbType.Double, infoAuth.ProposedCommission, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_JTASAS", OracleDbType.Varchar2, json, ParameterDirection.Input));

                //OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                string[] arrayCursor = { "C_CATEGORIA", "C_COMISSION_PR_AUT", "C_CALCULADA", "C_CALCULADA_DET", "C_PROPUESTA", "C_PROPUESTA_DET", "C_AUTORIZADA", "C_AUTORIZADA_DET" };

                OracleParameter C_CATEGORIA = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_COMISSION_PR_AUT = new OracleParameter(arrayCursor[1], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_CALCULADA = new OracleParameter(arrayCursor[2], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_CALCULADA_DET = new OracleParameter(arrayCursor[3], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_PROPUESTA = new OracleParameter(arrayCursor[4], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_PROPUESTA_DET = new OracleParameter(arrayCursor[5], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_AUTORIZADA = new OracleParameter(arrayCursor[6], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_AUTORIZADA_DET = new OracleParameter(arrayCursor[7], OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(C_CATEGORIA);
                parameter.Add(C_COMISSION_PR_AUT);
                parameter.Add(C_CALCULADA);
                parameter.Add(C_CALCULADA_DET);
                parameter.Add(C_PROPUESTA);
                parameter.Add(C_PROPUESTA_DET);
                parameter.Add(C_AUTORIZADA);
                parameter.Add(C_AUTORIZADA_DET);

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVTCursores(storeprocedure, arrayCursor, parameter);

                //if (dr.HasRows)
                //{
                while (dr.Read())
                {
                    CategoryQuotationVM item = new CategoryQuotationVM();
                    item.SCATEGORIA = dr["CATEGORIA"] == DBNull.Value ? "" : dr["CATEGORIA"].ToString();
                    item.SRANGO_EDAD = dr["SRANGO_EDAD"] == DBNull.Value ? "" : dr["SRANGO_EDAD"].ToString(); // GCAA 22112023
                    item.NCOUNT = dr["TOTAL_TRABAJADORES"] == DBNull.Value ? 0 : int.Parse(dr["TOTAL_TRABAJADORES"].ToString());
                    item.NTOTAL_PLANILLA = dr["MONTO_PLANILLA"] == DBNull.Value ? 0.0 : double.Parse(dr["MONTO_PLANILLA"].ToString());
                    response.CategoryList.Add(item);
                }
                dr.NextResult();

                while (dr.Read())
                {
                    CommisionQuotationVM item = new CommisionQuotationVM();
                    item.MinPremium = dr["PRIMA_MINIMA_ANUAL"] == DBNull.Value ? 0 : double.Parse(dr["PRIMA_MINIMA_ANUAL"].ToString());
                    item.Commission = dr["COMISION"] == DBNull.Value ? "" : dr["COMISION"].ToString();
                    item.Plan = dr["PLAN"] == DBNull.Value ? "" : dr["PLAN"].ToString();
                    item.CommissionProposed = dr["COMISION_PROPUESTA"] == DBNull.Value ? "" : dr["COMISION_PROPUESTA"].ToString();
                    item.CommissionAuthorized = dr["COMISION_AUTORIZADA"] == DBNull.Value ? "" : dr["COMISION_AUTORIZADA"].ToString();
                    response.CommissionList.Add(item);
                }

                dr.NextResult();

                while (dr.Read()) // PRIMA MENSUAL
                {
                    CalculateQuotationVM item = new CalculateQuotationVM();
                    item.CategoryCalculate = dr["CATEGORIA"] == DBNull.Value ? "" : dr["CATEGORIA"].ToString();
                    item.SRANGO_EDAD = dr["SRANGO_EDAD"] == DBNull.Value ? "" : dr["SRANGO_EDAD"].ToString();// GCAA 22112023
                    item.RateCalculate = dr["NTASA_CALCULADA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA_CALCULADA"].ToString());
                    item.PremiumCalculate = dr["NPREMIUM_CALCULADA"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUM_CALCULADA"].ToString());
                    response.CalculateList.Add(item);
                }

                dr.NextResult();

                while (dr.Read())
                {
                    CalculateDetaillQuotationVM item = new CalculateDetaillQuotationVM();
                    item.DescriptionCalculate = dr["SDESCRIPCION"] == DBNull.Value ? "" : dr["SDESCRIPCION"].ToString();
                    item.AmountCalculate = dr["NMONTO_CALCULADA"] == DBNull.Value ? 0.0 : double.Parse(dr["NMONTO_CALCULADA"].ToString());
                    response.CalculateDetailList.Add(item);
                }

                dr.NextResult();

                while (dr.Read()) // PRIMA PROPUESTA
                {
                    ProposalQuotationVM item = new ProposalQuotationVM();
                    item.CategoryProposal = dr["CATEGORIA"] == DBNull.Value ? "" : dr["CATEGORIA"].ToString();
                    item.SRANGO_EDAD = dr["SRANGO_EDAD"] == DBNull.Value ? "" : dr["SRANGO_EDAD"].ToString();// GCAA 22112023
                    item.RateProposal = dr["NTASA_PROPUESTA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA_PROPUESTA"].ToString());
                    item.PremiumProposal = dr["NPREMIUM_PROPUESTA"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUM_PROPUESTA"].ToString());
                    item.CategoryCode = dr["NMODULEC"] == DBNull.Value ? 0 : int.Parse(dr["NMODULEC"].ToString());
                    response.ProposalList.Add(item);
                }

                dr.NextResult();

                while (dr.Read())
                {
                    ProposalDetailQuotationVM item = new ProposalDetailQuotationVM();
                    item.DescriptionProposal = dr["SDESCRIPCION"] == DBNull.Value ? "" : dr["SDESCRIPCION"].ToString();
                    item.AmountProposal = dr["NMONTO_CALCULADA"] == DBNull.Value ? 0.0 : double.Parse(dr["NMONTO_CALCULADA"].ToString());
                    response.ProposalDetailList.Add(item);
                }

                dr.NextResult();

                while (dr.Read()) // PRIMA AUTORIZADA
                {
                    AuthorizedQuotationVM item = new AuthorizedQuotationVM();
                    item.CategoryAuthorized = dr["CATEGORIA"] == DBNull.Value ? "" : dr["CATEGORIA"].ToString();
                    item.SRANGO_EDAD = dr["SRANGO_EDAD"] == DBNull.Value ? "" : dr["SRANGO_EDAD"].ToString();
                    item.RateAuthorized = dr["NTASA_AUTORIZADA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA_AUTORIZADA"].ToString());
                    item.PremiumAuthorized = dr["NPREMIUM_AUTORIZADA"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUM_AUTORIZADA"].ToString());
                    item.CategoryCode = dr["NMODULEC"] == DBNull.Value ? 0 : int.Parse(dr["NMODULEC"].ToString());
                    response.AuthorizedList.Add(item);
                }

                dr.NextResult();

                while (dr.Read())
                {
                    AuthorizedDetailQuotationVM item = new AuthorizedDetailQuotationVM();
                    item.DescriptionAuthorized = dr["SDESCRIPCION"] == DBNull.Value ? "" : dr["SDESCRIPCION"].ToString();
                    item.AmountAuthorized = dr["NMONTO_CALCULADA"] == DBNull.Value ? 0.0 : double.Parse(dr["NMONTO_CALCULADA"].ToString());
                    response.AuthorizedDetailList.Add(item);
                }
                //}

                ELog.CloseConnection(dr);
            }
            catch (Exception ex)
            {
                LogControl.save("GetInfoQuotationAuth", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return response;
        }

        public List<coberturasDetail> getCoverEcommerce(ValidaTramaEcommerce data, int cod_plan)
        {
            var response = new List<coberturasDetail>();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_GetCoverEC;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.cod_ramo, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.cod_producto, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NCURRENCY", OracleDbType.Int32, data.cod_moneda, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, cod_plan, ParameterDirection.Input));

                        cmd.Parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                var item = new coberturasDetail();
                                item.num = dr["NUM_COVER"] == DBNull.Value ? 0 : Convert.ToInt32(dr["NUM_COVER"].ToString());
                                item.cod_cobertura = dr["COD_COVER"] == DBNull.Value ? 0 : Convert.ToInt32(dr["COD_COVER"].ToString());
                                item.des_cobertura = dr["DES_COVER"] == DBNull.Value ? "" : dr["DES_COVER"].ToString();
                                item.obligatorio = dr["FLAG"] == DBNull.Value ? false : String.IsNullOrEmpty(dr["FLAG"].ToString()) ? false : dr["FLAG"].ToString() == "1" ? true : false;
                                response.Add(item);
                            }
                        }

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        LogControl.save("getCoverEcommerce", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return response;
        }


        public List<PlanVM> GetPlansList(PlanBM data)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<PlanVM> planList = new List<PlanVM>();
            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_LIST_PLAN";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, data.P_NTIP_RENOV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCURRENCY", OracleDbType.Int32, data.P_NCURRENCY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPLAN", OracleDbType.Int32, data.P_NIDPLAN, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        PlanVM item = new PlanVM();
                        item.NIDPLAN = odr["NIDPLAN"] == DBNull.Value ? string.Empty : odr["NIDPLAN"].ToString();
                        item.SDESCRIPT = odr["SDESCRIPT"] == DBNull.Value ? string.Empty : odr["SDESCRIPT"].ToString();
                        item.NPREMIUMN = odr["NPREMIUMN"] == DBNull.Value ? string.Empty : odr["NPREMIUMN"].ToString();
                        item.NDE = odr["NDE"] == DBNull.Value ? string.Empty : odr["NDE"].ToString();
                        item.NIGV = odr["NIGV"] == DBNull.Value ? string.Empty : odr["NIGV"].ToString();
                        item.NPREMIUM = odr["NPREMIUM"] == DBNull.Value ? string.Empty : odr["NPREMIUM"].ToString();
                        item.NCOMMI_RATE = odr["NCOMMI_RATE"] == DBNull.Value ? string.Empty : odr["NCOMMI_RATE"].ToString();
                        planList.Add(item);
                    }
                }

            }
            catch (Exception ex)
            {
                LogControl.save("GetPlansList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return planList;
        }


        public QuotationResponseVM UpdateQuotationCab(QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_CAB_REC";

            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                // Vida Ley
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion == 0 ? null : request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, Convert.ToDateTime(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, request.P_DEXPIRDAT != null ? Convert.ToDateTime(request.P_DEXPIRDAT) : Convert.ToDateTime(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, request.P_NTIP_RENOV == 0 ? null : request.P_NTIP_RENOV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.P_NPAYFREQ == 0 ? null : request.P_NPAYFREQ, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NTIP_NCOMISSION", OracleDbType.Int32, request.P_NTIP_NCOMISSION == 0 ? null : request.P_NTIP_NCOMISSION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, request.P_SCOD_ACTIVITY_TEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_CIUU", OracleDbType.Varchar2, request.P_SCOD_CIUU, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE == 0 ? 0 : request.P_NUSERCODE, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, Convert.ToDateTime(request.P_DSTARTDATE_ASE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, Convert.ToDateTime(request.P_DEXPIRDAT_ASE), ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NREM_EXC", OracleDbType.Double, request.P_NREM_EXC, ParameterDirection.Input)); //rq Exc EH

                parameter.Add(new OracleParameter("P_NIDPLAN", OracleDbType.Double, request.planId, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;
                P_COD_ERR.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, request.P_SPOL_ESTADO == 1 ? "1" : new string[] { "IN", "RE", "DE", "EX" }.Contains(request.TrxCode ?? "") ? "1" : "0", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, request.P_SCOMMENT, ParameterDirection.Input)); //recotizacion
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.P_SRUTA, ParameterDirection.Input)); //recotizacion
                parameter.Add(new OracleParameter("P_NACT_MINA", OracleDbType.Int32, request.P_NACT_MINA, ParameterDirection.Input)); //recotizacion
                parameter.Add(new OracleParameter("P_SPOL_ESTADO", OracleDbType.Int32, request.P_SPOL_ESTADO, ParameterDirection.Input)); //  Tramite de estado VL


                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
            }

            return result;
        }

        public QuotationResponseVM UpdateReQuotation(InfoPropBM request)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".INSUPD_RECOT_INCL_VL";

            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;
            try
            {
                List<CategoryRateBM> listCategoryRate = new List<CategoryRateBM>();
                foreach (var item2 in request.ProposalList)
                {
                    listCategoryRate.Add(new CategoryRateBM() { NMODULEC = item2.CategoryCode, SDESCRIPT = item2.CategoryProposal, P_NTASA_PR = item2.RateProposal });
                }
                string json = JsonHelper.Serialize(listCategoryRate).ToString();
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.QuotationNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_JTASAS", OracleDbType.Varchar2, json, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Double, request.UserCode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, request.Message, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;
                P_COD_ERR.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, DataConnection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
            }
            finally
            {

                if (result.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }
                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(DataConnection);
            }
            return result;
        }

        public string GetProcessCode(int numeroCotizacion)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".REA_COD_PROCESO_VALIDA";
            string result = "0";
            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, numeroCotizacion, ParameterDirection.Input));
                OracleParameter P_NID_PROC = new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, result, ParameterDirection.Output);

                P_NID_PROC.Size = 100;

                parameters.Add(P_NID_PROC);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);
                result = P_NID_PROC.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("GetProcessCode", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public List<BandejaVM> GetBandejaList(BandejaBM bandejaBM)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<BandejaVM> BandejaList = new List<BandejaVM>();
            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_BANDEJA";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, bandejaBM.NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, bandejaBM.NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, bandejaBM.NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_DESDE", OracleDbType.Date, bandejaBM.DDESDE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_HASTA", OracleDbType.Date, bandejaBM.DHASTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Varchar2, bandejaBM.SSTATREGT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, bandejaBM.NUSERCODE, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        BandejaVM item = new BandejaVM();
                        item.NUM_COTIZACION = odr["NUM_COTIZACION"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NUM_COTIZACION"].ToString());
                        item.NOMBRE_PRODUCT = odr["NOMBRE_PRODUCT"] == DBNull.Value ? string.Empty : odr["NOMBRE_PRODUCT"].ToString();
                        item.ID_PRODUCTO = odr["ID_PRODUCTO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["ID_PRODUCTO"].ToString());
                        item.NOMBRE_CONTRATANTE = odr["NOMBRE_CONTRATANTE"] == DBNull.Value ? string.Empty : odr["NOMBRE_CONTRATANTE"].ToString();
                        item.CLIENT_BROKER = odr["CLIENT_BROKER"] == DBNull.Value ? string.Empty : odr["CLIENT_BROKER"].ToString();
                        item.PRIMA_MINIMA = odr["PRIMA_MINIMA"] == DBNull.Value ? 0 : double.Parse(odr["PRIMA_MINIMA"].ToString());
                        item.NOM_TOTAL_TRAB = odr["NOM_TOTAL_TRAB"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NOM_TOTAL_TRAB"].ToString());
                        item.PLANILLA = odr["PLANILLA"] == DBNull.Value ? 0 : double.Parse(odr["PLANILLA"].ToString());
                        item.TASA = odr["TASA"] == DBNull.Value ? "" : odr["TASA"].ToString();
                        item.COMISION = odr["COMISION"] == DBNull.Value ? 0 : double.Parse(odr["COMISION"].ToString());
                        item.DES_ESTADO = odr["DES_ESTADO"] == DBNull.Value ? string.Empty : odr["DES_ESTADO"].ToString();
                        item.FECHA_APROBACION = odr["FECHA_APROBACION"] == DBNull.Value ? "" : odr["FECHA_APROBACION"].ToString();
                        item.MODO = odr["MODO"] == DBNull.Value ? string.Empty : odr["MODO"].ToString();
                        item.POLIZA = odr["poliza"] == DBNull.Value ? 0 : Convert.ToInt64(odr["poliza"]);
                        item.STRANSAC = odr["stransac"] == DBNull.Value ? string.Empty : odr["stransac"].ToString();
                        item.NCLIENT_SEG = odr["NCLIENT_SEG"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCLIENT_SEG"]);
                        item.SCLIENT_SEG = odr["SCLIENT_SEG"] == DBNull.Value ? string.Empty : odr["SCLIENT_SEG"].ToString();
                        item.NTIEMPO_TOTAL_SLA = odr["NTIEMPO_TOTAL_SLA"] == DBNull.Value ? "" : odr["NTIEMPO_TOTAL_SLA"].ToString();
                        item.SDESCRIPT_SEG = odr["SDESCRIPT_SEG"] == DBNull.Value ? string.Empty : odr["SDESCRIPT_SEG"].ToString();
                        BandejaList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetBandejaList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return BandejaList;
        }

        public GenericResponseVM ChangeStatusVL(StatusChangeBM data, List<IFormFile> fileList, OracleTransaction externalTransaction)
        {
            GenericResponseVM resultPackage = new GenericResponseVM();
            resultPackage.ErrorMessageList = new List<string>();
            resultPackage.SuccessMessageList = new List<string>();
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            string folderPath = ELog.obtainConfig("pathCotizacion") + data.QuotationNumber + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
            try
            {
                using (var connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    var transaction = externalTransaction;

                    if (transaction == null) transaction = connection.BeginTransaction();

                    string storeActualizaRA = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_RIESGO_ALTO";   //Nombre de stored procedure para insertar "tasa autorizada"

                    DbCommand commandRA = connection.CreateCommand();
                    commandRA.CommandType = CommandType.StoredProcedure;
                    commandRA.CommandText = storeActualizaRA;
                    commandRA.Transaction = transaction;

                    commandRA.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.QuotationNumber, ParameterDirection.Input));

                    if (data.Flag == 1)
                        commandRA.Parameters.Add(new OracleParameter("P_ESTADO", OracleDbType.Int32, 0, ParameterDirection.Input));
                    else
                        commandRA.Parameters.Add(new OracleParameter("P_ESTADO", OracleDbType.Int32, data.Status, ParameterDirection.Input));

                    if (data.Reason != 0) commandRA.Parameters.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, data.Reason, ParameterDirection.Input));
                    else commandRA.Parameters.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, null, ParameterDirection.Input));

                    commandRA.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.User, ParameterDirection.Input));
                    commandRA.Parameters.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, data.Comment, ParameterDirection.Input));
                    commandRA.Parameters.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, folderPath, ParameterDirection.Input));

                    commandRA.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.Product, ParameterDirection.Input));
                    commandRA.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.Nbranch, ParameterDirection.Input));
                    commandRA.Parameters.Add(new OracleParameter("P_NFLAG", OracleDbType.Int32, data.Flag, ParameterDirection.Input));

                    commandRA.Parameters.Add(new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, 4000, null, ParameterDirection.Output));
                    commandRA.Parameters.Add(new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output));

                    commandRA.Parameters.Add(new OracleParameter("P_FLAGPAGO_CIP", OracleDbType.Int32, data.FlagCIP, ParameterDirection.Input));
                    commandRA.Parameters.Add(new OracleParameter("P_SCOMMENT2", OracleDbType.Varchar2, data.Comment2, ParameterDirection.Input));

                    commandRA.ExecuteNonQuerySafe();

                    if (Convert.ToInt32(commandRA.Parameters["P_COD_ESTADO"].Value.ToString()) != 0)
                    {
                        resultPackage.StatusCode = 1;
                        resultPackage.MessageList = new List<string>();
                        resultPackage.MessageList.Add(commandRA.Parameters["P_MENSAJE"].Value.ToString());
                        transaction.Rollback();
                        transaction.Dispose();
                        connection.Close();
                        connection.Dispose();
                        return resultPackage;
                    }
                    else
                    {

                    }

                    if (fileList != null && fileList.Count > 0)
                    {
                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in fileList)
                        {
                            string filePath = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + file.FileName;
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                    resultPackage.StatusCode = 0;

                    if (externalTransaction == null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        connection.Close();
                        connection.Dispose();
                    }

                    return resultPackage;
                }
            }
            catch (Exception ex)
            {
                LogControl.save("ChangeStatusVL", ex.ToString(), "3");
                resultPackage.StatusCode = 3;
                resultPackage.MessageError = ex.ToString();
                return resultPackage;
            }
        }

        private GenericResponseVM updateBroker(OracleTransaction transaction, OracleConnection connection, StatusChangeBM data)
        {
            var result = new GenericResponseVM();

            try
            {
                if (data != null)
                {
                    foreach (BrokerBM broker in data.brokerList)
                    {
                        foreach (BrokerProductBM product in broker.ProductList)
                        {
                            DbCommand subCommand = connection.CreateCommand();
                            subCommand.CommandType = CommandType.StoredProcedure;
                            subCommand.CommandText = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_COMER";
                            subCommand.Transaction = transaction;

                            subCommand.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.QuotationNumber, ParameterDirection.Input));
                            subCommand.Parameters.Add(new OracleParameter("P_CHANNEL", OracleDbType.Int32, broker.Id, ParameterDirection.Input));
                            subCommand.Parameters.Add(new OracleParameter("P_PRODUCT", OracleDbType.Int32, product.Product, ParameterDirection.Input));
                            subCommand.Parameters.Add(new OracleParameter("P_COMISION_AUT", OracleDbType.Double, product.AuthorizedCommission, ParameterDirection.Input));
                            subCommand.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.User, ParameterDirection.Input));

                            subCommand.Parameters.Add(new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output));
                            subCommand.Parameters.Add(new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, 4000, null, ParameterDirection.Output));

                            subCommand.ExecuteNonQuerySafe();

                            result.ErrorCode = Convert.ToInt32(subCommand.Parameters["P_COD_ESTADO"].Value.ToString());

                            if (result.ErrorCode != 0)
                            {
                                result.StatusCode = 3;
                                result.MessageError = subCommand.Parameters["P_MENSAJE"].Value.ToString();
                            }
                        }
                    }
                }
                else
                {
                    result.StatusCode = 3;
                    result.MessageError = "No se envió la informacion necesaria";
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 3;
                result.MessageError = ex.ToString();
            }

            return result;
        }

        public CreditHistoryVM GetConfigCreditHistory(ConsultVM consultVM)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".REA_POINTS_CLIENT";

            List<OracleParameter> parameter = new List<OracleParameter>();
            CreditHistoryVM result = new CreditHistoryVM();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, consultVM.sclient, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCORE_CLIENT", OracleDbType.Double, double.Parse(consultVM.score), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, consultVM.usercode, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_RISKTYPE = new OracleParameter("P_NTYPERISK", OracleDbType.Int32, result.nriskType, ParameterDirection.Output);
                OracleParameter P_SDESCRIPT = new OracleParameter("P_SDESCRIPT", OracleDbType.Varchar2, result.sdescript, ParameterDirection.Output);
                OracleParameter P_FLAG = new OracleParameter("P_NFLAG_CRE", OracleDbType.Int32, result.nflag, ParameterDirection.Output);

                P_RISKTYPE.Size = 9000;
                P_SDESCRIPT.Size = 9000;
                P_FLAG.Size = 2000;

                parameter.Add(P_RISKTYPE);
                parameter.Add(P_SDESCRIPT);
                parameter.Add(P_FLAG);

                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, consultVM.nbranch, ParameterDirection.Input)); //AVS - INTERCONEXION SABSA 02/11/2023

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);

                result.nriskType = int.TryParse(P_RISKTYPE.Value?.ToString(), out var risk) ? risk : 0;
                result.sdescript = P_SDESCRIPT.Value.ToString();
                result.nflag = int.TryParse(P_FLAG.Value?.ToString(), out var flag) ? flag : 0;
            }
            catch (Exception ex)
            {
                LogControl.save("GetConfigCreditHistory", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public QuotationResponseVM UpdateCodQuotation(int codigoCotizacion, string codigoProceso, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_NID";

            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, codigoCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, codigoProceso, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;
                P_COD_ERR.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
            }
            return result;
        }

        public QuotationResponseVM UpdateCodQuotationPD(string cotizacion, QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_NID_PD";

            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, request.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NACT_MINA", OracleDbType.Varchar2, request.P_NACT_MINA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, request.P_SCOD_ACTIVITY_TEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLIZA_MATRIZ", OracleDbType.Varchar2, request.P_NPOLIZA_MATRIZ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_SAL_PR", OracleDbType.Varchar2, request.P_NCOMISION_SAL_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PRODUCT", OracleDbType.Varchar2, request.P_NTYPE_PRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PROFILE", OracleDbType.Varchar2, request.P_NTYPE_PROFILE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPLAN", OracleDbType.Varchar2, request.planId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Varchar2, request.P_DSTARTDATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAPITAL_PRO", OracleDbType.Varchar2, request.P_NCAPITAL_PRO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFACTURA_ANTICIPADA", OracleDbType.Varchar2, request.P_NFACTURA_ANTICIPADA, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;
                P_COD_ERR.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
            }
            return result;
        }


        public SalidaTramaBaseVM readInfoTramaDetail(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM response)
        {
            if (response.P_COD_ERR == "0")
            {
                using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
                {
                    using (OracleCommand cmd = new OracleCommand())
                    {
                        try
                        {
                            OracleDataReader dr;

                            cmd.Connection = cn;
                            cmd.CommandText = ProcedureName.sp_DetalleMontosCot;
                            cmd.CommandType = CommandType.StoredProcedure;

                            string json = JsonHelper.Serialize(validaTramaBM.P_JTASAS).ToString();
                            cmd.Parameters.Add(new OracleParameter("P_FLAG_COT", OracleDbType.Varchar2, validaTramaBM.SFLAGCOT, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_COMMISSION", OracleDbType.Int32, validaTramaBM.NTYPE_COMMISSION, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTARIFA_COMMISSION", OracleDbType.Int32, validaTramaBM.NTARIFA_COMMISSION, ParameterDirection.Input)); //NTARIFA_COMMISSION
                            cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));

                            cmd.Parameters.Add(new OracleParameter("P_FLAG_PR", OracleDbType.Int32, validaTramaBM.P_FLAG_PR, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_COMISSION_PR", OracleDbType.Double, validaTramaBM.P_COMISSION_PR, ParameterDirection.Input));
                            /*parameter.Add(new OracleParameter("P_TASA_OB", OracleDbType.Double, validaTramaBM.P_TASA_OB, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_TASA_EM", OracleDbType.Double, validaTramaBM.P_TASA_EM, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_TASA_OAR", OracleDbType.Double, validaTramaBM.P_TASA_OAR, ParameterDirection.Input));*/
                            cmd.Parameters.Add(new OracleParameter("P_JTASAS", OracleDbType.Varchar2, json == "null" ? null : json, ParameterDirection.Input));
                            //cmd.Parameters.Add(new OracleParameter("P_JTASAS", OracleDbType.Varchar2,   null , ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, validaTramaBM.DEFFECDATE, ParameterDirection.Input));

                            cmd.Parameters.Add(new OracleParameter("C_AMOUNT_PRIMA", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(new OracleParameter("C_AMOUNT_DET_TOTAL", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

                            cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, validaTramaBM.P_NBRANCH, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, validaTramaBM.P_NPRODUCT, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_FLAG_RECOT", OracleDbType.Int32, validaTramaBM.SFLAGRECOT, ParameterDirection.Input)); //AVS - TARIFICACION VL


                            cn.Open();
                            dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                            if (dr.HasRows)
                            {
                                //string SCATE = "";
                                while (dr.Read())
                                {
                                    var item = new AmountPremiumQuotationVM();

                                    //GCAA
                                    item.SCATEGORIA = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                                    //item.SCATEGORIA_view = (dr["SCATEGORIA"].ToString() == SCATE) ? "" : dr["SCATEGORIA"].ToString();//GCAA 28/09/2023
                                    item.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();  //GCAA 28/09/2023
                                    item.NTASA = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                                    item.NPREMIUMN_MEN = dr["NPREMIUMN_MEN"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_MEN"].ToString());
                                    item.NPREMIUMN_BIM = dr["NPREMIUMN_BIM"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_BIM"].ToString());
                                    item.NPREMIUMN_TRI = dr["NPREMIUMN_TRI"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_TRI"].ToString());
                                    item.NPREMIUMN_SEM = dr["NPREMIUMN_SEM"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_SEM"].ToString());
                                    item.NPREMIUMN_ANU = dr["NPREMIUMN_ANU"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_ANU"].ToString());
                                    //SCATE = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                                    response.amountPremiumList.Add(item);
                                }

                                dr.NextResult();

                                while (dr.Read())
                                {
                                    var item = new AmountDetailTotalQuotationVM();
                                    item.SDESCRIPCION = dr["SDESCRIPCION"] == DBNull.Value ? "" : dr["SDESCRIPCION"].ToString();
                                    item.NAMOUNT_MEN = dr["NAMOUNT_MEN"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_MEN"].ToString());
                                    item.NAMOUNT_BIM = dr["NAMOUNT_BIM"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_BIM"].ToString());
                                    item.NAMOUNT_TRI = dr["NAMOUNT_TRI"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_TRI"].ToString());
                                    item.NAMOUNT_SEM = dr["NAMOUNT_SEM"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_SEM"].ToString());
                                    item.NAMOUNT_ANU = dr["NAMOUNT_ANU"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_ANU"].ToString());
                                    response.amountDetailTotalList.Add(item);
                                }
                            }

                            dr.Close();
                        }
                        catch (Exception ex)
                        {
                            response.P_COD_ERR = "1";
                            response.P_MESSAGE = ex.ToString();
                            LogControl.save("readInfoTramaDetail", ex.ToString(), "3");
                        }
                        finally
                        {
                            if (cn.State == ConnectionState.Open) cn.Close();
                        }
                    }
                }
            }

            LogControl.save("tramaVidaLey-juan", JsonHelper.Serialize(response), "2");
            return response;
        }

        public async Task<CalidadDatosResponseVM> GesCliente360(CalidadDatosRequestBM data, string asegurado)
        {
            var response = new CalidadDatosResponseVM();

            try
            {
                string urlServicio = String.Format(ELog.obtainConfig("cliente360"), ELog.obtainConfig("consultarCliente" + asegurado));
                var json = await WebServiceUtil.invocarServicio(JsonHelper.Serialize(data), urlServicio);
                response = JsonHelper.Deserialize<CalidadDatosResponseVM>(json);
            }
            catch (Exception ex)
            {
                LogControl.save("GesCliente360", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }

        public async Task<CalidadDatosResponseVM> GesCliente360(CalidadadDatosInsBM data)
        {
            var response = new CalidadDatosResponseVM();

            try
            {
                string urlServicio = String.Format(ELog.obtainConfig("cliente360"), ELog.obtainConfig("consultarCliente"));
                var json = await WebServiceUtil.invocarServicio(JsonHelper.Serialize(data), urlServicio);
                response = JsonHelper.Deserialize<CalidadDatosResponseVM>(json);
            }
            catch (Exception ex)
            {
                LogControl.save("GesCliente360", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }

        public QuotationResponseVM insertHistTrama(ValidaTramaBM trama, DbConnection connection = null, DbTransaction trx = null)// modificado para transaccion
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".INSUPD_COTIZA_HIS_TRAMA";

            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, trama.NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, trama.NTYPE_TRANSAC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, trama.NID_PROC, ParameterDirection.Input));

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_MESSAGE = String.Empty;
                    result.P_COD_ERR = 0;
                }
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("insertHistTrama", ex.ToString(), "3");
            }
            return result;
        }

        public SalidaTramaBaseVM readInfoTrama(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM response)
        {
            if (response.P_COD_ERR == "0")
            {
                using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
                {
                    using (OracleCommand cmd = new OracleCommand())
                    {
                        try
                        {
                            OracleDataReader dr;

                            cmd.Connection = cn;
                            cmd.CommandText = ProcedureName.sp_DetalleCotizacion;
                            cmd.CommandType = CommandType.StoredProcedure;

                            string json = JsonHelper.Serialize(validaTramaBM.P_JTASAS).ToString();
                            cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_COMMISSION", OracleDbType.Int32, validaTramaBM.NTYPE_COMMISSION, ParameterDirection.Input));

                            cmd.Parameters.Add(new OracleParameter("P_NTARIFA_COMMISSION", OracleDbType.Int32, validaTramaBM.NTARIFA_COMMISSION, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, validaTramaBM.NPAYFREQ, ParameterDirection.Input));

                            cmd.Parameters.Add(new OracleParameter("P_FLAG_PR", OracleDbType.Int32, validaTramaBM.P_FLAG_PR, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_COMISSION_PR", OracleDbType.Double, validaTramaBM.P_COMISSION_PR, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_JTASAS", OracleDbType.Varchar2, json == "null" ? null : json, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_FLAG_RECOT", OracleDbType.Int32, validaTramaBM.SFLAGRECOT, ParameterDirection.Input)); //AVS - TARIFICACION VL


                            cmd.Parameters.Add(new OracleParameter("C_CATEGORIA", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(new OracleParameter("C_TASA_X_PLAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(new OracleParameter("C_DET_PLAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

                            cn.Open();
                            dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                            if (dr.HasRows)
                            {
                                string SCATE = "";
                                while (dr.Read())
                                {
                                    var item = new CategoryQuotationVM();
                                    // GCAA
                                    item.SCATEGORIA = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                                    item.SCATEGORIA_view = (dr["SCATEGORIA"].ToString() == SCATE) ? "" : dr["SCATEGORIA"].ToString();//GCAA 28/09/2023
                                    item.NCOUNT = dr["NCOUNT"] == DBNull.Value ? 0 : int.Parse(dr["NCOUNT"].ToString());
                                    item.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();//GCAA 28/09/2023
                                    item.NTOTAL_PLANILLA = dr["NTOTAL_PLANILLA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTOTAL_PLANILLA"].ToString());
                                    item.NTASA = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                                    item.ProposalRate = dr["NTASA_PR"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA_PR"].ToString());
                                    item.ModuleCode = dr["NMODULEC"] == DBNull.Value ? 0 : int.Parse(dr["NMODULEC"].ToString());
                                    SCATE = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                                    response.categoryList.Add(item);
                                }

                                dr.NextResult();

                                while (dr.Read())
                                {
                                    var item = new RateXPlanQuotationVM();
                                    item.NTASA = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                                    response.rateByPlanList.Add(item);
                                }

                                dr.NextResult();

                                while (dr.Read())
                                {
                                    var item = new DetailPlanQuotationVM();
                                    item.PRIMA_MINIMA = dr["PRIMA_MINIMA"] == DBNull.Value ? 0.0 : double.Parse(dr["PRIMA_MINIMA"].ToString());
                                    item.DET_PLAN = dr["DET_PLAN"] == DBNull.Value ? "" : dr["DET_PLAN"].ToString();
                                    item.COD_PLAN = dr["COD_PLAN"] == DBNull.Value ? 0 : Convert.ToInt32(dr["COD_PLAN"].ToString());
                                    response.detailPlanList.Add(item);
                                }

                            }

                            ELog.CloseConnection(dr);
                        }
                        catch (Exception ex)
                        {
                            response.P_COD_ERR = "1";
                            response.P_MESSAGE = ex.ToString();
                            LogControl.save("readInfoTrama", ex.ToString(), "3");
                        }
                        finally
                        {
                            if (cn.State == ConnectionState.Open) cn.Close();
                        }
                    }
                }
            }

            LogControl.save("tramaVidaLey-juan", JsonHelper.Serialize(response), "2");

            return response;
        }

        public void ValidateTramaVL_ECOM(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true)
        {
            //SalidaErrorBaseVM response = new SalidaErrorBaseVM();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = variablePD ? ProcedureName.sp_ValidaTramaEcommerceVL : ProcedureName.sp_ValidaTramaEcommerceVL_Cliente360;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NTYPE_COMMISSION", OracleDbType.Int32, validaTramaBM.NTYPE_COMMISSION, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, validaTramaBM.NTIP_RENOV, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, validaTramaBM.NPAYFREQ, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, validaTramaBM.NUSERCODE, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, Convert.ToDateTime(validaTramaBM.DEFFECDATE), ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, validaTramaBM.P_NTECHNICAL, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NACT_MINA", OracleDbType.Int32, validaTramaBM.NFLAG_MINA, ParameterDirection.Input));

                        var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                        var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                        //var C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                        P_MESSAGE.Size = 4000;

                        cmd.Parameters.Add(P_COD_ERR);
                        cmd.Parameters.Add(P_MESSAGE);
                        //cmd.Parameters.Add(C_TABLE);
                        cmd.Parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                var item = new ErrorDataQuality();
                                item.SERROR_TYPE = "ERROR";
                                item.NID_REG = dr["REGISTRO"] == DBNull.Value ? "" : dr["REGISTRO"].ToString();
                                item.SERROR_MESSAGE = dr["DESCRIPCION"] == DBNull.Value ? "" : " " + dr["DESCRIPCION"].ToString() + "\r";
                                item.NERROR = dr["COD_ERROR"] == DBNull.Value ? 0 : int.Parse(dr["COD_ERROR"].ToString());

                                var indexError = errorList.insuredErrorList.FindIndex(x => x.NID_REG == item.NID_REG);

                                if (indexError != -1)
                                {
                                    errorList.insuredErrorList[indexError].SERROR_TYPE = item.SERROR_TYPE;
                                    errorList.insuredErrorList[indexError].SERROR_MESSAGE += item.SERROR_MESSAGE;
                                    errorList.insuredErrorList[indexError].NERROR += item.NERROR;
                                }
                                else
                                {
                                    errorList.insuredErrorList.Add(item);
                                }
                            }
                        }

                        errorList.P_NCOD_ERROR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                        errorList.P_SMESSAGE = P_MESSAGE.Value.ToString();

                        ELog.CloseConnection(dr);

                    }
                    catch (Exception ex)
                    {
                        errorList.P_NCOD_ERROR = 1;
                        errorList.P_SMESSAGE = ex.ToString();
                        LogControl.save("ValidateTramaVL_ECOM", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            //return response;
        }

        public SalidaErrorBaseVM UpdateClientHomolog(string nid_proc)
        {
            SalidaErrorBaseVM response = new SalidaErrorBaseVM();
            string storeprocedure = ProcedureName.pkg_val_tramas + ".SP_UPD_CLIENT_HOMOLOG_RENIEC";

            try
            {
                using (OracleConnection conn = new OracleConnection(
                    WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
                {
                    using (OracleCommand cmd = new OracleCommand(storeprocedure, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // INPUT
                        cmd.Parameters.Add("P_NID_PROC", OracleDbType.Varchar2).Value = nid_proc;

                        // OUTPUT
                        cmd.Parameters.Add("P_NCODE", OracleDbType.Int32).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("P_SMESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        var pCode = cmd.Parameters["P_NCODE"].Value;
                        var pMsg = cmd.Parameters["P_SMESSAGE"].Value;

                        // 🔥 manejo seguro
                        response.P_COD_ERR = int.TryParse(pCode?.ToString(), out int code) ? code : 0;
                        response.P_MESSAGE = pMsg?.ToString() ?? string.Empty;

                    }
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message;
                LogControl.save("UpdateClientHomolog", ex.ToString(), "3");
            }

            return response;
        }
        public async Task<SalidaErrorBaseVM> InsertTramaAsegurados(string nid_proc, int nbranch, string sistema, int nusercode, string dtable, int tipo, int estado)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidaErrorBaseVM response = new SalidaErrorBaseVM();
            string storeprocedure = ProcedureName.pkg_val_tramas + ".SP_INS_CAB";
            OracleDataReader dr = null;
            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, nid_proc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, nbranch, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SISTEMA", OracleDbType.Varchar2, sistema, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, nusercode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DTABLE", OracleDbType.Clob, dtable, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, tipo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ESTADO", OracleDbType.Int32, estado, ParameterDirection.Input));
                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);
                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("InsertTramaAsegurados", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return response;
        }

        public SalidaErrorBaseVM ObtenerValidacionTramaM(string nidproc, int nbranch, int nproduct)
        {
            var response = new SalidaErrorBaseVM { P_NVAL_TRAMA_MASIVA = 0, P_COD_ERR = 1 };
            OracleDataReader dr = null;

            try
            {
                var parameters = new List<DbParameter>
                {
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, nidproc, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, nbranch, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, nproduct, ParameterDirection.Input),
                    new OracleParameter("P_NVAL_TRAMA_MASIVA", OracleDbType.Int32, ParameterDirection.Output),
                    new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output),
                    new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output)
                };

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT($"{ProcedureName.pkg_val_tramas}.SP_OBT_IND_VAL_TRAMA_MASIVA", parameters);

                int.TryParse(parameters[3].Value?.ToString(), out int valTrama);
                int.TryParse(parameters[4].Value?.ToString(), out int codErr);

                response.P_NVAL_TRAMA_MASIVA = valTrama;
                response.P_COD_ERR = codErr;
                response.P_MESSAGE = parameters[5].Value?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                response.P_MESSAGE = ex.Message;
                LogControl.save("ObtenerValidacionTramaM", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return response;
        }

        public SalidaErrorBaseVM UpdateTramaAsegurados(string nid_proc)
        {
            SalidaErrorBaseVM response = new SalidaErrorBaseVM();
            string storeprocedure = ProcedureName.pkg_val_tramas + ".SP_UPD_CAB";

            try
            {
                //using (OracleConnection conn = new OracleConnection(cadenaConexion))
                using (OracleConnection conn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
                {
                    using (OracleCommand cmd = new OracleCommand(storeprocedure, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("P_NID_PROC", OracleDbType.Varchar2).Value = nid_proc;
                        cmd.Parameters.Add("P_NSTATREGT", OracleDbType.Int32).Value = 3;
                        cmd.Parameters.Add("P_INDICA_FIN", OracleDbType.Int32).Value = 0;
                        cmd.Parameters.Add("P_SERROR", OracleDbType.Varchar2).Value = "";

                        cmd.Parameters.Add("P_NCODE", OracleDbType.Int32).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("P_SMESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        var pCode = cmd.Parameters["P_NCODE"].Value;
                        var pMsg = cmd.Parameters["P_SMESSAGE"].Value;

                        /* response.P_COD_ERR = (pCode != DBNull.Value) ? Convert.ToInt32(pCode) : 0;
                         response.P_MESSAGE = pMsg?.ToString() ?? string.Empty;*/

                        response.P_COD_ERR = int.TryParse(pCode?.ToString(), out int code) ? code : 0;
                        response.P_MESSAGE = pMsg?.ToString() ?? string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message;
                LogControl.save("UpdateTramaAsegurados", ex.ToString(), "3");
            }

            return response;
        }

        public void ValidateTramaVL(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true, int validaTramaMasiva = 0)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = validaTramaBM.NTYPE_TRANSAC != "3" ? (variablePD ? (validaTramaMasiva == 1 ? ProcedureName.sp_ValidaTramaVL_Desactivado : ProcedureName.sp_ValidaTramaVL_Activo) : (ProcedureName.sp_ValidaTramaVL_Desactivado)) : ProcedureName.pkg_ValidadorGenPD + ".SP_VALIDA_TRAMA";
            var flagNoCC = storeprocedure == ProcedureName.sp_ValidaTramaVL_Activo ? 1 : 0;

            OracleDataReader dr = null;
            try
            {
                if (validaTramaBM.NTYPE_TRANSAC == "3") // INI EXC PRIMA COBRADA JTV 04042023
                {
                    parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, validaTramaBM.P_NBRANCH, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, validaTramaBM.P_NPRODUCT, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, validaTramaBM.P_NPOLICY, ParameterDirection.Input));
                } // FIN EXC PRIMA COBRADA JTV 04042023

                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));

                if (validaTramaBM.NTYPE_TRANSAC != "3")
                {
                    parameter.Add(new OracleParameter("P_NTYPE_COMMISSION", OracleDbType.Int32, validaTramaBM.NTYPE_COMMISSION, ParameterDirection.Input));
                }

                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, validaTramaBM.NTIP_RENOV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, validaTramaBM.NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, validaTramaBM.NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, Convert.ToDateTime(validaTramaBM.DEFFECDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));

                if (validaTramaBM.NTYPE_TRANSAC != "3")
                {
                    parameter.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, validaTramaBM.P_NTECHNICAL, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_FLAG_PR", OracleDbType.Int32, validaTramaBM.P_FLAG_PR, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_COMISSION_PR", OracleDbType.Double, validaTramaBM.P_COMISSION_PR, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TASA_OB", OracleDbType.Double, validaTramaBM.P_TASA_OB, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TASA_EM", OracleDbType.Double, validaTramaBM.P_TASA_EM, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NREM_EXC", OracleDbType.Double, validaTramaBM.P_NREM_EXC, ParameterDirection.Input)); //rq Exc EH  P_STIPO_VAL
                    parameter.Add(new OracleParameter("P_STIPO_VAL", OracleDbType.Varchar2, validaTramaMasiva, ParameterDirection.Input));
                }

                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_FLAG_EXC = new OracleParameter("P_FLAG_EXC", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;
                P_FLAG_EXC.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                if (validaTramaBM.NTYPE_TRANSAC != "3")
                {
                    parameter.Add(P_FLAG_EXC);
                }
                parameter.Add(C_TABLE);

                if (validaTramaBM.NTYPE_TRANSAC != "3" && (flagNoCC == 0 || (variablePD && validaTramaMasiva == 1)))
                {
                    OracleParameter C_TABLE_ASEG = new OracleParameter("C_TABLE_ASEG", OracleDbType.RefCursor, ParameterDirection.Output);
                    parameter.Add(C_TABLE_ASEG);
                }

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        var item = new ErrorDataQuality();
                        item.SERROR_TYPE = "ERROR";
                        item.NID_REG = dr["REGISTRO"] == DBNull.Value ? "" : dr["REGISTRO"].ToString();
                        item.SERROR_MESSAGE = dr["DESCRIPCION"] == DBNull.Value ? "" : dr["DESCRIPCION"].ToString().Trim();

                        var indexError = errorList.insuredErrorList.FindIndex(x => x.NID_REG == item.NID_REG);

                        if (indexError != -1)
                        {
                            var existingItem = errorList.insuredErrorList[indexError];

                            if (!existingItem.SERROR_TYPE.Contains(item.SERROR_TYPE))
                            {
                                existingItem.SERROR_TYPE = item.SERROR_TYPE;
                            }

                            //errorList.insuredErrorList[indexError].SERROR_MESSAGE += item.SERROR_MESSAGE;

                            var validacion = item.NID_REG == "2" && (item.SERROR_MESSAGE == "El apellido paterno no puede estar nulo o vacío\r" || item.SERROR_MESSAGE == "El nombre no puede estar nulo o vacío\r"); //No se valida lo que esta en PD_VAL_TRAMA_COT_VL

                            if (!validacion)
                            {
                                new PolicyDA().valMensajeError(existingItem, item);
                            }
                        }
                        else
                        {
                            errorList.insuredErrorList.Add(item);
                        }
                    }

                    if (validaTramaBM.NTYPE_TRANSAC != "3" && (flagNoCC == 0 || (variablePD && validaTramaMasiva == 1)))
                    {
                        dr.NextResult();

                        while (dr.Read())
                        {
                            var item_val = new ErrorDataQuality
                            {
                                NID_REG = dr["NID_REG"] == DBNull.Value ? "" : dr["NID_REG"].ToString().Trim(),
                                SERROR_TYPE = dr["SVAL"] == DBNull.Value ? "" : dr["SVAL"].ToString().Trim(),
                                SERROR_MESSAGE = dr["SERROR"] == DBNull.Value ? "" : dr["SERROR"].ToString().Trim(),
                                SLASTNAME_FIX = dr["SAPEPAT"] == DBNull.Value ? "" : dr["SAPEPAT"].ToString().Trim(),
                                SLASTNAME2_FIX = dr["SAPEMAT"] == DBNull.Value ? "" : dr["SAPEMAT"].ToString().Trim(),
                                SFIRSTNAME_FIX = dr["NOMBRE"] == DBNull.Value ? "" : dr["NOMBRE"].ToString().Trim(),
                                SSEXCLIEN_FIX = dr["SGENERO"] == DBNull.Value ? "" : dr["SGENERO"].ToString().Trim(),
                                DBIRTHDAT_FIX = dr["SFECHNAC"] == DBNull.Value ? "" : dr["SFECHNAC"].ToString().Trim(),
                                NID_PROC = dr["NID_PROC"] == DBNull.Value ? "" : dr["NID_PROC"].ToString().Trim()
                            };

                            new PolicyDA().valTramaAseg(item_val, ref errorList);
                        }
                    }
                }

                errorList.P_NCOD_ERROR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                errorList.P_SMESSAGE = P_MESSAGE.Value.ToString();

                if (validaTramaBM.NTYPE_TRANSAC != "3")
                {
                    errorList.P_FLAG_EXC = Convert.ToInt32(P_FLAG_EXC.Value.ToString());
                }

                ELog.CloseConnection(dr);
            }
            catch (Exception ex)
            {
                errorList.P_NCOD_ERROR = 1;
                errorList.P_SMESSAGE = ex.ToString();
                LogControl.save("ValidateTramaVL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            LogControl.save("tramaVidaLey-juan", JsonHelper.Serialize(errorList), "2");
        }

        public SalidaTramaBaseVM SaveUsingOracleBulkCopy(DataTable dt)
        {
            var result = new SalidaTramaBaseVM() { P_COD_ERR = "0" };
            var tblNameList = new string[] { ProcedureName.tbl_CargaPD_TMP, ProcedureName.tbl_CargaPD_Original };

            try
            {
                if (dt.Rows.Count > 0)
                {
                    foreach (var tblName in tblNameList)
                    {
                        if (result.P_COD_ERR == "0")
                        {
                            result = this.SaveUsingOracleBulkCopy(tblName, dt);
                        }
                    }

                    result = result.P_COD_ERR == "0" ? moveTablePD(dt.Rows[0]["NID_PROC"].ToString(), 0) : result; // Se traslada de temporal a la tabla correcta
                    result = result.P_COD_ERR == "0" ? moveTablePD(dt.Rows[0]["NID_PROC"].ToString(), 1) : result; // Se elimina data de la tabla temporal
                }
                else
                {
                    result.P_COD_ERR = "1";
                    result.P_MESSAGE = "La trama adjuntada tiene el formato incorrecto.";
                }

            }
            catch (Exception ex)
            {
                result.P_COD_ERR = "1";
                result.P_MESSAGE = ex.ToString();
                LogControl.save("SaveUsingOracleBulkCopy", ex.ToString(), "3");
            }

            LogControl.save("tramaVidaLey-juan", JsonHelper.Serialize(result), "2");

            return result;
        }

        public SalidaTramaBaseVM moveTablePD(string codProcess, int process)
        {
            var result = new SalidaTramaBaseVM() { P_COD_ERR = "0" };

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = process == 0 ? ProcedureName.sp_InsCargaSctr : ProcedureName.sp_DelCargaSctrTMP;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, codProcess, ParameterDirection.Input));

                        var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                        var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);

                        cmd.Parameters.Add(P_NCODE);
                        cmd.Parameters.Add(P_SMESSAGE);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        result.P_COD_ERR = P_NCODE.Value.ToString();
                        result.P_MESSAGE = P_SMESSAGE.Value.ToString();

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        result.P_COD_ERR = "1";
                        result.P_MESSAGE = ex.ToString();
                        LogControl.save("moveTablePD", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return result;
        }

        public GenericResponseVM GetQuotationList(QuotationSearchBM dataToSearch)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            GenericResponseVM resultPackage = new GenericResponseVM();
            List<QuotationVM> list = new List<QuotationVM>();
            OracleDataReader odr = null;

            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_COTIZA";
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, dataToSearch.QuotationNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, dataToSearch.ProductType, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_DESDE", OracleDbType.Date, dataToSearch.StartDate, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_HASTA", OracleDbType.Date, dataToSearch.EndDate, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Varchar2, dataToSearch.Status, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_TIPO_BUS_CONT", OracleDbType.Varchar2, dataToSearch.ContractorSearchMode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_DOC_CONT", OracleDbType.Varchar2, dataToSearch.ContractorDocumentType, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUM_DOC_CONT", OracleDbType.Varchar2, dataToSearch.ContractorDocumentNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RAZON_SOCIAL_CONT", OracleDbType.Varchar2, dataToSearch.ContractorLegalName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_PAT_CONT", OracleDbType.Varchar2, dataToSearch.ContractorPaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_MAT_CONT", OracleDbType.Varchar2, dataToSearch.ContractorMaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOMBRES_CONT", OracleDbType.Varchar2, dataToSearch.ContractorFirstName, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_TIPO_BUS_BR", OracleDbType.Varchar2, dataToSearch.BrokerSearchMode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_DOC_BR", OracleDbType.Varchar2, dataToSearch.BrokerDocumentType, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUM_DOC_BR", OracleDbType.Varchar2, dataToSearch.BrokerDocumentNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RAZON_SOCIAL_BR", OracleDbType.Varchar2, dataToSearch.BrokerLegalName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_PAT_BR", OracleDbType.Varchar2, dataToSearch.BrokerPaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_MAT_BR", OracleDbType.Varchar2, dataToSearch.BrokerMaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOMBRES_BR", OracleDbType.Varchar2, dataToSearch.BrokerFirstName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, dataToSearch.User, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NLIMITPERPAGE", OracleDbType.Int32, dataToSearch.LimitPerPage, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAGENUM", OracleDbType.Int32, dataToSearch.PageNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMPANY_LNK", OracleDbType.Int32, dataToSearch.CompanyLNK, ParameterDirection.Input)); // JDD
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, dataToSearch.Nbranch, ParameterDirection.Input)); // JDD
                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);
                OracleParameter totalRowNumber = new OracleParameter("P_NTOTALROWS", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                parameter.Add(totalRowNumber);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    QuotationVM item = new QuotationVM();
                    item.ProductId = odr["ID_PRODUCTO"] == DBNull.Value ? "" : odr["ID_PRODUCTO"].ToString();
                    item.ProductName = odr["NOMBRE_PRODUCT"] == DBNull.Value ? "" : odr["NOMBRE_PRODUCT"].ToString();
                    item.QuotationNumber = odr["NUM_COTIZACION"] == DBNull.Value ? "" : odr["NUM_COTIZACION"].ToString();
                    item.ContractorFullName = odr["NOMBRE_CONTRATANTE"] == DBNull.Value ? "" : odr["NOMBRE_CONTRATANTE"].ToString();
                    item.MinimalPremium = odr["PRIMA_MINIMA"] == DBNull.Value ? "" : odr["PRIMA_MINIMA"].ToString();
                    item.WorkersCount = odr["NOM_TOTAL_TRAB"] == DBNull.Value ? "" : odr["NOM_TOTAL_TRAB"].ToString();
                    item.Payroll = odr["PLANILLA"] == DBNull.Value ? "" : odr["PLANILLA"].ToString();
                    item.Rate = odr["TASA"] == DBNull.Value ? "" : odr["TASA"].ToString();
                    item.BrokerFullName = odr["CLIENT_BROKER"] == DBNull.Value ? "" : odr["CLIENT_BROKER"].ToString();
                    item.Bounty = odr["COMISION"] == DBNull.Value ? "" : odr["COMISION"].ToString();
                    item.Creator = odr["CREADOR"] == DBNull.Value ? "" : odr["CREADOR"].ToString();
                    item.ruta = odr["RUTA_COT"] == DBNull.Value ? "" : odr["RUTA_COT"].ToString();
                    item.PerfilCreator = odr["PERFIL_CREADOR"] == DBNull.Value ? "" : odr["PERFIL_CREADOR"].ToString();
                    item.PolicyNumber = odr["POLIZA"] == DBNull.Value ? "" : odr["POLIZA"].ToString();
                    item.ID_ESTADO = odr["ID_ESTADO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["ID_ESTADO"]);
                    item.Status = odr["DES_ESTADO"] == DBNull.Value ? "" : odr["DES_ESTADO"].ToString();
                    item.ApprovalDate = odr["FECHA_APROBACION"] != null && odr["FECHA_APROBACION"].ToString().Trim() != "" ? Convert.ToDateTime(odr["FECHA_APROBACION"].ToString()) : (DateTime?)null;
                    item.LINEA = odr["LINEA"] == DBNull.Value ? 0 : Convert.ToInt32(odr["LINEA"]);
                    item.Mode = odr["MODO"] == DBNull.Value ? "" : odr["MODO"].ToString();
                    item.TramiteProcess = odr["TRAMITE_PROCESS"] == DBNull.Value ? 0 : Convert.ToInt32(odr["TRAMITE_PROCESS"].ToString()); // tramite ehh
                    item.TypeTransac = odr["STRANSAC"] == DBNull.Value ? "" : odr["STRANSAC"].ToString();
                    item.NCOMPANY_LNK = odr["NCOMPANY_LNK"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCOMPANY_LNK"]);
                    item.SDES_COMPANY_LNK = odr["SDES_COMPANY_LNK"] == DBNull.Value ? "" : odr["SDES_COMPANY_LNK"].ToString();
                    item.SCOTIZA_LNK = odr["SCOTIZA_LNK"] == DBNull.Value ? "" : odr["SCOTIZA_LNK"].ToString();
                    item.codPlan = odr["NIDPLAN"] == DBNull.Value ? "" : odr["NIDPLAN"].ToString(); // Covid
                    item.desPlan = odr["SDES_PLAN"] == DBNull.Value ? "" : odr["SDES_PLAN"].ToString(); // Covid
                    item.Rutas_archivo = !String.IsNullOrEmpty(odr["RUTA_COT"].ToString()) ? sharedMethods.GetFilePathList(odr["RUTA_COT"].ToString()) : new List<string>();
                    item.PRIMA_TOTAL = odr["PRIMA_TOTAL"] == DBNull.Value ? 0 : Convert.ToDouble(odr["PRIMA_TOTAL"]);
                    item.NCLIENT_SEG = odr["NCLIENT_SEG"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCLIENT_SEG"]);
                    item.SCLIENT_SEG = odr["SCLIENT_SEG"] == DBNull.Value ? string.Empty : odr["SCLIENT_SEG"].ToString();
                    item.SDESCRIPT_SEG = odr["SDESCRIPT_SEG"] == DBNull.Value ? string.Empty : odr["SDESCRIPT_SEG"].ToString();
                    item.NTIEMPO_TOTAL_SLA = odr["NTIEMPO_TOTAL_SLA"] == DBNull.Value ? "" : odr["NTIEMPO_TOTAL_SLA"].ToString();
                    item.NFLAG_EXTERNO = odr["NFLAG_EXTERNO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NFLAG_EXTERNO"]);
                    item.SCIP_ID = odr["SCIP_ID"] == DBNull.Value ? string.Empty : odr["SCIP_ID"].ToString(); // JRIOS 
                    item.NCIP_STATUS = odr["NCIP_STATUS"] == DBNull.Value ? string.Empty : odr["NCIP_STATUS"].ToString(); // JRIOS 
                    item.NCOT_MIXTA = odr["NCOT_MIXTA"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCOT_MIXTA"]);
                    item.NCIP_STATUS_PEN = odr["NCIP_STATUS_PEN"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCIP_STATUS_PEN"]);
                    item.SCIP_NUMBER_PEN = odr["SCIP_NUMBER_PEN"] == DBNull.Value ? 0 : Convert.ToInt64(odr["SCIP_NUMBER_PEN"]);
                    item.NCIP_STATUS_EPS = odr["NCIP_STATUS_EPS"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCIP_STATUS_EPS"]);
                    item.SCIP_NUMBER_EPS = odr["SCIP_NUMBER_EPS"] == DBNull.Value ? 0 : Convert.ToInt64(odr["SCIP_NUMBER_EPS"]);
                    item.TIP_PAGO = odr["TIP_PAGO"] == DBNull.Value ? string.Empty : odr["TIP_PAGO"].ToString(); // AVS - KUSHKI
                    item.COD_TIPO = odr["COD_TIPO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["COD_TIPO"]); // AVS - KUSHKI
                    item.NPOLICY = odr["NPOLICY"] == DBNull.Value ? string.Empty : odr["NPOLICY"].ToString();
                    item.NID_PROC = odr["NID_PROC"] == DBNull.Value ? string.Empty : odr["NID_PROC"].ToString();
                    //item.NFLAG_STRAME = new QuotationDA().GetTramaAsegurado(item.NID_PROC, dataToSearch.Nbranch).Count > 0 ? 1 : 0;
                    item.NFLAG_STRAME = odr["NCANT_ASEG"] == DBNull.Value ? 0 : (Convert.ToInt32(odr["NCANT_ASEG"]) > 0 ? 1 : 0);
                    if (dataToSearch.Nbranch.Equals("72") || dataToSearch.Nbranch.Equals("61"))
                    {
                        item.SCUSTOM_NAME = odr["SCUSTOM_NAME"] == DBNull.Value ? string.Empty : odr["SCUSTOM_NAME"].ToString(); //RQ2024-180
                    }
                    list.Add(item);
                }
                resultPackage.StatusCode = 0;
                resultPackage.TotalRowNumber = Int32.Parse(totalRowNumber.Value.ToString());
                resultPackage.GenericResponse = list;
                //ELog.CloseConnection(odr);

                //return resultPackage;
            }
            catch (Exception ex)
            {
                resultPackage.MessageError = ex.ToString();
                LogControl.save("GetQuotationList", ex.ToString(), "3");
                //return resultPackage;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public List<ComisionVM> ComisionGet(int nroCotizacion)
        {
            var sPackageJobs = ProcedureName.pkg_Cotizacion + ".REA_LIST_COMMISSION";

            List<OracleParameter> parameter = new List<OracleParameter>();
            List<ComisionVM> response = new List<ComisionVM>();
            OracleDataReader dr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                //output
                parameter.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageJobs, "C_TABLE", parameter);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        ComisionVM item = new ComisionVM();
                        item.idComision = dr["NTYPE_COMMISSION"] == DBNull.Value ? 0 : int.Parse(dr["NTYPE_COMMISSION"].ToString());
                        item.nroComision = dr["NCOMMISSION"] == DBNull.Value ? String.Empty : dr["NCOMMISSION"].ToString();
                        item.porcentaje = dr["NCOMMISSION_PERCENTAGE"] == DBNull.Value ? 0 : double.Parse(dr["NCOMMISSION_PERCENTAGE"].ToString());
                        response.Add(item);
                    }
                }

                //ELog.CloseConnection(dr);
            }
            catch (Exception ex)
            {
                LogControl.save("ComisionGet", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return response;
        }

        public List<GlossVM> GlossGet()
        {
            var sPackageJobs = ProcedureName.pkg_Cotizacion + ".REA_LIST_GLOSS";

            List<OracleParameter> parameter = new List<OracleParameter>();
            List<GlossVM> response = new List<GlossVM>();
            OracleDataReader dr = null;

            try
            {
                parameter.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageJobs, "C_TABLE", parameter);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        GlossVM item = new GlossVM();
                        item.idGloss = dr["NGLOSS_COT"].ToString();
                        item.desGloss = dr["SGLOSS_COT"].ToString();
                        response.Add(item);
                    }
                }

                //ELog.CloseConnection(dr);
            }
            catch (Exception ex)
            {
                LogControl.save("GlossGet", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return response;
        }

        public GenericResponseVM GetPolicyList(QuotationSearchBM dataToSearch)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            GenericResponseVM resultPackage = new GenericResponseVM();
            List<QuotationVM> list = new List<QuotationVM>();
            OracleDataReader odr = null;

            string storedProcedureName = ProcedureName.pkg_Poliza + ".REA_POLIZA_EVALUAR";
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Varchar2, dataToSearch.PolicyNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, dataToSearch.ProductType, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, dataToSearch.Nbranch, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_DESDE", OracleDbType.Date, dataToSearch.StartDate, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_HASTA", OracleDbType.Date, dataToSearch.EndDate, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Varchar2, dataToSearch.Status, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_TIPO_BUS_CONT", OracleDbType.Varchar2, dataToSearch.ContractorSearchMode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_DOC_CONT", OracleDbType.Varchar2, dataToSearch.ContractorDocumentType, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUM_DOC_CONT", OracleDbType.Varchar2, dataToSearch.ContractorDocumentNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RAZON_SOCIAL_CONT", OracleDbType.Varchar2, dataToSearch.ContractorLegalName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_PAT_CONT", OracleDbType.Varchar2, dataToSearch.ContractorPaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_MAT_CONT", OracleDbType.Varchar2, dataToSearch.ContractorMaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOMBRES_CONT", OracleDbType.Varchar2, dataToSearch.ContractorFirstName, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_TIPO_BUS_BR", OracleDbType.Varchar2, dataToSearch.BrokerSearchMode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_DOC_BR", OracleDbType.Varchar2, dataToSearch.BrokerDocumentType, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUM_DOC_BR", OracleDbType.Varchar2, dataToSearch.BrokerDocumentNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RAZON_SOCIAL_BR", OracleDbType.Varchar2, dataToSearch.BrokerLegalName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_PAT_BR", OracleDbType.Varchar2, dataToSearch.BrokerPaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_APE_MAT_BR", OracleDbType.Varchar2, dataToSearch.BrokerMaternalLastName, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOMBRES_BR", OracleDbType.Varchar2, dataToSearch.BrokerFirstName, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, dataToSearch.User, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NLIMITPERPAGE", OracleDbType.Int32, dataToSearch.LimitPerPage, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAGENUM", OracleDbType.Int32, dataToSearch.PageNumber, ParameterDirection.Input));

                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);
                OracleParameter totalRowNumber = new OracleParameter("P_NTOTALROWS", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                parameter.Add(totalRowNumber);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    QuotationVM item = new QuotationVM();
                    item.QuotationNumber = odr["NUM_COTIZACION"].ToString();
                    item.PolicyNumber = odr["POLIZA"].ToString();
                    item.NroProcess = odr["NID_PROC"].ToString();
                    item.TypeTransac = odr["NTYPE_TRANSAC"].ToString();
                    item.ProductName = odr["NOMBRE_PRODUCT"].ToString();

                    item.ContractorFullName = odr["NOMBRE_CONTRATANTE"].ToString();
                    item.BrokerFullName = odr["CLIENT_BROKER"].ToString();

                    item.MinimalPremium = odr["PRIMA_MINIMA"].ToString();
                    item.WorkersCount = odr["NOM_TOTAL_TRAB"].ToString();
                    item.Payroll = odr["PLANILLA"].ToString();
                    item.Rate = odr["TASA"].ToString();

                    item.Bounty = odr["COMISION"].ToString();
                    item.Status = odr["DES_ESTADO"].ToString();

                    item.Status = odr["DES_ESTADO"].ToString();
                    item.Mode = odr["MODO"].ToString();

                    item.ApprovalDate = odr["FECHA_APROBACION"] != null && odr["FECHA_APROBACION"].ToString().Trim() != "" ? Convert.ToDateTime(odr["FECHA_APROBACION"].ToString()) : (DateTime?)null;
                    list.Add(item);

                }
                resultPackage.StatusCode = 0;
                resultPackage.TotalRowNumber = Int32.Parse(totalRowNumber.Value.ToString());
                resultPackage.GenericResponse = list;
                ELog.CloseConnection(odr);

                return resultPackage;
            }
            catch (Exception ex)
            {
                LogControl.save("GetPolicyList", ex.ToString(), "3");
                return resultPackage;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public GenericResponseVM AddStatusChange(StatusChangeBM data, List<IFormFile> fileList, OracleTransaction transaction, DbConnection connection)
        {
            GenericResponseVM resultPackage = new GenericResponseVM();
            resultPackage.ErrorMessageList = new List<string>();
            resultPackage.SuccessMessageList = new List<string>();

            try
            {
                string storedProcedureName = ProcedureName.pkg_Cotizacion + ".INS_COTIZA_HIS";
                var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");



                string folderPath = ELog.obtainConfig("pathCotizacion") + data.QuotationNumber + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";

                DbCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = storedProcedureName;
                command.Transaction = transaction;

                command.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.QuotationNumber, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_ESTADO", OracleDbType.Int32, data.Status, ParameterDirection.Input));
                if (data.Reason != 0) command.Parameters.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, data.Reason, ParameterDirection.Input));
                else command.Parameters.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, null, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.User, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, data.Comment, ParameterDirection.Input));

                if (fileList.Count > 0) command.Parameters.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, folderPath, ParameterDirection.Input));
                else command.Parameters.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, null, ParameterDirection.Input));

                command.Parameters.Add(new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, 4000, null, ParameterDirection.Output));
                command.Parameters.Add(new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output));
                command.Parameters.Add(new OracleParameter("P_DDATEAPROB", OracleDbType.Date, DBNull.Value, ParameterDirection.Input)); // Mejora VIDA LEY

                command.ExecuteNonQuerySafe();
                resultPackage.StatusCode = Convert.ToInt32(command.Parameters["P_COD_ESTADO"].Value.ToString());
                if (resultPackage.StatusCode == 0)
                {
                    if (fileList.Count > 0)
                    {
                        if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                        {
                            Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                        }

                        foreach (var file in fileList)
                        {
                            string filePath = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + file.FileName;
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultPackage.StatusCode = 1;
                LogControl.save("AddStatusChange", ex.ToString(), "3");
            }

            return resultPackage;

        }

        public List<StatusVM> GetStatusList(string certype, string codProduct)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            string[] statusList = ELog.obtainConfig("statusList" + certype + codProduct).Split(';');
            List<StatusVM> list = new List<StatusVM>();

            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_EST_COTIZA";
            try
            {
                parameter.Add(new OracleParameter("P_SCERTYPE", OracleDbType.Varchar2, certype, ParameterDirection.Input));
                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    StatusVM item = new StatusVM();
                    item.Id = odr["COD_ESTADO"].ToString();
                    item.Name = odr["DES_ESTADO"].ToString();

                    list.Add(item);

                }
                ELog.CloseConnection(odr);

                list = list.Where((x) => statusList.Contains(x.Id.ToString())).ToList();


            }
            catch (Exception ex)
            {
                LogControl.save("GetStatusList", ex.ToString(), "3");
            }
            return list;
        }

        public List<ReasonVM> GetReasonList(Int32 statusCode, string branch)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<ReasonVM> list = new List<ReasonVM>();
            OracleDataReader odr = null;

            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_MOTI_COTIZA";
            try
            {
                parameter.Add(new OracleParameter("P_SSTATREGT_COT", OracleDbType.Int32, statusCode, ParameterDirection.Input));
                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    ReasonVM item = new ReasonVM();
                    item.Id = odr["COD_MOTIVO"].ToString();
                    item.Name = odr["DES_MOTIVO"].ToString();
                    list.Add(item);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetReasonList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return list;
        }

        public GenericResponseVM GetTrackingList(TrackingBM data)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            GenericResponseVM resultPackage = new GenericResponseVM();
            List<QuotationTrackingVM> list = new List<QuotationTrackingVM>();
            OracleDataReader odr = null;

            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_COTIZA_HIS";
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, data.QuotationNumber, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NLIMITPERPAGE", OracleDbType.Int32, data.LimitPerPage, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAGENUM", OracleDbType.Int32, data.PageNumber, ParameterDirection.Input));

                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);
                OracleParameter totalRowNumber = new OracleParameter("P_NTOTALROWS", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                parameter.Add(totalRowNumber);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    QuotationTrackingVM item = new QuotationTrackingVM();
                    item.quotation = data.QuotationNumber;
                    item.User = odr["USUARIO"].ToString();
                    item.Status = odr["ESTADO"].ToString();
                    item.Comment = odr["SCOMMENT"].ToString();
                    item.Reason = odr["MOTIVO"].ToString();
                    item.Profile = odr["PERFIL"].ToString();
                    item.codProceso = (odr["COD_PROCESO"] == null ? string.Empty : odr["COD_PROCESO"].ToString());
                    item.linea = (odr["LINEA"] == null ? string.Empty : odr["LINEA"].ToString());
                    item.desMov = (odr["DES_MOVIMIENTO"] == null ? string.Empty : odr["DES_MOVIMIENTO"].ToString());
                    item.nbranch = odr["NBRANCH"].ToString();
                    item.reverse = 0;
                    if (odr["FECHA_ESTADO"].ToString() != null && odr["FECHA_ESTADO"].ToString().Trim() != "") item.EventDate = Convert.ToDateTime(odr["FECHA_ESTADO"].ToString());
                    else item.EventDate = null;
                    item.sstatregt = odr["SSTATREGT"].ToString();

                    if (odr["SRUTA"] != null && odr["SRUTA"].ToString().Length > 0)
                    {
                        try
                        {
                            item.FilePathList = sharedMethods.GetFilePathList(String.Format(ELog.obtainConfig("pathPrincipal"), odr["SRUTA"].ToString()));
                        }
                        catch (ArgumentNullException)
                        {
                            item.FilePathList = new List<string>();
                        }
                        catch (ArgumentException)
                        {
                            item.FilePathList = new List<string>();
                        }
                        catch (System.IO.DirectoryNotFoundException)    //Si la ruta no fue encontrada, debemos enviar un mensaje de error
                        {
                            item.FilePathList = new List<string>();
                        }
                    }
                    else
                    {
                        item.FilePathList = new List<string>();
                    }

                    item.Vigencia = odr["SVIGENCIA_MOV"] == DBNull.Value ? string.Empty : odr["SVIGENCIA_MOV"].ToString();

                    list.Add(item);
                }
                resultPackage.TotalRowNumber = Int32.Parse(totalRowNumber.Value.ToString());

                resultPackage.GenericResponse = list;
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                LogControl.save("GetTrackingList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public string tramitePendiente(QuotationTrackingVM info, int condicionado)
        {
            var response = string.Empty;
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_Tramites + ".REA_PENDIENTE_VOUCHER";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, info.quotation, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Int32, info.sstatregt, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCONDICIONADO", OracleDbType.Int32, condicionado, ParameterDirection.Input));

                OracleParameter P_SDATA = new OracleParameter("P_SDATA", OracleDbType.Varchar2, ParameterDirection.Output);
                P_SDATA.Size = 9000;
                parameter.Add(P_SDATA);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);
                response = P_SDATA.Value.ToString();
            }
            catch (Exception ex)
            {
                response = "0";
                LogControl.save("tramitePendiente", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public async Task<QuotationResponseVM> InsertQuotation(QuotationCabBM request, List<IFormFile> files, dataQuotation_EPS request_EPS)
        {
            var NID_COTIZACION = 0;
            long NID_TRAMITE = 0;
            QuotationResponseVM response = new QuotationResponseVM();
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;

            request.P_SRUTA = request.FlagCotEstado == 2 ? ELog.obtainConfig("pathCotizacion") + request.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : ELog.obtainConfig("pathCotizacion");

            try
            {
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                // Inserción de cabecera
                if (request.NumeroCotizacion != null && request.NumeroCotizacion.Value != 0)
                {
                    response = UpdateQuotationCab(request, DataConnection, trx);
                    NID_COTIZACION = request.NumeroCotizacion.Value;
                }
                else
                {
                    response = InsertQuotationCab(request, DataConnection, trx);
                    NID_COTIZACION = (response.P_NID_COTIZACION != null && response.P_NID_COTIZACION != "null")
                        ? Convert.ToInt32(response.P_NID_COTIZACION)
                        : 0;
                }

                if (response.P_COD_ERR != 0 || request.TrxCode == "EX")
                {
                    trx.Rollback();
                    return response;
                }

                // Detalle de cotización
                if (request.QuotationDet != null)
                {
                    var agruparxCategoria = request.QuotationDet
                                            .GroupBy(x => x.P_NMODULEC)
                                            .Select(grupo => new
                                            {
                                                P_NMODULEC = grupo.Key,
                                                TotalTrabajadores = grupo.Sum(item => item.P_NTOTAL_TRABAJADORES)
                                            })
                                            .ToList();

                    var tipoProceso = getTipoProceso(NID_COTIZACION, DataConnection, trx);

                    if (tipoProceso == 1)
                    {
                        var grupoxRango = request.QuotationDet.GroupBy(item => item.P_RANGO);
                        foreach (var grupo in grupoxRango)
                        {
                            var tasaPropuesta = grupo.FirstOrDefault(item => item.P_NTASA_PROP != 0)?.P_NTASA_PROP;
                            if (tasaPropuesta.HasValue)
                            {
                                foreach (var item in grupo)
                                {
                                    item.P_NTASA_PROP = tasaPropuesta.Value;
                                }
                            }
                        }
                    }

                    foreach (var grupo in agruparxCategoria)
                    {
                        if (grupo.TotalTrabajadores > 0)
                        {
                            foreach (var item in request.QuotationDet.Where(z => z.P_NMODULEC == grupo.P_NMODULEC))
                            {
                                if (response.P_COD_ERR == 0)
                                {
                                    item.P_NID_COTIZACION = NID_COTIZACION;
                                    response = InsertQuotationDet(request, item, DataConnection, trx);
                                    response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                                }
                            }
                        }
                    }
                }

                if (response.P_COD_ERR == 0 && request.TrxCode != "EX" && request.FlagCotEstado != 1)
                {
                    response = UpdateQuotationDetPremium(request, NID_COTIZACION, DataConnection, trx);
                }

                if (response.P_COD_ERR == 0 && request.TrxCode != "EX")
                {
                    if (request.QuotationCom != null)
                    {
                        if (request.QuotationCom.Count == 0 && request.NumeroCotizacion != null && request.NumeroCotizacion.Value != 0 && request.FlagCotEstado != 1)
                        {
                            response = UpdateDetalleModFinal(request, DataConnection, trx);
                            response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                        }

                        var num = 0;
                        foreach (var item in request.QuotationCom)
                        {
                            if (response.P_COD_ERR == 0)
                            {
                                item.P_NPRINCIPAL = num;
                                item.P_NID_COTIZACION = NID_COTIZACION;
                                response = InsertQuotationCom(request, item, DataConnection, trx);
                                response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                            }
                            num++;
                        }
                    }
                }

                if (response.P_COD_ERR == 0 && request.TrxCode != "EX" && request.QuotationCol != null)
                {
                    foreach (var item in request.QuotationCol)
                    {
                        item.nid_cotizacion = NID_COTIZACION;
                        response = InsertQuotationCol(request, item, DataConnection, trx);
                        response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                    }
                }

                if (response.P_COD_ERR == 0 && response.P_NID_COTIZACION != "0")
                {
                    response = UpdateCodQuotation(NID_COTIZACION, request.CodigoProceso, DataConnection, trx);
                    response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                }

                if (response.P_COD_ERR == 0 && response.P_NID_COTIZACION != "0")
                {
                    var rutaFinal = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathCotizacion") + response.P_NID_COTIZACION + "\\" + ELog.obtainConfig("cotizacionKey") + "\\");

                    if (files != null && files.Count > 0)
                    {
                        if (!Directory.Exists(rutaFinal))
                        {
                            Directory.CreateDirectory(rutaFinal);
                        }

                        foreach (var item in files)
                        {
                            string filePath = rutaFinal + item.FileName;
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                item.CopyTo(stream);
                            }
                        }
                    }

                    if (request.flagComerExclu == 0)
                    {
                        var folderPath = ELog.obtainConfig("pathTramite") + response.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                        folderPath = request.FlagCotEstado == 2 ? request.P_SRUTA : folderPath;

                        if (request.FlagCotEstado == 1 || request.FlagCotEstado == 2)
                        {
                            request.P_SRUTA = folderPath;
                        }

                        new QuotationDA().InsertEventLog(Convert.ToInt64(response.P_NID_COTIZACION.ToString()), response.P_NIDPROC, null, "InsertQuotation - InsertTransact - 1", JsonHelper.Serialize(request), "2");

                        response = InsertTransact(request, NID_COTIZACION, request.NumeroCotizacion != null && request.NumeroCotizacion.Value != 0, DataConnection, trx);
                        NID_TRAMITE = response.P_NID_TRAMITE;
                        response.P_NID_COTIZACION = NID_COTIZACION.ToString();

                        if ((request.FlagCotEstado == 1 && response.P_COD_ERR == 0) || request.FlagCotEstado == 2)
                        {
                            if (files != null && files.Count > 0)
                            {
                                if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                                {
                                    Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                                }

                                foreach (var file in files)
                                {
                                    string filePath = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + file.FileName;
                                    using (var stream = new FileStream(filePath, FileMode.Create))
                                    {
                                        file.CopyTo(stream);
                                    }
                                }
                            }
                        }
                    }

                    // Validación de retroactividad
                    if (request.FlagCotEstado != 1)
                    {
                        response = ValRetroCotizacion(request, NID_COTIZACION, DataConnection, trx);
                    }

                    if (response.P_COD_ERR == 1)
                    {
                        response.P_NID_COTIZACION = "";
                    }
                    else
                    {
                        response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                    }

                    if (response.P_COD_ERR == 0 && response.P_NID_COTIZACION != "0")
                    {
                        if (request.P_SAPLICACION != "EC" && request.FlagCotEstado != 1)
                        {
                            response = ValCotizacion(NID_COTIZACION, request.P_NUSERCODE, request.P_NPENDIENTE, request.P_NCAMBIOPLAN, DataConnection, trx);
                        }

                        UdpRangosVL(NID_COTIZACION, DataConnection, trx);
                        SP_PD_UPD_COTIZACION_CAB_RMV(NID_COTIZACION, request.P_NFLAG_RMV, request.P_NTYPEFACT_VENCIDO, 2, DataConnection, trx);

                        response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                        response.P_NIDPROC = request.CodigoProceso;
                        response.P_NID_TRAMITE = NID_TRAMITE;
                        trx.Commit();
                    }
                    else
                    {
                        trx.Rollback();
                    }
                }
                else
                {
                    trx.Rollback();
                }
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();

                try
                {
                    if (trx != null && trx.Connection != null && trx.Connection.State == System.Data.ConnectionState.Open)
                    {
                        trx.Rollback();
                    }
                }
                catch
                {
                }

                LogControl.save("InsertQuotation", ex.ToString(), "3");
            }
            finally
            {
                trx?.Dispose();

                if (DataConnection != null)
                {
                    if (DataConnection.State != System.Data.ConnectionState.Closed)
                    {
                        DataConnection.Close();
                    }
                    DataConnection.Dispose();
                }
            }

            return response;
        }

        public async Task<QuotationResponseVM> ValidateQuotationEstadoMatriz(QuotationCabBM request, int NID_COTIZACION, int usercode, List<IFormFile> files = null)
        {
            QuotationResponseVM response = new QuotationResponseVM();
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;
            try
            {
                request.P_SRUTA = ELog.obtainConfig("pathCotizacion");

                files = files ?? new List<IFormFile>();

                ValFiles.ValidateFileFormatsOrThrow(files);

                string folderPath = files.Count > 0 ? ELog.obtainConfig("pathCotizacion") + request.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : String.Empty;
                request.P_SRUTA = folderPath;
                response.P_COD_ERR = 0;

                var nmotivo = 10;
                var smessage = "Emisión Póliza Matriz " + (string.IsNullOrEmpty(request.P_SCOMMENT) ? "" : "/ " + request.P_SCOMMENT);
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();
                // this.InsCotizaHisEstadoMatriz(request, smessage, DataConnection, trx, nmotivo,0);

                var resValRetroCotizacion = ValRetroCotizacion(request, NID_COTIZACION, DataConnection, trx);
                var resValCotizacion = ValCotizacion(NID_COTIZACION, request.P_NUSERCODE, request.P_NPENDIENTE, request.P_NCAMBIOPLAN, DataConnection, trx);


                if (resValRetroCotizacion.P_SAPROBADO == "A")
                {
                    nmotivo = 11;
                    smessage = smessage + " - ";
                }

                this.InsCotizaHisEstadoMatriz(request, smessage, DataConnection, trx, nmotivo);

                if (files.Count > 0 && response.P_COD_ERR == 0)
                {
                    if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                    {
                        Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                    }

                    foreach (var file in files)
                    {
                        string filePath = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + file.FileName;
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                }


                //P_NMOTIVO
                trx.Commit();
                trx.Dispose();
                DataConnection.Close();

                response.P_NCODE = 0;
                response.P_SMESSAGE = "OK";
            }
            catch (FileValidationException ex)
            {
                response.P_NCODE = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("ValidateQuotationEstadoMatriz", ex.ToString(), "3");
                trx.Rollback();
                trx.Dispose();
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("ValidateQuotationEstadoMatriz", ex.ToString(), "3");
                trx.Rollback();
                trx.Dispose();
            }

            return await Task.FromResult(response);
        }


        public QuotationResponseVM UpdateDPS(int nidcotizacion, int user, string iddps, string tokendps, int estadodps, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_UPD_COTIZACION_CAB_DPS";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nidcotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SID_DPS", OracleDbType.Varchar2, iddps.ToString(), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STOKEN_DPS", OracleDbType.Varchar2, tokendps.ToString(), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTATREG_DPS", OracleDbType.Int32, estadodps, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);


                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("UpdateDPS", ex.ToString(), "3");
            }

            return result;
        }


        public QuotationResponseVM UpdateDatosPer(string sclient, string sproteg, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_ReaDataAP + ".UPD_SPROTEG_DATOS_IND";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, sclient, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SPROTEG_DATOS_IND", OracleDbType.Varchar2, sproteg, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_NERROR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_SMENSAJE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);


                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("UpdateDatosPer", ex.ToString(), "3");
            }

            return result;
        }

        public QuotationResponseVM ValCotizacion(int cotizacion, int usercode, int pendiente = 0, int cambioPlan = 0, DbConnection connection = null, DbTransaction trx = null, int flagCert = 0)
        {
            var sPackageName = ProcedureName.pkg_ValidaReglas + ".SPS_APROB_AUTOM_COTIZA";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, usercode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPENDIENTE", OracleDbType.Int32, pendiente, ParameterDirection.Input)); // JDD


                //OUTPUT
                OracleParameter P_SAPROBADO = new OracleParameter("P_SAPROBADO", OracleDbType.Varchar2, result.P_SAPROBADO, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);

                P_SAPROBADO.Size = 9000;
                P_SMESSAGE.Size = 9000;

                parameter.Add(P_SAPROBADO);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);
                parameter.Add(new OracleParameter("P_NCAMBIOPLAN", OracleDbType.Int32, cambioPlan, ParameterDirection.Input)); // MSR
                parameter.Add(new OracleParameter("P_NFLAG_CERT", OracleDbType.Int32, flagCert, ParameterDirection.Input)); // MSR

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("ValCotizacion", ex.ToString(), "3");
            }

            return result;
        }

        public QuotationResponseVM ValTransaccionSCTR(int cotizacion, int usercode, string nidproc, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_ValidaReglas + ".SPS_VAL_REGLAS_SCTR";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, usercode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, nidproc, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_SASIGNAR = new OracleParameter("P_SASIGNAR", OracleDbType.Varchar2, result.P_SASIGNAR, ParameterDirection.Output);
                OracleParameter P_SAPROBADO = new OracleParameter("P_SAPROBADO", OracleDbType.Varchar2, result.P_SAPROBADO, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);
                OracleParameter P_NCODE_SAL = new OracleParameter("P_NCODE_SAL", OracleDbType.Int32, result.P_NCODE_SAL, ParameterDirection.Output);

                P_SASIGNAR.Size = 9000;
                P_SAPROBADO.Size = 9000;
                P_SMESSAGE.Size = 9000;
                P_NCODE_SAL.Size = 9000;

                parameter.Add(P_SASIGNAR);
                parameter.Add(P_SAPROBADO);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);
                parameter.Add(P_NCODE_SAL);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_SASIGNAR = P_SASIGNAR.Value.ToString().Trim();
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString().Trim();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString().Trim();
                    result.P_NCODE_SAL = Convert.ToInt32(P_NCODE_SAL.Value.ToString());
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_SASIGNAR = P_SASIGNAR.Value.ToString().Trim();
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString().Trim();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString().Trim();
                    result.P_NCODE_SAL = Convert.ToInt32(P_NCODE_SAL.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_COD_ERR = 1;
                result.P_SMESSAGE = ex.ToString().Trim();
                LogControl.save("ValTransaccionSCTR", ex.ToString(), "3");
            }

            return result;
        }

        public QuotationResponseVM InsCotizaHisEstadoMatriz(QuotationCabBM request, string smessage, DbConnection connection = null, DbTransaction trx = null, int nmotivo = 10, int flag = 1)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SPS_INS_COTIZA_HIS";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, nmotivo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, smessage, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.P_SRUTA, ParameterDirection.Input));


                //OUTPUT
                OracleParameter P_SAPROBADO = new OracleParameter("P_SAPROBADO", OracleDbType.Varchar2, result.P_SAPROBADO, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);

                P_SAPROBADO.Size = 9000;
                P_SMESSAGE.Size = 9000;

                parameter.Add(P_SAPROBADO);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);
                parameter.Add(new OracleParameter("P_NFLAG", OracleDbType.Int32, flag, ParameterDirection.Input));
                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("InsCotizaHisEstadoMatriz", ex.ToString(), "3");
            }

            return result;
        }
        public string GetProcessCodePD(string nroCotizacion)
        {
            var sPackageName = ProcedureName.sp_LeerCodProceso;
            string result = String.Empty;
            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, nroCotizacion, ParameterDirection.Input));
                OracleParameter P_NID_PROC = new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, 100, result, ParameterDirection.Output);

                parameters.Add(P_NID_PROC);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);
                result = P_NID_PROC.Value.ToString();

            }
            catch (Exception ex)
            {
                result = String.Empty;
                LogControl.save("GetProcessCodePD", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public string LimpiarTrama(string idproc)
        {
            var sPackageName = ProcedureName.pkg_ValidadorGenPD + ".LIMPIAR_TRAMA";
            List<OracleParameter> parameter = new List<OracleParameter>();
            string codError = "0";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, idproc, ParameterDirection.Input));
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
            }
            catch (Exception ex)
            {
                codError = "1";
                LogControl.save("LimpiarTrama", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return codError;
        }

        public QuotationResponseVM ValRetroCotizacion(QuotationCabBM request, int cotizacion = 0, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_ValidaReglas + ".SPS_APROB_RETRO_COTIZA";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                string trans = request.TrxCode = request.TrxCode ?? "EM";
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_OPERACION", OracleDbType.Int32, request.RetOP, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, (new string[] { "DE", "IN", "RE", "EX", "EN" }).Contains(trans) ? request.P_DSTARTDATE_ASE : request.P_DSTARTDATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DCREATE", OracleDbType.Date, DateTime.Today.ToString("dd/MM/yyyy"), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STYPE_TRANSAC", OracleDbType.Varchar2, trans, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SISCLIENT_GBD", OracleDbType.Int32, Convert.ToInt32(request.P_SISCLIENT_GBD), ParameterDirection.Input)); //P_SCLIENT
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, request.P_SCLIENT, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_SAPROBADO = new OracleParameter("P_SAPROBADO", OracleDbType.Varchar2, result.P_SAPROBADO, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);

                P_SAPROBADO.Size = 9000;
                P_SMESSAGE.Size = 9000;

                parameter.Add(P_SAPROBADO);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                parameter.Add(new OracleParameter("P_NMOD_FECHA", OracleDbType.Int32, request.FlagCambioFecha, ParameterDirection.Input));

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                }

            }
            catch (Exception ex)
            {
                result.P_NCODE = 4;
                result.P_COD_ERR = 1;
                result.P_MESSAGE = "Error al consultar retroactividad - verifique la configuracion registrada para la transaccion.";
                result.P_SMESSAGE = "Error al consultar retroactividad - verifique la configuracion registrada para la transaccion.";
                LogControl.save("ValRetroCotizacion", ex.ToString(), "3");
            }

            return result;
        }

        public EmitPolVM TRAS_CARGA_ASE(ProcesaTramaBM request)
        {
            var sPackageName = ProcedureName.pkg_Poliza + ".TRAS_CARGA_ASE";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();
            EmitPolVM response = new EmitPolVM();
            string L_NTYPE_TRANSAC = "2";
            int flagEmisionCertificadosVL = 1;

            LogControl.save("TRAS_CARGA_ASE", JsonHelper.Serialize(request) + "flagEmisionCertificadosVL:" + flagEmisionCertificadosVL.ToString(), "2");
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.nrocotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.idproc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.usercode, ParameterDirection.Input));
                // SOLO RI

                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, Convert.ToDateTime(request.fechaini_poliza), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, Convert.ToDateTime(request.fechafin_poliza), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FACT_MES_VENCIDO", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, L_NTYPE_TRANSAC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.idfrecuencia_pago, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, Convert.ToDateTime(request.fechaini_aseg), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, Convert.ToDateTime(request.fechafin_aseg), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_EC", OracleDbType.Int32, flagEmisionCertificadosVL, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.cod_error = 0;
                response.message = "Se realizo correctamente el traslado de asegurados";
            }
            catch (Exception ex)
            {
                response.message = ex.ToString();
                response.cod_error = 1;
                LogControl.save("TRAS_CARGA_ASE", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public EmitPolVM INS_JOB_CLOSE_SCTR(ProcesaTramaBM request)
        {
            var sPackageName = ProcedureName.pkg_Poliza + ".INS_JOB_CLOSE_SCTR";
            List<OracleParameter> parameter = new List<OracleParameter>();
            EmitPolVM response = new EmitPolVM();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.nrocotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.fechaini_poliza, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, request.fechafin_poliza, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.usercode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, request.typeTransact, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.idproc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRECEIPT_IND", OracleDbType.Varchar2, request.p_sreceipt_ind, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFLAG_FAC_ANT", OracleDbType.Int32, request.p_sflag_fac_ant, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOLTIMRE", OracleDbType.Varchar2, request.coltimre, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.idfrecuencia_pago, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOV_ANUL", OracleDbType.Int32, request.mov_anul, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNULLCODE", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.ruta, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPAYMENT", OracleDbType.Int32, request.idpayment, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_SMESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 9000, response.message, ParameterDirection.Output);
                OracleParameter P_NCOD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, 9000, response.cod_error, ParameterDirection.Output);
                OracleParameter P_NCONSTANCIA = new OracleParameter("P_NCONSTANCIA", OracleDbType.Int32, 9000, response.constancia, ParameterDirection.Output);

                parameter.Add(P_SMESSAGE);
                parameter.Add(P_NCOD_ERR);
                parameter.Add(P_NCONSTANCIA);
                // SOLO RI
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, request.policy, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE_POL", OracleDbType.Date, Convert.ToDateTime(request.fechaini_poliza), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_POL", OracleDbType.Date, Convert.ToDateTime(request.fechafin_poliza), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Double, request.namo_afec, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Double, request.niva, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Double, request.namount, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDE", OracleDbType.Double, request.nde, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, Convert.ToDateTime(request.fechaini_aseg), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, Convert.ToDateTime(request.fechafin_aseg), ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.message = P_SMESSAGE.Value.ToString();
                response.cod_error = Convert.ToInt32(P_NCOD_ERR.Value.ToString());
                response.constancia = Convert.ToInt32(P_NCONSTANCIA.Value.ToString());
            }
            catch (Exception ex)
            {
                response.message = ex.ToString();
                response.cod_error = 1;
                LogControl.save("INS_JOB_CLOSE_SCTR", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public QuotationResponseVM ModifyQuotation(QuotationModification quotationData, List<IFormFile> statusChangeFileList)
        {
            QuotationResponseVM resultPackage = new QuotationResponseVM();
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");
            using (var connection = new OracleConnection(connectionString))
            {
                connection.Open();
                bool shouldContinue = true;
                var transaction = connection.BeginTransaction();
                try
                {

                    for (int i = 0; i < quotationData.RiskList.Count; i++)
                    {
                        Insertion insertion = InsertQuotationRisk(quotationData.RiskList[i], quotationData, transaction, connection);
                        if (insertion.StatusCode != 0)
                        {
                            shouldContinue = false;
                            resultPackage.P_MESSAGE = insertion.ErrorMessageList != null && insertion.ErrorMessageList.Count > 0 ? insertion.ErrorMessageList.ElementAt(0) : "Ha ocurrido un error inesperado en la inserción de los riesgos.";
                        }
                    }
                    if (shouldContinue)
                    {
                        for (int i = 0; i < quotationData.BrokerList.Count; i++)
                        {
                            Insertion insertion = InsertQuotationBroker(quotationData.BrokerList[i], quotationData, transaction, connection);
                            if (insertion.StatusCode != 0)
                            {
                                shouldContinue = false;
                                resultPackage.P_MESSAGE = insertion.ErrorMessageList != null && insertion.ErrorMessageList.Count > 0 ? insertion.ErrorMessageList.ElementAt(0) : "Ha ocurrido un error inesperado en la inserción del broker.";
                            }
                        }
                    }

                    if (shouldContinue)
                    {
                        DbCommand subCommand = connection.CreateCommand();
                        subCommand.CommandType = CommandType.StoredProcedure;
                        subCommand.CommandText = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_CLOSE";
                        subCommand.Transaction = transaction;

                        subCommand.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationData.Number, ParameterDirection.Input));
                        subCommand.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, quotationData.User, ParameterDirection.Input));

                        subCommand.ExecuteNonQuerySafe();
                    }

                    if (shouldContinue)
                    {
                        if (AddStatusChange(quotationData.StatusChangeData, statusChangeFileList, transaction, connection).StatusCode != 0) shouldContinue = false;
                    }

                    if (shouldContinue)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        connection.Close();
                        connection.Dispose();

                        QuotationResponseVM response = ValCotizacion(Int32.Parse(quotationData.Number), Int32.Parse(quotationData.User));
                        response.P_NID_COTIZACION = quotationData.Number;

                        return response;
                    }
                    else
                    {
                        resultPackage.P_COD_ERR = 1;
                        transaction.Rollback();
                        transaction.Dispose();
                        connection.Close();
                        connection.Dispose();
                        return resultPackage;
                    }
                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    connection.Close();
                    connection.Dispose();
                    LogControl.save("ModifyQuotation", ex.ToString(), "3");
                    return resultPackage;
                }

            }
        }

        private Insertion InsertQuotationRisk(QuotationRisk riskDetail, QuotationModification quotationData, OracleTransaction transaction, DbConnection connection)
        {
            Insertion result = new Insertion();

            try
            {
                string storedProcedureName = ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_DET";
                List<OracleParameter> parameter = new List<OracleParameter>();
                DbCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.Connection = connection;
                command.CommandText = storedProcedureName;
                command.Transaction = transaction;

                command.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationData.Number, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, quotationData.Branch, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, riskDetail.ProductTypeId, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NMODULEC", OracleDbType.Varchar2, riskDetail.RiskTypeId, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NTOTAL_TRABAJADORES", OracleDbType.Int64, riskDetail.WorkersCount, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NMONTO_PLANILLA", OracleDbType.Decimal, riskDetail.PayrollAmount, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NTASA_CALCULADA", OracleDbType.Decimal, riskDetail.CalculatedRate, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NTASA_PROP", OracleDbType.Decimal, riskDetail.ProposedRate, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NPREMIUM_MENSUAL", OracleDbType.Decimal, riskDetail.PremimunPerRisk, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NPREMIUM_MIN", OracleDbType.Decimal, riskDetail.MinimunPremium, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NPREMIUM_MIN_PR", OracleDbType.Decimal, riskDetail.ProposedMinimunPremium, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NPREMIUM_END", OracleDbType.Decimal, riskDetail.EndorsmentPremium, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NSUM_PREMIUMN", OracleDbType.Decimal, riskDetail.NetPremium, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NSUM_IGV", OracleDbType.Decimal, riskDetail.PremiumIGV, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NSUM_PREMIUM", OracleDbType.Decimal, riskDetail.GrossPremium, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, quotationData.User, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NRATE", OracleDbType.Decimal, riskDetail.RiskRate, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NDISCOUNT", OracleDbType.Decimal, Double.Parse(riskDetail.Discount), ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NACTIVITYVARIACTION", OracleDbType.Decimal, Double.Parse(riskDetail.Variation), ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, "", ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_FLAG", OracleDbType.Int32, riskDetail.TariffFlag, ParameterDirection.Input));

                command.Parameters.Add(new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output));
                command.Parameters.Add(new OracleParameter("P_COD_ERR", OracleDbType.Int32, 4000, null, ParameterDirection.Output));
                command.Parameters.Add(new OracleParameter("P_FLAG_AUT", OracleDbType.Int32, 4000, null, ParameterDirection.Output));

                command.ExecuteNonQuerySafe();
                result.StatusCode = Convert.ToInt32(command.Parameters["P_COD_ERR"].Value.ToString());
                result.ErrorMessageList = sharedMethods.StringToList(command.Parameters["P_MESSAGE"].Value.ToString());
            }
            catch (Exception ex)
            {
                result.StatusCode = 1;
                LogControl.save("InsertQuotationRisk", ex.ToString(), "3");
            }

            return result;
        }
        private Insertion InsertQuotationBroker(QuotationBroker broker, QuotationModification quotationData, OracleTransaction transaction, DbConnection connection)
        {
            Insertion result = new Insertion();

            try
            {
                string storedProcedureName = ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_COMER";
                List<OracleParameter> parameter = new List<OracleParameter>();
                DbCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.Connection = connection;
                command.CommandText = storedProcedureName;
                command.Transaction = transaction;

                command.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationData.Number, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NIDTYPECHANNEL", OracleDbType.Int32, broker.ChannelTypeId, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NINTERMED", OracleDbType.Int32, broker.ChannelId, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_SCLIENT_COMER", OracleDbType.Varchar2, broker.ClientId, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NCOMISION_SAL", OracleDbType.Decimal, broker.HealthCommission, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NCOMISION_SAL_PR", OracleDbType.Decimal, broker.HealthProposedCommission, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NCOMISION_PEN", OracleDbType.Decimal, broker.PensionCommission, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NCOMISION_PEN_PR", OracleDbType.Decimal, broker.PensionProposedCommission, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NPRINCIPAL", OracleDbType.Int32, broker.IsPrincipal == true ? 1 : 0, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, quotationData.User, ParameterDirection.Input));
                command.Parameters.Add(new OracleParameter("P_NSHARE", OracleDbType.Int32, broker.SharedCommission, ParameterDirection.Input));

                command.Parameters.Add(new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 9000, null, ParameterDirection.Output));
                command.Parameters.Add(new OracleParameter("P_COD_ERR", OracleDbType.Int32, 4000, null, ParameterDirection.Output));

                command.Parameters.Add(new OracleParameter("P_STRANSAC", OracleDbType.Varchar2, quotationData.TRANSAC, ParameterDirection.Input)); // No se de quien es el cambio

                command.ExecuteNonQuerySafe();
                result.StatusCode = Convert.ToInt32(command.Parameters["P_COD_ERR"].Value.ToString());
                result.ErrorMessageList = sharedMethods.StringToList(command.Parameters["P_MESSAGE"].Value.ToString());
            }
            catch (Exception ex)
            {
                result.StatusCode = 1;
                LogControl.save("InsertQuotationBroker", ex.ToString(), "3");
            }

            return result;
        }
        public QuotationResponseVM InsertQuotationCab(QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_CAB";

            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Char, request.P_SCLIENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCURRENCY", OracleDbType.Int32, request.P_NCURRENCY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, Convert.ToDateTime(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, request.P_DEXPIRDAT != null ? Convert.ToDateTime(request.P_DEXPIRDAT) : Convert.ToDateTime(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Int64, request.P_NIDCLIENTLOCATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, request.P_SCOMMENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.P_SRUTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NACT_MINA", OracleDbType.Int32, request.P_NACT_MINA, ParameterDirection.Input));
                // Vida Ley
                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, request.P_NTIP_RENOV == 0 ? null : request.P_NTIP_RENOV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.P_NPAYFREQ == 0 ? null : request.P_NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, request.P_SCOD_ACTIVITY_TEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_CIUU", OracleDbType.Varchar2, request.P_SCOD_CIUU, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_NCOMISSION", OracleDbType.Int32, request.P_NTIP_NCOMISSION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_SAL_PR", OracleDbType.Int32, request.P_NCOMISION_SAL_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, request.P_DEXPIRDAT_ASE, ParameterDirection.Input));
                // Mapfre
                parameter.Add(new OracleParameter("P_NCOMPANY_LNK", OracleDbType.Int32, request.P_NEPS, ParameterDirection.Input)); // JDD
                parameter.Add(new OracleParameter("P_SCOTIZA_LNK", OracleDbType.Varchar2, request.P_QUOTATIONNUMBER_EPS, ParameterDirection.Input)); // JDD
                parameter.Add(new OracleParameter("P_NIDPLAN", OracleDbType.Int32, request.planId, ParameterDirection.Input)); // COVID
                parameter.Add(new OracleParameter("P_NCOBERTURA_ADICIONAL", OracleDbType.Int32, request.P_NCOBERTURA_ADICIONAL, ParameterDirection.Input)); // COVID
                //OUTPUT
                OracleParameter P_NID_COTIZACION = new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, result.P_NID_COTIZACION, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_NID_COTIZACION.Size = 9000;
                P_MESSAGE.Size = 9000;
                P_COD_ERR.Size = 9000;

                parameter.Add(P_NID_COTIZACION);
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                parameter.Add(new OracleParameter("P_NREM_EXC", OracleDbType.Int32, request.P_NREM_EXC, ParameterDirection.Input)); // rq Exc EH
                parameter.Add(new OracleParameter("P_SPOL_ESTADO", OracleDbType.Int32, request.P_SPOL_ESTADO, ParameterDirection.Input)); //  Tramite de estado VL
                parameter.Add(new OracleParameter("P_SPOL_MATRIZ", OracleDbType.Int32, request.P_SPOL_MATRIZ, ParameterDirection.Input)); // Tramite de estado VL
                parameter.Add(new OracleParameter("P_NCOT_MIXTA", OracleDbType.Int32, request.P_NCOT_MIXTA, ParameterDirection.Input)); // AVS

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_NID_COTIZACION = P_NID_COTIZACION.Value.ToString();
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("InsertQuotationCab", ex.ToString(), "3");
            }

            return result;
        }


        public QuotationResponseVM InsertQuotationDet(QuotationCabBM request, QuotationDetBM request2, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_DET";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request2.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Varchar2, request2.P_NMODULEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTOTAL_TRABAJADORES", OracleDbType.Int64, request2.P_NTOTAL_TRABAJADORES, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMONTO_PLANILLA", OracleDbType.Decimal, request2.P_NMONTO_PLANILLA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_CALCULADA", OracleDbType.Decimal, request2.P_NTASA_CALCULADA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_PROP", OracleDbType.Decimal, request2.P_NTASA_PROP, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MENSUAL", OracleDbType.Decimal, request2.P_NPREMIUM_MENSUAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MIN", OracleDbType.Decimal, request2.P_NPREMIUM_MIN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MIN_PR", OracleDbType.Decimal, request2.P_NPREMIUM_MIN_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_END", OracleDbType.Decimal, request2.P_NPREMIUM_END, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_PREMIUMN", OracleDbType.Decimal, request2.P_NSUM_PREMIUMN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_IGV", OracleDbType.Decimal, request2.P_NSUM_IGV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_PREMIUM", OracleDbType.Decimal, request2.P_NSUM_PREMIUM, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NRATE", OracleDbType.Decimal, request2.P_NRATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDISCOUNT", OracleDbType.Decimal, request2.P_NDISCOUNT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NACTIVITYVARIACTION", OracleDbType.Decimal, request2.P_NACTIVITYVARIATION, ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG", OracleDbType.Int32, request2.P_FLAG, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_FLAG_AUT = new OracleParameter("P_FLAG_AUT", OracleDbType.Int32, result.P_FLAG_AUT, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);
                parameter.Add(P_FLAG_AUT);

                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Decimal, request2.P_NAMO_AFEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Decimal, request2.P_NIVA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Decimal, request2.P_NAMOUNT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDE", OracleDbType.Decimal, request2.P_NDE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, request2.P_RANGO, ParameterDirection.Input));
                //RI
                //parameter.Add(new OracleParameter("P_STIPO_APP ", OracleDbType.Varchar2, request.P_STIPO_APP, ParameterDirection.Input));           //RI

                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.P_NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_TIPO_COTIZACION", OracleDbType.Varchar2, request2.P_TIPO_COT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STRANSAC", OracleDbType.Varchar2, request.TrxCode, ParameterDirection.Input)); //--SCTR-1199

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                result.P_FLAG_AUT = Convert.ToInt32(P_FLAG_AUT.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("InsertQuotationDet", ex.ToString(), "3");
            }

            return result;
        }


        public QuotationResponseVM InsertQuotationCom(QuotationCabBM request, QuotizacionComBM request2, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_COMER";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDTYPECHANNEL", OracleDbType.Int32, request2.P_NIDTYPECHANNEL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NINTERMED", OracleDbType.Int32, request2.P_NINTERMED, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT_COMER", OracleDbType.Varchar2, request2.P_SCLIENT_COMER, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_SAL", OracleDbType.Decimal, request2.P_NCOMISION_SAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_SAL_PR", OracleDbType.Decimal, request2.P_NCOMISION_SAL_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_PEN", OracleDbType.Decimal, request2.P_NCOMISION_PEN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_PEN_PR", OracleDbType.Decimal, request2.P_NCOMISION_PEN_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRINCIPAL", OracleDbType.Int32, request2.P_NPRINCIPAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSHARE", OracleDbType.Int32, request2.P_NSHARE, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Varchar2, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;
                P_COD_ERR.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                parameter.Add(new OracleParameter("P_NLOCAL", OracleDbType.Int32, request2.P_NLOCAL, ParameterDirection.Input)); //Robert Pariasca
                //INI  BACKLOG 111 VL 
                parameter.Add(new OracleParameter("P_DEFFECDATE_TRANSAC", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                //FIN  BACKLOG 111 VL 

                parameter.Add(new OracleParameter("P_NTIP_NCOMISSION", OracleDbType.Int32, request.P_NTIP_NCOMISSION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_COMISSION_PEN", OracleDbType.Int32, request.flagComisionPension, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_COMISSION_SAL", OracleDbType.Int32, request.flagComisionSalud, ParameterDirection.Input));

                //parameter.Add(new OracleParameter("P_STRANSAC", OracleDbType.Varchar2, request.TrxCode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_IGV_COM", OracleDbType.Int32, request.flagIGV_Comision, ParameterDirection.Input)); //AVS - COMISION

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = P_COD_ERR.Value.ToString() == "null" ? 0 : Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("InsertQuotationCom", ex.ToString(), "3");
            }

            return result;
        }

        public QuotationResponseVM InsertQuotationCol(QuotationCabBM request, QuotizacionColBM request2, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_COL_PD";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, request.P_SCLIENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT_C", OracleDbType.Varchar2, request2.sclient, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSER", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.nid_cotizacion, ParameterDirection.Input));


                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_NCOD_ERR = new OracleParameter("P_NCOD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_NCOD_ERR);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_NCOD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("InsertQuotationCol", ex.ToString(), "3");
            }

            return result;
        }


        public BrokerResponseVM SearchBroker(BrokerSearchBM data)
        {
            BrokerResponseVM result = new BrokerResponseVM();
            List<BrokerItemVM> contactTypeList = new List<BrokerItemVM>();
            OracleDataReader odr = null;

            try
            {
                List<OracleParameter> parameter = new List<OracleParameter>();
                parameter.Add(new OracleParameter("P_NTIPO_BUSQUEDA", OracleDbType.Int64, data.P_NTIPO_BUSQUEDA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIPO_DOC", OracleDbType.Int64, data.P_NTIPO_DOC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNUM_DOC", OracleDbType.Varchar2, data.P_NNUM_DOC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SNOMBRE", OracleDbType.Varchar2, data.P_SNOMBRE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SAP_PATERNO", OracleDbType.Varchar2, data.P_SAP_PATERNO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SAP_MATERNO", OracleDbType.Varchar2, data.P_SAP_MATERNO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SNOMBRE_LEGAL", OracleDbType.Varchar2, data.P_SNOMBRE_LEGAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_IS_AGENCY", OracleDbType.Varchar2, data.P_IS_AGENCY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCODSBS", OracleDbType.Varchar2, data.P_SCODSBS, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);
                parameter.Add(C_TABLE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(ProcedureName.pkg_Cotizacion + ".REA_BROKERS", parameter);
                while (odr.Read())
                {
                    BrokerItemVM item = new BrokerItemVM();
                    item.COD_CANAL = odr["COD_CANAL"].ToString();
                    item.CODCANAL = odr["CODCANAL"].ToString();
                    item.RAZON_SOCIAL = odr["RAZON_SOCIAL"].ToString();
                    item.SCLIENT = odr["SCLIENT"].ToString();
                    item.NTYPECHANNEL = odr["NTYPECHANNEL"].ToString();
                    item.NTIPDOC = odr["NTIPDOC"].ToString();
                    item.NNUMDOC = odr["NNUMDOC"].ToString();
                    item.NCORREDOR = odr["NCORREDOR"].ToString();

                    item.STYPCLIENTDOC = odr["STYPCLIENTDOC"] == DBNull.Value ? "" : odr["STYPCLIENTDOC"].ToString();
                    item.SCLINUMDOCU = odr["SCLINUMDOCU"] == DBNull.Value ? "" : odr["SCLINUMDOCU"].ToString();
                    item.TYPE_INTERMEDIARY = odr["TYPE_INTERMEDIARY"] == DBNull.Value ? "" : odr["TYPE_INTERMEDIARY"].ToString();
                    item.CODE_SBS = odr["CODE_SBS"] == DBNull.Value ? "" : odr["CODE_SBS"].ToString();
                    item.NINTERTYP = odr["NINTERTYP"] == DBNull.Value ? "" : odr["NINTERTYP"].ToString();

                    item.SFIRSTNAME = odr["SFIRSTNAME"] == DBNull.Value ? "" : odr["SFIRSTNAME"].ToString();
                    item.SLASTNAME = odr["SLASTNAME"] == DBNull.Value ? "" : odr["SLASTNAME"].ToString();
                    item.SLASTNAME2 = odr["SLASTNAME2"] == DBNull.Value ? "" : odr["SLASTNAME2"].ToString();
                    item.SSTREET = odr["SSTREET"] == DBNull.Value ? "" : odr["SSTREET"].ToString();
                    item.SPHONE1 = odr["SPHONE1"] == DBNull.Value ? "" : odr["SPHONE1"].ToString();
                    item.SEMAILCLI = odr["SEMAILCLI"] == DBNull.Value ? "" : odr["SEMAILCLI"].ToString();
                    item.NINTERMED = odr["NINTERMED"] == DBNull.Value ? "" : odr["NINTERMED"].ToString();
                    item.SCLIENAME = odr["SCLIENAME"] == DBNull.Value ? "" : odr["SCLIENAME"].ToString();
                    item.NMUNICIPALITY = odr["NMUNICIPALITY"] == DBNull.Value ? "" : odr["NMUNICIPALITY"].ToString();

                    contactTypeList.Add(item);
                }
                //ELog.CloseConnection(odr);

                result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                result.listBroker = contactTypeList;
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("SearchBroker", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }


        public string equivalentMunicipality(Int64 municipality)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".OBT_EQUIMUNICIPALITYINEI";
            string result = "";
            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_NMUNICIPALITY", OracleDbType.Int64, municipality, ParameterDirection.Input));

                OracleParameter P_COD_UBI_CLI = new OracleParameter("P_COD_UBI_CLI", OracleDbType.Varchar2, result, ParameterDirection.Output);

                P_COD_UBI_CLI.Size = 200;

                parameters.Add(P_COD_UBI_CLI);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);
                result = P_COD_UBI_CLI.Value.ToString();
            }
            catch (Exception ex)
            {
                result = null;
                LogControl.save("equivalentMunicipality", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public string GetIgv(QuotationIGVBM data)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".REA_RECARGO";

            string result = "";
            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, data.P_NBRANCH, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, data.P_NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_TIPO_REC", OracleDbType.Varchar2, data.P_TIPO_REC, ParameterDirection.Input));

                OracleParameter P_RECARGO = new OracleParameter("P_RECARGO", OracleDbType.Varchar2, result, ParameterDirection.Output);

                P_RECARGO.Size = 200;

                parameters.Add(P_RECARGO);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);
                result = P_RECARGO.Value.ToString();
            }
            catch (Exception ex)
            {
                result = null;
                LogControl.save("GetIgv", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public SalidaTramaBaseVM getDetail(validaTramaVM objValida, ref SalidaTramaBaseVM obj)
        {
            //SalidaTramaBaseVM response = new SalidaTramaBaseVM();

            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_ValidadorGenPD + ".SP_DET_COTIZADOR";

            OracleDataReader dr = null;
            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, objValida.codProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, objValida.codProducto, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, objValida.nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, objValida.nroPoliza, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FEC_ANULACION", OracleDbType.Date, Convert.ToDateTime(objValida.fechaEfecto), ParameterDirection.Input)); //RQ EXCEDENTE EHH
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, objValida.codUsuario, ParameterDirection.Input)); //RQ EXCEDENTE EHH

                string[] arrayCursor = { "C_CATEGORIA", "C_DET_PLAN" };
                OracleParameter C_CATEGORIA = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_DET_PLAN = new OracleParameter(arrayCursor[1], OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(C_CATEGORIA);
                parameter.Add(C_DET_PLAN);

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, arrayCursor, parameter);

                if (dr.HasRows)
                {
                    string SCATE = "";

                    while (dr.Read())
                    {
                        CategoryQuotationVM item = new CategoryQuotationVM();
                        item.SCATEGORIA_view = (dr["SCATEGORIA"].ToString() == SCATE) ? "" : dr["SCATEGORIA"].ToString();
                        item.SCATEGORIA = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                        item.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();
                        item.NCOUNT = dr["NCOUNT"] == DBNull.Value ? 0 : int.Parse(dr["NCOUNT"].ToString());
                        item.NTOTAL_PLANILLA = dr["NTOTAL_PLANILLA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTOTAL_PLANILLA"].ToString());
                        item.NTASA = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                        SCATE = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                        obj.categoryList.Add(item);
                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        DetailPlanQuotationVM item = new DetailPlanQuotationVM();
                        item.DET_PLAN = dr["DET_PLAN"] == DBNull.Value ? "" : dr["DET_PLAN"].ToString();
                        obj.detailPlanList.Add(item);
                    }
                }
            }
            catch (OracleException ex)
            {
                LogControl.save("getDetail", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return obj;
        }

        public SalidaTramaBaseVM getDetailAmount(validaTramaVM objValida, ref SalidaTramaBaseVM obj)
        {
            //SalidaTramaBaseVM response = new SalidaTramaBaseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_ValidadorGenPD + ".SP_DET_AMOUNT_COTIZADOR";

            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, objValida.codProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, objValida.type_mov, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, objValida.nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TASA_OB", OracleDbType.Double, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TASA_EM", OracleDbType.Double, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, objValida.nroPoliza, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, objValida.codProducto, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, Convert.ToDateTime(objValida.fechaExpiracion), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FEC_ANULACION", OracleDbType.Date, Convert.ToDateTime(objValida.fechaEfecto), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFLAG_PR_DEV", OracleDbType.Int32, objValida.excludeType, ParameterDirection.Input));

                string[] arrayCursor = { "C_AMOUNT_PRIMA", "C_AMOUNT_DET_TOTAL" };
                OracleParameter C_AMOUNT_PRIMA = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_AMOUNT_DET_TOTAL = new OracleParameter(arrayCursor[1], OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(C_AMOUNT_PRIMA);
                parameter.Add(C_AMOUNT_DET_TOTAL);

                OracleDataReader dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, arrayCursor, parameter);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        AmountPremiumQuotationVM item = new AmountPremiumQuotationVM();
                        item.SCATEGORIA = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                        item.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();
                        item.NTASA = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                        item.NPREMIUMN_TOT = dr["NPREMIUMN_TOT"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_TOT"].ToString());
                        obj.amountPremiumList.Add(item);
                    }
                    dr.NextResult();
                    while (dr.Read())
                    {
                        AmountDetailTotalQuotationVM item = new AmountDetailTotalQuotationVM();
                        item.NORDER = dr["NORDER"] == DBNull.Value ? "0" : dr["NORDER"].ToString();
                        item.SDESCRIPCION = dr["SDESCRIPCION"] == DBNull.Value ? "" : dr["SDESCRIPCION"].ToString();
                        item.NAMOUNT_MEN = dr["NAMOUNT_MEN"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_MEN"].ToString());
                        item.NAMOUNT_TOT = dr["NAMOUNT_TOT"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_TOT"].ToString());
                        obj.amountDetailTotalList.Add(item);
                    }
                }

                ELog.CloseConnection(dr);
            }
            catch (Exception ex)
            {
                LogControl.save("getDetailAmount", ex.ToString(), "3");
            }

            return obj;
        }

        public async Task<GenericResponseVM> UpdateStatusQuotationVidaLey(UpdateStatusQuotationBM request, List<CoberturaItemRequest> coberturasList)
        {
            var response = new GenericResponseVM
            {
                flagRelaunch = 0,
                ErrorMessageList = []
            };

            if (request == null) return response;

            string nroCotStr = request.NroCotizacion.ToString();
            int nroCotInt = Convert.ToInt32(request.NroCotizacion);
            long nroCotLong = Convert.ToInt64(request.NroCotizacion);
            string rejectedStatus = ELog.obtainConfig("RejectedStatusQuotationVL")?.ToString() ?? "11";
            string cnxString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                RegistrarTrazaDA(request.NroCotizacion, 5, "Inicio de actualizacion a nivel de MG = UpdateStatusQuotationVidaLey");
                await insertCoversTechnicalVL(coberturasList, request, response).ConfigureAwait(false);
                UpdateConsultaCotizacion(request);

                if (response.ErrorCode != 0)
                {
                    string errJson = JsonHelper.Serialize(response);
                    RegistrarTrazaDA(request.NroCotizacion, 2, $"Error en insercion de coberturas // response => {errJson}", $"{nroCotLong}Error Coberturas: Respuesta => {Environment.NewLine}{errJson}", "3");
                    response.flagRelaunch = 1;
                    return response;
                }

                using var cn = new OracleConnection(cnxString);
                await cn.OpenAsync().ConfigureAwait(false);
                using var tran = cn.BeginTransaction();

                try
                {
                    RegistrarTrazaDA(request.NroCotizacion, 5, "Abrir conexion a la BD correcto");
                    response = InsCotizacionHis(request, cn, tran);

                    if (response.ErrorCode != 0)
                    {
                        RegistrarTrazaDA(request.NroCotizacion, 2, $"Insertar Cotizacion his fallo => {JsonHelper.Serialize(response)}");
                        response.flagRelaunch = 1;
                        response.ErrorMessageList.Add(response.Message);
                        tran.Rollback();
                        return response;
                    }

                    RegistrarTrazaDA(request.NroCotizacion, 5, $"Insertar Cotizacion his correcto => {JsonHelper.Serialize(response)}");

                    // Actualización de Cabecera y Consulta
                    bool resu = this.UpdateEstadoCabecera(cn, tran, nroCotStr, request, ref response);
                    UpdateConsultaCotizacion(request);

                    RegistrarTrazaDA(request.NroCotizacion, resu ? 5 : 2, $"Actualizacion cabecera {(resu ? "correcto" : "fallo")} => {JsonHelper.Serialize(response)}");

                    // Validación 1: Retroactividad
                    if (request.TipoProceso != "1" && request.TipoProceso != "4")
                    {
                        RegistrarTrazaDA(request.NroCotizacion, 5, "Entro en validacion 1 (TipoProceso != 1 && != 4)");
                        var validResult = this.UpdateStatusQuotation(cn, tran, request);
                        response.Transaction = validResult.Transaction;
                        response.GenericFlag = validResult.GenericFlag;
                        response.ErrorCode = validResult.ErrorCode;

                        if (validResult.ErrorMessageList != null)
                        {
                            response.ErrorMessageList.AddRange(validResult.ErrorMessageList);
                        }

                        RegistrarTrazaDA(request.NroCotizacion, 5, $"Resultado validacion retroactividad => {JsonHelper.Serialize(response)}");
                    }

                    // Validación 2: Coberturas y Opción
                    if (request.TipoProceso != "2" && request.TipoProceso != "4" && request.TipoProceso != "5")
                    {
                        RegistrarTrazaDA(request.NroCotizacion, 5, "Entro en validacion 2 (TipoProceso != 2 && != 4 && != 5)");
                        ProcesarValidacionCoberturasYOpcion(cn, tran, nroCotStr, coberturasList, request, rejectedStatus, ref response);
                    }

                    // Validación de Broker
                    if (request.Estado != rejectedStatus)
                    {
                        ProcessBrokerValidation(cn, tran, nroCotInt, request, ref response);
                    }

                    // Validación 4: Coberturas y Opción
                    if (request.TipoProceso != "1" && request.TipoProceso != "2" && request.TipoProceso != "3")
                    {
                        RegistrarTrazaDA(request.NroCotizacion, 5, "Entro en validacion 4 (TipoProceso != 1 && != 2 && != 3)");
                        ProcesarValidacionCoberturasYOpcion(cn, tran, nroCotStr, coberturasList, request, rejectedStatus, ref response);
                    }

                    // Confirmación transaccional
                    tran.Commit();
                    RegistrarTrazaDA(request.NroCotizacion, 5, $"Proceso UpdateStatusQuotationVidaLey correcto // respuesta => {JsonHelper.Serialize(response)}", "Paso 6: trx.Commit()", "1");

                    if (request.Estado == rejectedStatus)
                    {
                        RechazarTramiteProcess(request);
                    }
                }
                catch (Exception ex)
                {
                    try { tran.Rollback(); } catch { /* Ignora error de rollback si la conexión cayó */ }

                    response.ErrorMessageList.Add(ex.ToString());
                    response.ErrorCode = 3;
                    response.flagRelaunch = 1;
                    string errJson = JsonHelper.Serialize(response);

                    RegistrarTrazaDA(request.NroCotizacion, 2, $"Error dentro de la transaccion => {errJson}", $"{nroCotLong}Error exception: Paso Final: Respuesta => {Environment.NewLine}{errJson}{Environment.NewLine}{ex}", "3");
                }
            }
            catch (Exception ex)
            {
                response.flagRelaunch = 1;
                RegistrarTrazaDA(request.NroCotizacion, 2, $"Error nivel principal DA // response => {JsonHelper.Serialize(response)}", $"{nroCotLong}UpdateStatusQuotationVidaLey => {Environment.NewLine}{ex}", "3");
            }

            return response;
        }

        /// <summary>
        /// Ejecuta la validación técnica de coberturas en Oracle y procesa la opción si la cotización no está rechazada.
        /// </summary>
        private void ProcesarValidacionCoberturasYOpcion(OracleConnection cn, OracleTransaction tran, string nroCotStr, List<CoberturaItemRequest> coberturasList, UpdateStatusQuotationBM request, string rejectedStatus, ref GenericResponseVM response)
        {
            if (validateCoverList(coberturasList) && response.ErrorCode == 0)
            {
                RegistrarTrazaDA(request.NroCotizacion, 5, "Paso Validacion de coberturas mayor a 0");
                var validResult = this.ValidResponseUpdateStatusQuotation(cn, tran, nroCotStr);
                response.ErrorCode = validResult.ErrorCode;

                if (validResult.ErrorMessageList != null)
                {
                    response.ErrorMessageList.AddRange(validResult.ErrorMessageList);
                }

                RegistrarTrazaDA(request.NroCotizacion, 5, $"Ejecuto procedure {ProcedureName.pkg_Cotizacion}.VAL_COTIZACION_COVER // respuesta {JsonHelper.Serialize(validResult)}", $"Paso 4: Se ejecutó {ProcedureName.pkg_Cotizacion}.VAL_COTIZACION_COVER", "1");
            }

            if (response.ErrorCode == 0 && request.Estado != rejectedStatus)
            {
                RegistrarTrazaDA(request.NroCotizacion, 5, "Estado no rechazado => ExecuteQuotationOptionProcessing");
                ExecuteQuotationOptionProcessing(cn, tran, nroCotStr, request, ref response);
            }
        }

        /// <summary>
        /// Centraliza la trazabilidad exclusiva de la capa DA: Estado técnico en BD + LogControl legacy.
        /// </summary>
        private void RegistrarTrazaDA(string nroCotizacion, int statusTeq, string detalle, string logControlMsg = null, string tipoLog = "1")
        {
            try
            {
                UpdStatusQuotationTeqLog(nroCotizacion, statusTeq, detalle);

                if (!string.IsNullOrEmpty(logControlMsg))
                {
                    LogControl.save($"UpdateStatusQuotationVidaLey-{nroCotizacion}", logControlMsg, tipoLog);
                }
            }
            catch
            {
                // Failsafe: La traza no debe interrumpir la transacción técnica
            }
        }


        #region Métodos Auxiliares de Negocio (Modularización C# 6)
        private void ExecuteQuotationOptionProcessing(OracleConnection cn, OracleTransaction tran, string nroCotStr, UpdateStatusQuotationBM request, ref GenericResponseVM response)
        {
            bool success = request.opcion switch
            {
                "1" or "3" => ProcessOption1And3(cn, tran, nroCotStr, request, ref response),
                "2" => ProcessOption2(cn, tran, nroCotStr, request, ref response),
                "4" => ProcessOption4(cn, tran, nroCotStr, request, ref response),
                _ => false
            };

            if (success && response.ErrorCode == 0)
            {
                response.flagRelaunch = 0;
                RegistrarTrazaDA(nroCotizacion: request.NroCotizacion, statusTeq: 5, detalle: "CORRECTO UPD_COTIZACION_DET", logControlMsg: $"Paso 5: Se ejecutó {ProcedureName.pkg_Cotizacion}.UPD_COTIZACION_DET", tipoLog: "1");
            }
            else
            {
                response.flagRelaunch = 1;
                response.ErrorCode = 1;
                RegistrarTrazaDA(nroCotizacion: request.NroCotizacion, statusTeq: 2, detalle: $"Ha habido un error en el proceso // response => {JsonHelper.Serialize(response)}");
            }
        }

        private bool ProcessOption1And3(OracleConnection cn, OracleTransaction tran, string nroCotStr, UpdateStatusQuotationBM request, ref GenericResponseVM response)
        {
            RegistrarTrazaDA(request.NroCotizacion, 5, "Entro al proceso GCAA POR RANGO DE EDAD (entre opcion 1 y 3)");

            if (!RegistrarResultadoPaso("DeleteOldRangoEdad (Anulacion de tasas en BD)", DeleteOldRangoEdad(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response))
                return false;

            if (request.opcion == "1")
            {
                bool sinHastaTope = request.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones is not { Count: > 0 };
                bool sinExcesoTope = request.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones is not { Count: > 0 };

                if (sinHastaTope && sinExcesoTope)
                {
                    if (!RegistrarResultadoPaso("InsertNewRangoEdad_HastaTope", InsertNewRangoEdad_HastaTope(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response))
                        return false;
                }

                if (!RegistrarResultadoPaso("InsertNewRangoEdad", InsertNewRangoEdad(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                    || !RegistrarResultadoPaso("InsertNewRangoEdadExcedente", InsertNewRangoEdadExcedente(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response))
                {
                    return false;
                }
            }
            else // Opción 3
            {
                if (!RegistrarResultadoPaso("InsertNewRangoEdadxCategoria_HastaTope", InsertNewRangoEdadxCategoria_HastaTope(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                    || !RegistrarResultadoPaso("InsertNewRangoEdadxCategoria", InsertNewRangoEdadxCategoria(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                    || !RegistrarResultadoPaso("InsertNewRangoEdadxCategoriaExcedente", InsertNewRangoEdadxCategoriaExcedente(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response))
                {
                    return false;
                }
            }

            return RegistrarResultadoPaso("InsertDetalleCotizador", InsertDetalleCotizador(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response);
        }

        private bool ProcessOption2(OracleConnection cn, OracleTransaction tran, string nroCotStr, UpdateStatusQuotationBM request, ref GenericResponseVM response)
        {
            RegistrarTrazaDA(request.NroCotizacion, 5, "Entro al proceso GCAA POR CATEGORIA (opcion 2)");

            // Evaluación con cortocircuito: si un paso falla, los siguientes no se ejecutan en la BD
            return RegistrarResultadoPaso("DeleteOldRangoEdad", DeleteOldRangoEdad(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                && RegistrarResultadoPaso("InsertNewxCategoria_HastaTope", InsertNewxCategoria_HastaTope(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                && RegistrarResultadoPaso("InsertNewxCategoria", InsertNewxCategoria(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                && RegistrarResultadoPaso("InsertNewxCategoriaPonderada", InsertNewxCategoriaPonderada(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                && RegistrarResultadoPaso("InsertNewxCategoriaExcedente", InsertNewxCategoriaExcedente(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                && RegistrarResultadoPaso("InsertDetalleCotizador_CAT", InsertDetalleCotizador_CAT(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response);
        }

        private bool ProcessOption4(OracleConnection cn, OracleTransaction tran, string nroCotStr, UpdateStatusQuotationBM request, ref GenericResponseVM response)
        {
            RegistrarTrazaDA(request.NroCotizacion, 5, "Entro al proceso GCAA POR CATEGORIA (opcion 4)");

            if (!RegistrarResultadoPaso("DeleteOldRangoEdad", DeleteOldRangoEdad(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                || !RegistrarResultadoPaso("InsertNewxCategoriaMatriz", InsertNewxCategoriaMatriz(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                || !RegistrarResultadoPaso("InsertNewxCategoriaExcedentePONDERADA", InsertNewxCategoriaExcedentePONDERADA(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response))
            {
                return false;
            }

            string matriz = getValidarPolizaMatriz(nroCotStr);
            RegistrarTrazaDA(request.NroCotizacion, 5, $"Resultado de getValidarPolizaMatriz => {matriz} ");

            return matriz == "1"
                ? RegistrarResultadoPaso("InsertDetalleCotizador_CAT_MATRIZ", InsertDetalleCotizador_CAT_MATRIZ(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response)
                : RegistrarResultadoPaso("InsertDetalleCotizador_CAT", InsertDetalleCotizador_CAT(cn, tran, nroCotStr, request, ref response), request.NroCotizacion, response);
        }

        /// <summary>
        /// Registra la auditoría técnica del paso en Oracle y valida si la operación y la respuesta fueron exitosas.
        /// </summary>
        private bool RegistrarResultadoPaso(string nombrePaso, bool pasoOk, string nroCotizacion, GenericResponseVM response)
        {
            bool exitoso = pasoOk && response.ErrorCode == 0;
            RegistrarTrazaDA(nroCotizacion, 5, $"Resultado de {nombrePaso} => {exitoso} // {JsonHelper.Serialize(response)}");
            return exitoso;
        }

        private void ProcessBrokerValidation(OracleConnection cn, OracleTransaction tran, int nroCotInt, UpdateStatusQuotationBM request, ref GenericResponseVM response)
        {
            RegistrarTrazaDA(request.NroCotizacion, 5, "Entro en validacion 3 (Estado != RejectedStatusQuotationVL (11))");
            var brokers = new PolicyDA().GetPolizaEmitComer(nroCotInt, 1);

            if (brokers is not { Count: > 0 })
            {
                RegistrarTrazaDA(request.NroCotizacion, 2, "Recuperación de broker llego vacio");
                return;
            }

            RegistrarTrazaDA(request.NroCotizacion, 5, "Recuperación de broker exitoso");
            var primaryBroker = brokers[0];
            var validateBrokerData = new validateBrokerVL
            {
                P_SCLIENT = primaryBroker.SCLIENT
            };

            var flagBrokers = validateBroker(validateBrokerData);
            RegistrarTrazaDA(request.NroCotizacion, 5, $"Respuesta de la validación de Broker => {JsonHelper.Serialize(flagBrokers)}");

            if (primaryBroker.CANAL != "2015000002" && flagBrokers?.P_FLAG_BROKER != 1)
            {

                Entities.QuotationModel.BindingModel.BrokerBM[] broker =
                [
                    new()
                    {
                        Id = primaryBroker.CANAL,
                        ProductList =
                        [
                            new BrokerProductBM
                            {
                                Product = "1",
                                AuthorizedCommission = request.Comision
                            }
                        ]
                    }
                ];

                var data = new StatusChangeBM
                {
                    QuotationNumber = request.NroCotizacion,
                    Status = int.TryParse(request.Estado, out var parsedStatus) ? parsedStatus : 0,
                    User = request.UsuarioAprobador,
                    brokerList = broker
                };

                response = updateBroker(tran, cn, data);
                RegistrarTrazaDA(request.NroCotizacion, 5, $"Respuesta de la actualizacion de Broker => {JsonHelper.Serialize(response)}");
            }
        }
        #endregion

        private bool validateCoverList(List<CoberturaItemRequest> coberturasList)
        {
            bool flag = false;

            if (coberturasList != null)
            {
                if (coberturasList.Count > 0)
                {
                    flag = true;
                }
            }

            return flag;
        }

        private async Task insertCoversTechnicalVL(List<CoberturaItemRequest> coberturasList, UpdateStatusQuotationBM request, GenericResponseVM response)
        {
            try
            {
                if (coberturasList is { Count: > 0 })
                {
                    var bulkResponse = await InsertCoversTechnicalBulk(coberturasList, request).ConfigureAwait(false);
                    response.ErrorCode = bulkResponse.ErrorCode;
                    if (bulkResponse.ErrorMessageList is { Count: > 0 })
                    {
                        response.ErrorMessageList ??= [];
                        response.ErrorMessageList.AddRange(bulkResponse.ErrorMessageList);
                    }

                    RegistrarTrazaDA(
                        nroCotizacion: request.NroCotizacion,
                        statusTeq: response.ErrorCode == 0 ? 5 : 2,
                        detalle: $"FINALIZADO Insercion de coberturas a traves del BULK(insertCoversTechnicalVL) response => {JsonHelper.Serialize(response)}",
                        logControlMsg: "Paso 2: Se registraron coberturas en TBL_PD_COTIZACION_COVER.",
                        tipoLog: response.ErrorCode == 0 ? "1" : "3");
                }
            }
            catch (Exception ex)
            {
                response.ErrorCode = 1;
                response.ErrorMessageList ??= [];
                response.ErrorMessageList.Add(ex.ToString());
                RegistrarTrazaDA(nroCotizacion: request.NroCotizacion, statusTeq: 2, detalle: $"Error en insertCoversTechnicalVL => {ex.Message}", logControlMsg: $"{request.NroCotizacion} - Error Coberturas: {ex.Message}", tipoLog: "3");
            }
        }


        public GenericResponseVM InsCotizacionHis(UpdateStatusQuotationBM data, DbConnection connection, DbTransaction trx)
        {
            var response = new GenericResponseVM();

            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_Cotizacion + ".INS_COTIZA_HIS";

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ESTADO", OracleDbType.Varchar2, data.Estado, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, Convert.ToInt32(data.UsuarioAprobador), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, data.Comentario, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NGLOSS_COT", OracleDbType.Int32, null, ParameterDirection.Input)); // Mejora SCTR
                parameter.Add(new OracleParameter("P_SGLOSS_COT", OracleDbType.Varchar2, null, ParameterDirection.Input)); // Mejora SCTR

                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;

                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_MENSAJE);

                parameter.Add(new OracleParameter("P_DDATEAPROB", OracleDbType.Date, data.FechaAprobacion, ParameterDirection.Input)); // Mejora VIDA LEY
                parameter.Add(new OracleParameter("L_NTOPE_REM_EXC_AUT", OracleDbType.Decimal, data.RemMaxExcedente, ParameterDirection.Input));
                parameter.Add(new OracleParameter("L_NTOPE_AGE_EXC_AUT", OracleDbType.Decimal, data.EdadMaxExcedente, ParameterDirection.Input));

                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                response.Message = P_MENSAJE.Value.ToString();

                LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.pkg_Cotizacion + ".INS_COTIZA_HIS" + " . Response: " + JsonHelper.Serialize(response), "1");
            }
            catch (Exception ex)
            {
                response.ErrorCode = 1;
                response.Message = ex.ToString();
                LogControl.save("InsCotizacionHis", JsonHelper.Serialize(data), "2");
                LogControl.save("InsCotizacionHis", ex.ToString(), "3");
            }

            return response;

        }


        private GenericResponseVM ValidResponseUpdateStatusQuotation(DbConnection connection, DbTransaction trx, string quotationNumber)
        {
            var response = new GenericResponseVM();
            response.ErrorMessageList = new List<string>();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_Cotizacion + ".VAL_COTIZACION_COVER";

            try
            {

                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationNumber, ParameterDirection.Input));

                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;

                parameter.Add(P_MENSAJE);
                parameter.Add(P_COD_ERR);

                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                response.ErrorCode = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());

                LogControl.save("UpdateStatusQuotationVidaLey-" + quotationNumber, "Paso X - Se ejecutó: " + ProcedureName.pkg_Cotizacion + ".VAL_COTIZACION_COVER" + " . Response: " + JsonHelper.Serialize(response), "1");
            }
            catch (Exception ex)
            {
                response.ErrorCode = 3;
                response.ErrorMessageList.Add(ex.Message);
                LogControl.save("ValidResponseUpdateStatusQuotation-" + quotationNumber, JsonHelper.Serialize(quotationNumber), "2");
                LogControl.save("ValidResponseUpdateStatusQuotation-" + quotationNumber, ex.ToString(), "3");
            }

            return response;

        }



        // GCAA 24012024
        private bool InsertDetalleCotizador(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesaCotizacionRango;

            List<OracleParameter> parameter = new List<OracleParameter>();

            if (success)
            {
                try
                {
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, data.opcion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NUSERCODE_P", OracleDbType.Int32, Convert.ToInt32(data.UsuarioAprobador), ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TOPE", OracleDbType.Double, Convert.ToDouble(data.RemMaxExcedente), ParameterDirection.Input));


                    OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                    OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);

                    P_MENSAJE.Size = 4000;

                    parameter.Add(P_MENSAJE);
                    parameter.Add(P_COD_ESTADO);

                    this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                    response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());

                    if (response.ErrorCode != 0)
                    {
                        response.ErrorCode = 3;
                        response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                        success = false;
                    }

                    LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesaCotizacionRango + " . Response: " + JsonHelper.Serialize(response), "1");
                    //LogControl.save("InsertDetalleCotizador", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_DET_COTIZACION", "2");
                }
                catch (Exception ex)
                {
                    response.ErrorCode = 3;
                    response.ErrorMessageList.Add(ex.Message);
                    success = false;
                    LogControl.save("InsertDetalleCotizador-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                    LogControl.save("InsertDetalleCotizador-" + data.NroCotizacion, ex.ToString(), "3");
                }
            }


            return success;

        }

        // GCAA 24012024
        private bool DeleteOldRangoEdad(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            List<OracleParameter> parameter = new List<OracleParameter>();

            if (success)
            {
                try
                {
                    parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 1, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                    OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                    OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                    OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                    P_MENSAJE.Size = 4000;

                    parameter.Add(P_MENSAJE);
                    parameter.Add(P_COD_ESTADO);
                    parameter.Add(P_ORDER);

                    this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                    response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                    response.Order = Convert.ToInt32(P_ORDER.Value.ToString());

                    if (response.ErrorCode != 0)
                    {
                        response.ErrorCode = 3;
                        response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                        success = false;
                    }

                    LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                    //LogControl.save("DeleteOldRangoEdad", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                }
                catch (Exception ex)
                {
                    response.ErrorCode = 3;
                    response.ErrorMessageList.Add(ex.Message);
                    success = false;
                    LogControl.save("DeleteOldRangoEdad-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                    LogControl.save("DeleteOldRangoEdad-" + data.NroCotizacion, ex.ToString(), "3");
                }
            }
            return success;
        }

        public bool update_table_peso(int quotationNumber)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            List<OracleParameter> parameter = new List<OracleParameter>();
            var response = new WSPlataforma.Entities.PolicyModel.ViewModel.ErrorCode();
            OracleDataReader odr = null;

            if (success)
            {
                try
                {
                    parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 4, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationNumber, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 0, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                    OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                    OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                    OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                    P_MENSAJE.Size = 4000;

                    parameter.Add(P_MENSAJE);
                    parameter.Add(P_COD_ESTADO);
                    parameter.Add(P_ORDER);

                    odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                    response.P_COD_ERR = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                    // response.Order = Convert.ToInt32(P_ORDER.Value.ToString());

                    if (response.P_COD_ERR != 0)
                    {
                        response.P_COD_ERR = 3;
                        response.P_MESSAGE = P_MENSAJE.Value.ToString();
                        success = false;
                    }

                    LogControl.save("UpdateStatusQuotationVidaLey-" + quotationNumber, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                }
                catch (Exception ex)
                {
                    response.P_COD_ERR = 1;
                    response.P_MESSAGE = ex.Message.ToString();
                    success = false;
                    LogControl.save("update_table_peso-" + quotationNumber, JsonHelper.Serialize(ex.Message.ToString()), "2");
                    LogControl.save("update_table_peso-" + quotationNumber, ex.ToString(), "3");
                }
                finally
                {
                    ELog.CloseConnection(odr);
                }
            }
            return success;
        }

        // GCAA 27072024
        private bool InsertNewRangoEdad_HastaTope(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasRangoEdad.Count(); i++)
            {
                if (data.tasasPlanillasPrimasRangoEdad[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 2, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, data.tasasPlanillasPrimasRangoEdad[i].rango_edad, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasRangoEdad[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);


                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);

                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());


                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewRangoEdad-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewRangoEdad-" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }

        // GCAA 24012024
        private bool InsertNewRangoEdad(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones.Count(); i++)
            {
                if (data.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 2, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, data.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones[i].rango_edad, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);


                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);

                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());


                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                            //LogControl.save("InsertNewRangoEdad", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewRangoEdad" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewRangoEdad" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }

        // GCAA 24012024
        private bool InsertNewRangoEdadExcedente(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones.Count(); i++)
            {
                if (data.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 2, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, data.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones[i].rango_edad, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));


                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);


                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);

                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());

                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                            //LogControl.save("InsertNewRangoEdadExcedente", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewRangoEdadExcedente-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewRangoEdadExcedente-" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }
        // GCAA 24072024
        private bool InsertNewRangoEdadxCategoria_HastaTope(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasRangoEdadCodigoCategoria.Count(); i++)
            {
                if (data.tasasPlanillasPrimasRangoEdadCodigoCategoria[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, data.tasasPlanillasPrimasRangoEdadCodigoCategoria[i].rango_edad, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.tasasPlanillasPrimasRangoEdadCodigoCategoria[i].codigoCategoria, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasRangoEdadCodigoCategoria[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));



                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);


                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());

                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                            //LogControl.save("InsertNewRangoEdadxCategoria", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewRangoEdadxCategoria-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewRangoEdadxCategoria-" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }

        // GCAA 24012024
        private bool InsertNewRangoEdadxCategoria(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones.Count(); i++)
            {
                if (data.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, data.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones[i].rango_edad, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones[i].codigoCategoria, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));



                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);


                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());

                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            //LogControl.save("InsertNewRangoEdadxCategoria", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewRangoEdadxCategoria-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewRangoEdadxCategoria-" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }

        // GCAA 24012024
        private bool InsertNewRangoEdadxCategoriaExcedente(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones.Count(); i++)
            {
                if (data.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, data.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones[i].rango_edad, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones[i].codigoCategoria, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, response.Order, ParameterDirection.Input));



                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);

                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());

                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                            //LogControl.save("InsertNewRangoEdadxCategoriaExcedente", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewRangoEdadxCategoriaExcedente-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewRangoEdadxCategoriaExcedente-" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }

        // GCAA 24072024
        private bool InsertNewxCategoria_HastaTope(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasCategoriaTrabajador.Count(); i++)
            {
                if (data.tasasPlanillasPrimasCategoriaTrabajador[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.tasasPlanillasPrimasCategoriaTrabajador[i].codigoCategoria, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasCategoriaTrabajador[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);


                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);


                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());



                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                            //LogControl.save("InsertNewxCategoria", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewxCategoria-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewxCategoria-" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;
        }

        // GCAA 24012024
        private bool InsertNewxCategoria(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones.Count(); i++)
            {
                if (data.tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones[i].codigoCategoria, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);


                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);


                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());



                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                            //LogControl.save("InsertNewxCategoria", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewxCategoria-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewxCategoria-" + data.NroCotizacion, ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }
        private bool InsertNewxCategoriaPonderada(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.TasasPorCategoriaList.Count(); i++)
            {

                List<OracleParameter> parameter = new List<OracleParameter>();

                if (success)
                {
                    try
                    {
                        parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.TasasPorCategoriaList[i].CodigoCategoria, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.TasasPorCategoriaList[i].TasaNeta, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                        OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                        OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                        OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);


                        P_MENSAJE.Size = 4000;

                        parameter.Add(P_MENSAJE);
                        parameter.Add(P_COD_ESTADO);
                        parameter.Add(P_ORDER);


                        this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                        response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                        response.Order = Convert.ToInt32(P_ORDER.Value.ToString());



                        if (response.ErrorCode != 0)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                            success = false;
                        }

                        LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_ProcesasNewRango + " . Response: " + JsonHelper.Serialize(response), "1");
                        //LogControl.save("InsertNewxCategoria", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                    }
                    catch (Exception ex)
                    {
                        response.ErrorCode = 3;
                        response.ErrorMessageList.Add(ex.Message);
                        success = false;
                        LogControl.save("InsertNewxCategoria-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                        LogControl.save("InsertNewxCategoria-" + data.NroCotizacion, ex.ToString(), "3");
                    }
                }

            }

            return success;

        }
        // GCAA 24012024
        private bool InsertNewxCategoriaMatriz(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            //for (int i = 0; i < data.TasasPorCategoriaList.Count(); i++)
            // {
            List<OracleParameter> parameter = new List<OracleParameter>();

            if (success)
            {
                try
                {
                    parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 5, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                    //  parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.TasasPorCategoriaList[i].CodigoCategoria, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                    //parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.TasasPorCategoriaList[i].TasaNeta, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.TasasPorCategoriaList[0].TasaNeta, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, response.Order, ParameterDirection.Input));

                    OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                    OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                    OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                    P_MENSAJE.Size = 4000;

                    parameter.Add(P_MENSAJE);
                    parameter.Add(P_COD_ESTADO);
                    parameter.Add(P_ORDER);


                    this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                    response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                    response.Order = Convert.ToInt32(P_ORDER.Value.ToString());

                    if (response.ErrorCode != 0)
                    {
                        response.ErrorCode = 3;
                        response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                        success = false;
                    }

                    LogControl.save("InsertNewxCategoriaMatriz", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                }
                catch (Exception ex)
                {
                    response.ErrorCode = 3;
                    response.ErrorMessageList.Add(ex.Message);
                    success = false;
                    LogControl.save("InsertNewxCategoriaMatriz", JsonHelper.Serialize(data), "2");
                    LogControl.save("InsertNewxCategoriaMatriz", ex.ToString(), "3");
                }
            }

            // }

            return success;

        }

        // GCAA 24012024
        private bool InsertNewxCategoriaExcedente(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones.Count(); i++)
            {
                if (data.tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones[i].descripcion == "Tasa Comercial Mensual")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones[i].codigoCategoria, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones[i].valor, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, response.Order, ParameterDirection.Input));

                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);

                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());


                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("InsertNewxCategoriaExcedente", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewxCategoriaExcedente", JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewxCategoriaExcedente", ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }

        private bool InsertNewxCategoriaExcedentePONDERADA(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            for (int i = 0; i < data.TasasPorCategoriaList.Count(); i++)
            {
                if (data.TasasPorCategoriaList[i].CodigoCategoria != "1" && data.TasasPorCategoriaList[i].CodigoCategoria != "2" && data.TasasPorCategoriaList[i].CodigoCategoria != "3")
                {
                    List<OracleParameter> parameter = new List<OracleParameter>();

                    if (success)
                    {
                        try
                        {
                            parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 3, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, data.TasasPorCategoriaList[i].CodigoCategoria, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Double, data.TasasPorCategoriaList[i].TasaNeta, ParameterDirection.Input));
                            parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, response.Order, ParameterDirection.Input));

                            OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                            OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                            OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                            P_MENSAJE.Size = 4000;

                            parameter.Add(P_MENSAJE);
                            parameter.Add(P_COD_ESTADO);
                            parameter.Add(P_ORDER);

                            this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                            response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                            response.Order = Convert.ToInt32(P_ORDER.Value.ToString());


                            if (response.ErrorCode != 0)
                            {
                                response.ErrorCode = 3;
                                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                                success = false;
                            }

                            LogControl.save("InsertNewxCategoriaExcedente", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_NEW_RANGO", "2");
                        }
                        catch (Exception ex)
                        {
                            response.ErrorCode = 3;
                            response.ErrorMessageList.Add(ex.Message);
                            success = false;
                            LogControl.save("InsertNewxCategoriaExcedente", JsonHelper.Serialize(data), "2");
                            LogControl.save("InsertNewxCategoriaExcedente", ex.ToString(), "3");
                        }
                    }
                }
            }

            return success;

        }

        // GCAA 24012024
        private bool InsertDetalleCotizador_CAT(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesaCotizacionCategoria;

            List<OracleParameter> parameter = new List<OracleParameter>();

            if (success)
            {
                try
                {
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, data.opcion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NUSERCODE_P", OracleDbType.Int32, Convert.ToInt32(data.UsuarioAprobador), ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TOPE", OracleDbType.Double, Convert.ToDouble(data.RemMaxExcedente), ParameterDirection.Input));

                    OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                    OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);

                    P_MENSAJE.Size = 4000;

                    parameter.Add(P_MENSAJE);
                    parameter.Add(P_COD_ESTADO);

                    this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                    response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());

                    if (response.ErrorCode != 0)
                    {
                        response.ErrorCode = 3;
                        response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                        success = false;
                    }

                    LogControl.save("InsertDetalleCotizador_CAT", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_DET_COTIZACION_CAT", "2");
                }
                catch (Exception ex)
                {
                    response.ErrorCode = 3;
                    response.ErrorMessageList.Add(ex.Message);
                    success = false;
                    LogControl.save("InsertDetalleCotizador_CAT", JsonHelper.Serialize(data), "2");
                    LogControl.save("InsertDetalleCotizador_CAT", ex.ToString(), "3");
                }
            }


            return success;

        }

        private bool InsertDetalleCotizador_CAT_MATRIZ(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_ProcesaCotizacionCategoriaPonderada;


            List<OracleParameter> parameter = new List<OracleParameter>();

            if (success)
            {
                try
                {
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, data.opcion, ParameterDirection.Input));

                    OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                    OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);

                    P_MENSAJE.Size = 4000;

                    parameter.Add(P_MENSAJE);
                    parameter.Add(P_COD_ESTADO);

                    this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                    response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());

                    if (response.ErrorCode != 0)
                    {
                        response.ErrorCode = 3;
                        response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                        success = false;
                    }

                    LogControl.save("InsertDetalleCotizador_CAT_MATRIZ", "Paso X: Se ejecutó " + ProcedureName.pkg_Cotizacion + ".PD_PROCESA_DET_COTIZACION_CAT_MAT", "2");
                }
                catch (Exception ex)
                {
                    response.ErrorCode = 3;
                    response.ErrorMessageList.Add(ex.Message);
                    success = false;
                    LogControl.save("InsertDetalleCotizador_CAT_MATRIZ", JsonHelper.Serialize(data), "2");
                    LogControl.save("InsertDetalleCotizador_CAT_MATRIZ", ex.ToString(), "3");
                }
            }


            return success;

        }

        // GCAA 15042024
        private bool UpdateEstadoCabecera(DbConnection connection, DbTransaction trx, string quotationNumber, UpdateStatusQuotationBM data, ref GenericResponseVM response)
        {
            bool success = true;
            string storeprocedure = ProcedureName.sp_UpdateEstadoCotizador;

            List<OracleParameter> parameter = new List<OracleParameter>();

            if (success)
            {
                try
                {
                    int opcion = 0;
                    opcion = (data.opcion == "" || data.opcion is null) ? 0 : Convert.ToInt32(data.opcion);


                    parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, opcion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));

                    OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                    OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                    P_MENSAJE.Size = 4000;

                    parameter.Add(P_MENSAJE);
                    parameter.Add(P_COD_ESTADO);

                    this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                    response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());

                    if (response.ErrorCode != 0)
                    {
                        response.ErrorCode = 3;
                        response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                        success = false;
                    }

                    LogControl.save("UpdateStatusQuotationVidaLey-" + data.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_UpdateEstadoCotizador + " . Response: " + JsonHelper.Serialize(response), "1");
                }
                catch (Exception ex)
                {
                    response.ErrorCode = 3;
                    response.ErrorMessageList.Add(ex.Message);
                    success = false;
                    LogControl.save("UpdateEstadoCabecera-" + data.NroCotizacion, JsonHelper.Serialize(data), "2");
                    LogControl.save("UpdateEstadoCabecera-" + data.NroCotizacion, ex.ToString(), "3");
                }
            }
            return success;
        }

        public QuotationRequestDM ReadInfoQuotationDM(int nroCotizacion)
        {
            QuotationRequestDM quotationRequestDM = new QuotationRequestDM();

            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.sp_LeerData;

            OracleDataReader dr = null;
            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                string[] arrayCursor = { "C_TABLE_COT", "C_TABLE_PLL_ACT", "C_TABLE_TASA_PR" };
                OracleParameter C_CAB = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_PLANILLA = new OracleParameter(arrayCursor[1], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_TASAS = new OracleParameter(arrayCursor[2], OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_CAB);
                parameter.Add(C_PLANILLA);
                parameter.Add(C_TASAS);


                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, arrayCursor, parameter);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        QuotationRequestDMHeader header = new QuotationRequestDMHeader();
                        header.NUM_COTIZACION = dr["NUM_COTIZACION"] == DBNull.Value ? 0 : Convert.ToInt32(dr["NUM_COTIZACION"].ToString());
                        //header.TAZA_PROPUESTA = dr["TASA_PROPUESTA"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TASA_PROPUESTA"].ToString());
                        header.COD_BROKER = dr["COD_BROKER"] == DBNull.Value ? 0 : Convert.ToInt32(dr["COD_BROKER"].ToString());
                        header.DES_BROKER = dr["DES_BROKER"] == DBNull.Value ? "" : Convert.ToString(dr["DES_BROKER"].ToString());
                        header.COD_CONTRATANTE = dr["COD_CONTRATANTE"] == DBNull.Value ? "" : dr["COD_CONTRATANTE"].ToString();
                        header.DES_CONTRATANTE = dr["DES_CONTRATANTE"] == DBNull.Value ? "" : Convert.ToString(dr["DES_CONTRATANTE"].ToString());
                        header.COD_ACT_TEC = dr["COD_ACT_TEC"] == DBNull.Value ? "" : (dr["COD_ACT_TEC"].ToString());
                        header.DES_ACT_TEC = dr["DES_ACT_TEC"] == DBNull.Value ? "" : Convert.ToString(dr["DES_ACT_TEC"].ToString());
                        header.COD_ACT_TEC_ASOC = dr["COD_ACT_TEC_ASOC"] == DBNull.Value ? "" : (dr["COD_ACT_TEC_ASOC"].ToString());
                        header.DES_ACT_TEC_ASOC = dr["DES_ACT_TEC_ASOC"] == DBNull.Value ? "" : Convert.ToString(dr["DES_ACT_TEC_ASOC"].ToString());
                        header.INI_VIG = dr["INI_VIG"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(dr["INI_VIG"].ToString());
                        header.FIN_VIG = dr["FIN_VIG"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(dr["FIN_VIG"].ToString());
                        header.COD_PLAN = dr["COD_PLAN"] == DBNull.Value ? 0 : Convert.ToInt32(dr["COD_PLAN"].ToString());
                        header.COD_USUARIO = dr["COD_USUARIO"] == DBNull.Value ? 0 : Convert.ToInt32(dr["COD_USUARIO"].ToString());
                        header.FEC_ENVIO = dr["FEC_ENVIO"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(dr["FEC_ENVIO"].ToString());
                        header.COMENTARIO = dr["COMENTARIO"] == DBNull.Value ? "" : Convert.ToString(dr["COMENTARIO"].ToString());
                        header.TIPO_COT = dr["TIPO_COT"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TIPO_COT"].ToString());
                        header.PROC_TYPE = dr["PROC_TYPE"] == DBNull.Value ? "" : Convert.ToString(dr["PROC_TYPE"]);
                        header.DAY_ALLOWED = dr["DAY_ALLOWED"] == DBNull.Value ? null : dr["DAY_ALLOWED"];
                        header.TOPE_REM_EXC = dr["TOPE_REM_EXC"] == DBNull.Value ? 0 : Convert.ToDouble(dr["TOPE_REM_EXC"].ToString());
                        header.TOPE_REM_AGE = dr["TOPE_REM_AGE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TOPE_REM_AGE"].ToString());
                        header.DES_TIPO_COT = dr["DES_TIPO_COT"] == DBNull.Value ? "" : Convert.ToString(dr["DES_TIPO_COT"].ToString());
                        header.MES_FREQ_PAGO = dr["MES_FREQ_PAGO"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MES_FREQ_PAGO"].ToString());
                        header.PRI_MIN = dr["PRI_MIN"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PRI_MIN"].ToString());
                        header.NUM_POLICY = dr["NUM_POLICY"] == DBNull.Value ? "" : dr["NUM_POLICY"].ToString();
                        header.PRI_PREV = dr["PRI_PREV"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PRI_PREV"].ToString());
                        header.TIPO_ENDOSO = dr["TIPO_ENDOSO"] == DBNull.Value ? "" : dr["TIPO_ENDOSO"].ToString();
                        header.NUM_TRAMITE = dr["NUM_TRAMITE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["NUM_TRAMITE"].ToString());
                        header.SEGMENTO = dr["NCLIENT_SEG"] == DBNull.Value ? "" : dr["NCLIENT_SEG"].ToString();
                        header.SLA = dr["NTIEMPO_TOTAL_SLA"] == DBNull.Value ? "" : dr["NTIEMPO_TOTAL_SLA"].ToString();
                        header.RATE_TYPE = dr["RATE_TYPE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["RATE_TYPE"].ToString()); //Tipo de tasa VL
                        header.PAYROLLAMOUNT = dr["PAYROLLAMOUNT"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PAYROLLAMOUNT"].ToString()); //EAER - Gestion Tramite
                        header.COMISION = dr["COMISION"] == DBNull.Value ? 0 : Convert.ToDouble(dr["COMISION"].ToString());
                        header.FRECUENCY_PRE = dr["FRECUENCY_PRE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["FRECUENCY_PRE"].ToString()); // JDD Endosos 20220930
                        header.PREMIUM_MN_ENDOSO = dr["PREMIUM_MN_ENDOSO"] == DBNull.Value ? 0 : Convert.ToDouble(dr["PREMIUM_MN_ENDOSO"].ToString()); // JDD Endosos 20220930
                        header.NID_PROC = dr["NID_PROC"] == DBNull.Value ? "" : Convert.ToString(dr["NID_PROC"].ToString()); //AVS - ANULACION
                        quotationRequestDM.Header = header;

                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        QuotationRequestDMDetail det = new QuotationRequestDMDetail();
                        //det.ID_REG = dr["ID_REG"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ID_REG"].ToString());
                        det.NOMBRE = dr["NOMBRE"] == DBNull.Value ? "" : Convert.ToString(dr["NOMBRE"].ToString());
                        det.APE_PAT = dr["APE_PAT"] == DBNull.Value ? "" : Convert.ToString(dr["APE_PAT"].ToString());
                        det.APE_NAT = dr["APE_NAT"] == DBNull.Value ? "" : Convert.ToString(dr["APE_NAT"].ToString());
                        det.TIPO_DOC = dr["TIPO_DOC"] == DBNull.Value ? "" : Convert.ToString(dr["TIPO_DOC"].ToString());
                        det.NUM_DOCUMENTO = dr["NUM_DOCUMENTO"] == DBNull.Value ? "" : Convert.ToString(dr["NUM_DOCUMENTO"].ToString());
                        det.FEC_NACIMIENTO = dr["FEC_NACIMIENTO"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(dr["FEC_NACIMIENTO"].ToString());
                        det.GENERO = dr["GENERO"] == DBNull.Value ? "" : Convert.ToString(dr["GENERO"].ToString());
                        det.REMUNERACION = dr["REMUNERACION"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["REMUNERACION"].ToString());
                        det.TIPO_TRABAJADOR = dr["TIPO_TRABAJADOR"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TIPO_TRABAJADOR"].ToString());
                        det.DES_TRABAJADOR = dr["DES_TRABAJADOR"] == DBNull.Value ? "" : Convert.ToString(dr["DES_TRABAJADOR"].ToString());
                        det.SEDE = dr["SEDE"] == DBNull.Value ? "" : Convert.ToString(dr["SEDE"].ToString());
                        det.PAIS_NACIMIENTO = dr["PAIS_NACIMIENTO"] == DBNull.Value ? "" : Convert.ToString(dr["PAIS_NACIMIENTO"].ToString());
                        det.STATUS = dr["STATUS"] == DBNull.Value ? "" : Convert.ToString(dr["STATUS"].ToString());
                        det.RANGO_EDAD = dr["RANGO_EDAD"] == DBNull.Value ? "" : Convert.ToString(dr["RANGO_EDAD"].ToString()); // GCAA 27/10/2023
                        quotationRequestDM.Detail.Add(det);
                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        QuotationRequestDMDetailTasas dtTasa = new QuotationRequestDMDetailTasas();
                        dtTasa.DES_MODULEC = dr["DES_MODULEC"] == DBNull.Value ? "" : Convert.ToString(dr["DES_MODULEC"].ToString());
                        dtTasa.TASA_PROPUESTA = dr["TASA_PROPUESTA"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TASA_PROPUESTA"].ToString());
                        dtTasa.RANGO_EDAD = dr["RANGO_EDAD"] == DBNull.Value ? "" : Convert.ToString(dr["RANGO_EDAD"].ToString()); // GCAA 27/10/2023
                        dtTasa.NTYPE_PROCESO = dr["TIPO_PROCESO"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TIPO_PROCESO"].ToString()); // GCAA 20052024
                        dtTasa.CATEGORIA_ID = dr["CATEGORIAID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CATEGORIAID"].ToString());// GCAA 20052024
                        quotationRequestDM.DetailTasas.Add(dtTasa);
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("ReadInfoQuotationDM", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return quotationRequestDM;
        }

        public GenericResponseVM DeleteQuotationCover(int idCotizacion)
        {
            var response = new GenericResponseVM();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.pkg_Cotizacion + ".DEL_COTIZACION_COVER";
                        cmd.CommandType = CommandType.StoredProcedure;


                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, idCotizacion, ParameterDirection.Input));

                        var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                        var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);

                        P_MESSAGE.Size = 200;

                        cmd.Parameters.Add(P_MESSAGE);
                        cmd.Parameters.Add(P_COD_ERR);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        response.MessageError = P_MESSAGE.Value.ToString();
                        response.ErrorCode = 0; // Convert.ToInt32(P_COD_ERR.Value.ToString());

                        dr.Close();

                        LogControl.save("UpdateStatusQuotationVidaLey-" + idCotizacion, "Paso X - Se ejecutó: " + ProcedureName.pkg_Cotizacion + ".DEL_COTIZACION_COVER" + " . Response: " + JsonHelper.Serialize(response), "1");
                    }
                    catch (Exception ex)
                    {
                        response.MessageError = ex.ToString();
                        response.ErrorCode = 1;
                        LogControl.save("DeleteQuotationCover-" + idCotizacion, "Paso 1: Error => " + Environment.NewLine + ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return response;
        }

        public string GetCodeuserByUsername(string username)
        {
            var usercode = string.Empty;

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleQA")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_ValidaUsuario;
                        cmd.CommandType = CommandType.StoredProcedure;


                        cmd.Parameters.Add(new OracleParameter("P_SUSERNAME", OracleDbType.Varchar2, username, ParameterDirection.Input));

                        var P_SUSERCODE = new OracleParameter("P_SUSERCODE", OracleDbType.Varchar2, null, ParameterDirection.Output);
                        P_SUSERCODE.Size = 100;

                        cmd.Parameters.Add(P_SUSERCODE);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        usercode = P_SUSERCODE.Value.ToString();

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        usercode = string.Empty;
                        LogControl.save("GetCodeuserByUsername", "Paso 1: Error => " + Environment.NewLine + ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return usercode;
        }

        public QuotationByPolicyVM GetQuotationByPolicy(int npolicy)
        {
            QuotationByPolicyVM response = new QuotationByPolicyVM();

            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.sp_InfoCotPoliza;

            OracleDataReader dr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_POLICY", OracleDbType.Int32, npolicy, ParameterDirection.Input));
                string[] arrayCursor = { "C_TABLE_COT", "C_TABLE_COT_DET", "C_TABLE_COT_COMER" };
                OracleParameter C_CAB = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_DET = new OracleParameter(arrayCursor[1], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_COMER = new OracleParameter(arrayCursor[2], OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_CAB);
                parameter.Add(C_DET);
                parameter.Add(C_COMER);

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, arrayCursor, parameter);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        QuotationByPolicyHeaderVM quotationByPolicyHeaderVM = new QuotationByPolicyHeaderVM();
                        quotationByPolicyHeaderVM.P_SCLIENT = dr["P_SCLIENT"] == DBNull.Value ? string.Empty : dr["P_SCLIENT"].ToString();
                        quotationByPolicyHeaderVM.P_NCURRENCY = dr["P_NCURRENCY"] == DBNull.Value ? string.Empty : dr["P_NCURRENCY"].ToString();
                        quotationByPolicyHeaderVM.P_NBRANCH = dr["P_NBRANCH"] == DBNull.Value ? string.Empty : dr["P_NBRANCH"].ToString();
                        quotationByPolicyHeaderVM.P_DSTARTDATE = dr["P_DSTARTDATE"] == DBNull.Value ? string.Empty : dr["P_DSTARTDATE"].ToString();
                        quotationByPolicyHeaderVM.P_DEXPIRDAT = dr["P_DEXPIRDAT"] == DBNull.Value ? string.Empty : dr["P_DEXPIRDAT"].ToString();
                        quotationByPolicyHeaderVM.P_NIDCLIENTLOCATION = dr["P_NIDCLIENTLOCATION"] == DBNull.Value ? string.Empty : dr["P_NIDCLIENTLOCATION"].ToString();
                        quotationByPolicyHeaderVM.P_SCOMMENT = dr["P_SCOMMENT"] == DBNull.Value ? string.Empty : dr["P_SCOMMENT"].ToString();
                        quotationByPolicyHeaderVM.P_SRUTA = dr["P_SRUTA"] == DBNull.Value ? string.Empty : dr["P_SRUTA"].ToString();
                        quotationByPolicyHeaderVM.P_NUSERCODE = dr["P_NUSERCODE"] == DBNull.Value ? string.Empty : dr["P_NUSERCODE"].ToString();
                        quotationByPolicyHeaderVM.P_NACT_MINA = dr["P_NACT_MINA"] == DBNull.Value ? string.Empty : dr["P_NACT_MINA"].ToString();
                        quotationByPolicyHeaderVM.P_NTIP_RENOV = dr["P_NTIP_RENOV"] == DBNull.Value ? string.Empty : dr["P_NTIP_RENOV"].ToString();
                        quotationByPolicyHeaderVM.P_NPAYFREQ = dr["P_NPAYFREQ"] == DBNull.Value ? string.Empty : dr["P_NPAYFREQ"].ToString();
                        quotationByPolicyHeaderVM.P_SCOD_ACTIVITY_TEC = dr["P_SCOD_ACTIVITY_TEC"] == DBNull.Value ? string.Empty : dr["P_SCOD_ACTIVITY_TEC"].ToString();
                        quotationByPolicyHeaderVM.P_SCOD_CIUU = dr["P_SCOD_CIUU"] == DBNull.Value ? string.Empty : dr["P_SCOD_CIUU"].ToString();
                        quotationByPolicyHeaderVM.P_NTIP_NCOMISSION = dr["P_NTIP_NCOMISSION"] == DBNull.Value ? string.Empty : dr["P_NTIP_NCOMISSION"].ToString();
                        quotationByPolicyHeaderVM.P_NPRODUCT = dr["P_NPRODUCT"] == DBNull.Value ? string.Empty : dr["P_NPRODUCT"].ToString();
                        quotationByPolicyHeaderVM.P_NCOMISION_SAL_PR = dr["P_NCOMISION_SAL_PR"] == DBNull.Value ? string.Empty : dr["P_NCOMISION_SAL_PR"].ToString();
                        quotationByPolicyHeaderVM.P_DSTARTDATE_ASE = dr["P_DSTARTDATE_ASE"] == DBNull.Value ? string.Empty : dr["P_DSTARTDATE_ASE"].ToString();
                        quotationByPolicyHeaderVM.P_DEXPIRDAT_ASE = dr["P_DEXPIRDAT_ASE"] == DBNull.Value ? string.Empty : dr["P_DEXPIRDAT_ASE"].ToString();
                        quotationByPolicyHeaderVM.P_NCOMPANY_LNK = dr["P_NCOMPANY_LNK"] == DBNull.Value ? string.Empty : dr["P_NCOMPANY_LNK"].ToString();
                        quotationByPolicyHeaderVM.P_SCOTIZA_LNK = dr["P_SCOTIZA_LNK"] == DBNull.Value ? string.Empty : dr["P_SCOTIZA_LNK"].ToString();
                        quotationByPolicyHeaderVM.P_NIDPLAN = dr["P_NIDPLAN"] == DBNull.Value ? string.Empty : dr["P_NIDPLAN"].ToString();

                        response.Header = quotationByPolicyHeaderVM;
                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        QuotationByPolicyDetailVM quotationByPolicyDetailVM = new QuotationByPolicyDetailVM();
                        quotationByPolicyDetailVM.P_NPRODUCT = dr["P_NPRODUCT"] == DBNull.Value ? string.Empty : dr["P_NPRODUCT"].ToString();
                        quotationByPolicyDetailVM.P_NMODULEC = dr["P_NMODULEC"] == DBNull.Value ? string.Empty : dr["P_NMODULEC"].ToString();
                        quotationByPolicyDetailVM.P_NTOTAL_TRABAJADORES = dr["P_NTOTAL_TRABAJADORES"] == DBNull.Value ? string.Empty : dr["P_NTOTAL_TRABAJADORES"].ToString();
                        quotationByPolicyDetailVM.P_NMONTO_PLANILLA = dr["P_NMONTO_PLANILLA"] == DBNull.Value ? string.Empty : dr["P_NMONTO_PLANILLA"].ToString();
                        quotationByPolicyDetailVM.P_NTASA_CALCULADA = dr["P_NTASA_CALCULADA"] == DBNull.Value ? string.Empty : dr["P_NTASA_CALCULADA"].ToString();
                        quotationByPolicyDetailVM.P_NTASA_PROP = dr["P_NTASA_PROP"] == DBNull.Value ? string.Empty : dr["P_NTASA_PROP"].ToString();
                        quotationByPolicyDetailVM.P_NPREMIUM_MENSUAL = dr["P_NPREMIUM_MENSUAL"] == DBNull.Value ? string.Empty : dr["P_NPREMIUM_MENSUAL"].ToString();
                        quotationByPolicyDetailVM.P_NPREMIUM_MIN = dr["P_NPREMIUM_MIN"] == DBNull.Value ? string.Empty : dr["P_NPREMIUM_MIN"].ToString();
                        quotationByPolicyDetailVM.P_NPREMIUM_MIN_PR = dr["P_NPREMIUM_MIN_PR"] == DBNull.Value ? string.Empty : dr["P_NPREMIUM_MIN_PR"].ToString();
                        quotationByPolicyDetailVM.P_NPREMIUM_END = dr["P_NPREMIUM_END"] == DBNull.Value ? string.Empty : dr["P_NPREMIUM_END"].ToString();
                        quotationByPolicyDetailVM.P_NSUM_PREMIUMN = dr["P_NSUM_PREMIUMN"] == DBNull.Value ? string.Empty : dr["P_NSUM_PREMIUMN"].ToString();
                        quotationByPolicyDetailVM.P_NSUM_IGV = dr["P_NSUM_IGV"] == DBNull.Value ? string.Empty : dr["P_NSUM_IGV"].ToString();
                        quotationByPolicyDetailVM.P_NSUM_PREMIUM = dr["P_NSUM_PREMIUM"] == DBNull.Value ? string.Empty : dr["P_NSUM_PREMIUM"].ToString();
                        quotationByPolicyDetailVM.P_NUSERCODE = dr["P_NUSERCODE"] == DBNull.Value ? string.Empty : dr["P_NUSERCODE"].ToString();
                        quotationByPolicyDetailVM.P_NRATE = dr["P_NRATE"] == DBNull.Value ? string.Empty : dr["P_NRATE"].ToString();
                        quotationByPolicyDetailVM.P_NDISCOUNT = dr["P_NDISCOUNT"] == DBNull.Value ? string.Empty : dr["P_NDISCOUNT"].ToString();
                        quotationByPolicyDetailVM.P_NACTIVITYVARIACTION = dr["P_NACTIVITYVARIACTION"] == DBNull.Value ? string.Empty : dr["P_NACTIVITYVARIACTION"].ToString();
                        quotationByPolicyDetailVM.P_DEFFECDATE = dr["P_DEFFECDATE"] == DBNull.Value ? string.Empty : dr["P_DEFFECDATE"].ToString();
                        quotationByPolicyDetailVM.P_FLAG = dr["P_FLAG"] == DBNull.Value ? string.Empty : dr["P_FLAG"].ToString();

                        response.Detail.Add(quotationByPolicyDetailVM);
                    }
                    dr.NextResult();

                    while (dr.Read())
                    {
                        QuotationByPolicyComerVM quotationByPolicyComerVM = new QuotationByPolicyComerVM();
                        quotationByPolicyComerVM.P_NID_COTIZACION = dr["P_NID_COTIZACION"] == DBNull.Value ? string.Empty : dr["P_NID_COTIZACION"].ToString();
                        quotationByPolicyComerVM.P_NIDTYPECHANNEL = dr["P_NIDTYPECHANNEL"] == DBNull.Value ? string.Empty : dr["P_NIDTYPECHANNEL"].ToString();
                        quotationByPolicyComerVM.P_NINTERMED = dr["P_NINTERMED"] == DBNull.Value ? string.Empty : dr["P_NINTERMED"].ToString();
                        quotationByPolicyComerVM.P_SCLIENT_COMER = dr["P_SCLIENT_COMER"] == DBNull.Value ? string.Empty : dr["P_SCLIENT_COMER"].ToString();
                        quotationByPolicyComerVM.P_NCOMISION_SAL = dr["P_NCOMISION_SAL"] == DBNull.Value ? string.Empty : dr["P_NCOMISION_SAL"].ToString();
                        quotationByPolicyComerVM.P_NCOMISION_SAL_PR = dr["P_NCOMISION_SAL_PR"] == DBNull.Value ? string.Empty : dr["P_NCOMISION_SAL_PR"].ToString();
                        quotationByPolicyComerVM.P_NCOMISION_PEN = dr["P_NCOMISION_PEN"] == DBNull.Value ? string.Empty : dr["P_NCOMISION_PEN"].ToString();
                        quotationByPolicyComerVM.P_NCOMISION_PEN_PR = dr["P_NCOMISION_PEN_PR"] == DBNull.Value ? string.Empty : dr["P_NCOMISION_PEN_PR"].ToString();
                        quotationByPolicyComerVM.P_NPRINCIPAL = dr["P_NPRINCIPAL"] == DBNull.Value ? string.Empty : dr["P_NPRINCIPAL"].ToString();
                        quotationByPolicyComerVM.P_NUSERCODE = dr["P_NUSERCODE"] == DBNull.Value ? string.Empty : dr["P_NUSERCODE"].ToString();
                        quotationByPolicyComerVM.P_NSHARE = dr["P_NSHARE"] == DBNull.Value ? string.Empty : dr["P_NSHARE"].ToString();

                        response.DetailComer.Add(quotationByPolicyComerVM);
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetQuotationByPolicy", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return response;
        }

        private GenericResponseVM UpdateStatusQuotation(DbConnection connection, DbTransaction trx, UpdateStatusQuotationBM quotation)
        {
            var response = new GenericResponseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_Cotizacion + ".UPD_COTIZA_HIS";

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotation.NroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DDATERETRO", OracleDbType.Date, Convert.ToDateTime(quotation.FechaRetroactividad), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_PROC", OracleDbType.Int32, quotation.TipoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, quotation.UsuarioAprobador, ParameterDirection.Input));

                OracleParameter P_FLAG_DERIVA = new OracleParameter("P_FLAG_DERIVA", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_STRANSAC = new OracleParameter("P_STRANSAC", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_STRANSAC.Size = 4000;
                P_MENSAJE.Size = 4000;

                parameter.Add(P_FLAG_DERIVA);
                parameter.Add(P_STRANSAC);
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_MENSAJE);

                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                response.ErrorCode = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                response.ErrorMessageList.Add(P_MENSAJE.Value.ToString());
                response.GenericFlag = Convert.ToInt32(P_FLAG_DERIVA.Value.ToString());
                response.Transaction = Convert.ToString(P_STRANSAC.Value.ToString());

                LogControl.save("UpdateStatusQuotationVidaLey-" + quotation.NroCotizacion, "Paso X - Se ejecutó: " + ProcedureName.pkg_Cotizacion + ".UPD_COTIZA_HIS" + " . Response: " + JsonHelper.Serialize(response), "1");
            }
            catch (Exception ex)
            {
                response.ErrorCode = 3;
                response.ErrorMessageList.Add(ex.Message);
                LogControl.save("UpdateStatusQuotation-" + quotation.NroCotizacion, JsonHelper.Serialize(quotation), "2");
                LogControl.save("UpdateStatusQuotation-" + quotation.NroCotizacion, ex.ToString(), "3");
            }

            return response;

        }
        // end - marcos silverio

        /*Excel*/
        public string GetExcelQuotationList(QuotationSearchBM data)
        {
            GenericResponseVM response = this.GetQuotationList(data);
            List<QuotationVM> lista = (List<QuotationVM>)response.GenericResponse;

            if (lista == null || lista.Count == 0)
            {
                return string.Empty;
            }

            string templatePath = lista[0].NFLAG_EXTERNO == 1
                ? "D:/doc_templates/reportes/dev/Template_request_status-ext.xlsx"
                : "D:/doc_templates/reportes/dev/Template_request_status.xlsx";

            if (!File.Exists(templatePath))
            {
                LogControl.save("GetExcelQuotationList", $"No se encontró la plantilla en: {templatePath}", "3");
                return string.Empty;
            }

            try
            {
                using (var workbook = new XLWorkbook(templatePath))
                {
                    var worksheet = workbook.Worksheet(1); // Selecciona la primera hoja

                    // Asignar fechas de encabezado
                    worksheet.Cell("B1").Value = data.StartDate?.ToString("dd/MM/yyyy") ?? string.Empty;
                    worksheet.Cell("B2").Value = data.EndDate?.ToString("dd/MM/yyyy") ?? string.Empty;

                    int rowIndex = 6;

                    foreach (QuotationVM item in lista)
                    {
                        string fecha = string.Empty;
                        if (item.ApprovalDate != null && DateTime.TryParse(item.ApprovalDate.ToString(), out DateTime parsedDate))
                        {
                            fecha = parsedDate.ToString("dd/MM/yyyy HH:mm");
                        }

                        int colIndex = 1; // Columna A

                        worksheet.Cell(rowIndex, colIndex++).Value = item.QuotationNumber;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PolicyNumber;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.ProductName;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.ContractorFullName;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.MinimalPremium;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.WorkersCount;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.Payroll;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.BrokerFullName;

                        if (item.NFLAG_EXTERNO == 0)
                        {
                            worksheet.Cell(rowIndex, colIndex++).Value = item.SDESCRIPT_SEG;
                            worksheet.Cell(rowIndex, colIndex++).Value = item.NTIEMPO_TOTAL_SLA;
                        }

                        worksheet.Cell(rowIndex, colIndex++).Value = item.TypeTransac;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.Status;
                        worksheet.Cell(rowIndex, colIndex++).Value = fecha;

                        rowIndex++;
                    }

                    using (var ms = new MemoryStream())
                    {
                        workbook.SaveAs(ms);
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetExcelQuotationList", ex.ToString(), "3");
                throw;
            }
        }

        public QuotationResponseVM UpdateFechaEfectoAsegurado(QuotationCabBM request)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_EFFECDATE_ASE";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STYPE_TRANSAC", OracleDbType.Varchar2, request.TrxCode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion, ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);

                P_SMESSAGE.Size = 9000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_NCODE = 4;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("UpdateFechaEfectoAsegurado", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public void ValidateTramaEndosoVL(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true, int validaTramaMasiva = 0)
        {
            //SalidaErrorBaseVM response = new SalidaErrorBaseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_ValidadorGenPD + ".SP_VAL_TRAMA_COT_VL_ENDOSO";
            string SCERTYPE = "2";
            string STRANSAC = "EM";
            OracleDataReader dr = null;
            //string storeprocedure = ProcedureName.sp_ValidaTramaEndosoVL;

            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, validaTramaBM.NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIPO_ENDOSO", OracleDbType.Int32, validaTramaBM.TYPE_ENDOSO, ParameterDirection.Input));//tipo endoso
                parameter.Add(new OracleParameter("P_SCERTYPE", OracleDbType.Varchar2, SCERTYPE, ParameterDirection.Input)); // preguntar por el origen del valor
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, validaTramaBM.P_NBRANCH, ParameterDirection.Input)); //valida llave config // o nbranch - preguntar
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, validaTramaBM.P_NPRODUCT, ParameterDirection.Input));  //valida llave config
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Varchar2, validaTramaBM.P_NPOLICY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCURRENCY", OracleDbType.Int32, validaTramaBM.P_NCURRENCY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STRANSAC", OracleDbType.Varchar2, STRANSAC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, validaTramaBM.DEFFECDATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NREM_EXC", OracleDbType.Double, validaTramaBM.P_NREM_EXC, ParameterDirection.Input));

                //parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));                

                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                string[] arrayCursor = { "C_TABLE", "C_TABLE_ASEG" };
                OracleParameter C_TABLE = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_TABLE_ASEG = new OracleParameter(arrayCursor[1], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter P_FLAG_TOPE = new OracleParameter("P_FLAG_TOPE", OracleDbType.Int32, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;
                P_FLAG_TOPE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);
                parameter.Add(C_TABLE);
                parameter.Add(C_TABLE_ASEG);
                parameter.Add(P_FLAG_TOPE);

                parameter.Add(new OracleParameter("P_STIPO_VAL", OracleDbType.Varchar2, validaTramaMasiva, ParameterDirection.Input));

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVTCursores(storeprocedure, arrayCursor, parameter);

                try
                {
                    while (dr.Read())
                    {
                        var item = new ErrorDataQuality();
                        item.SERROR_TYPE = "ERROR";
                        item.NID_REG = dr["REGISTRO"] == DBNull.Value ? "" : dr["REGISTRO"].ToString();
                        item.SERROR_MESSAGE = dr["DESCRIPCION"] == DBNull.Value ? "" : dr["DESCRIPCION"].ToString().Trim();

                        var indexError = errorList.insuredErrorList.FindIndex(x => x.NID_REG == item.NID_REG);

                        if (indexError != -1)
                        {
                            var existingItem = errorList.insuredErrorList[indexError];
                            existingItem.SERROR_TYPE = item.SERROR_TYPE;

                            new PolicyDA().valMensajeError(existingItem, item);
                        }
                        else
                        {
                            errorList.insuredErrorList.Add(item);
                        }

                    }
                }
                catch (Exception) { }

                dr.NextResult();

                try
                {
                    while (dr.Read())
                    {
                        ChangesVM item = new ChangesVM();
                        item.NID_COTIZACION = dr["NID_COTIZACION"] == DBNull.Value ? "" : dr["NID_COTIZACION"].ToString();
                        item.NID_PROC = dr["NID_PROC"] == DBNull.Value ? "" : dr["NID_PROC"].ToString();
                        item.NIDDOC_TYPE = dr["NIDDOC_TYPE"] == DBNull.Value ? "" : dr["NIDDOC_TYPE"].ToString();
                        item.SIDDOC = dr["SIDDOC"] == DBNull.Value ? "" : dr["SIDDOC"].ToString();
                        item.SFIRSTNAME = dr["SFIRSTNAME"] == DBNull.Value ? "" : dr["SFIRSTNAME"].ToString();
                        item.SLASTNAME = dr["SLASTNAME"] == DBNull.Value ? "" : dr["SLASTNAME"].ToString();
                        item.SLASTNAME2 = dr["SLASTNAME2"] == DBNull.Value ? "" : dr["SLASTNAME2"].ToString();
                        item.SSEXCLIEN = dr["SSEXCLIEN"] == DBNull.Value ? "" : dr["SSEXCLIEN"].ToString();
                        item.SE_MAIL = dr["SE_MAIL"] == DBNull.Value ? "" : dr["SE_MAIL"].ToString().Trim();
                        item.SPHONE = dr["SPHONE"] == DBNull.Value ? "" : dr["SPHONE"].ToString();
                        item.DBIRTHDAT = dr["DBIRTHDAT"] == DBNull.Value ? "" : dr["DBIRTHDAT"].ToString();
                        item.NREMUNERACION = dr["NREMUNERACION"] == DBNull.Value ? "" : dr["NREMUNERACION"].ToString();
                        item.SFIRSTNAME_NEW = dr["SFIRSTNAME_NEW"] == DBNull.Value ? "" : dr["SFIRSTNAME_NEW"].ToString();
                        item.SLASTNAME_NEW = dr["SLASTNAME_NEW"] == DBNull.Value ? "" : dr["SLASTNAME_NEW"].ToString();
                        item.SLASTNAME2_NEW = dr["SLASTNAME2_NEW"] == DBNull.Value ? "" : dr["SLASTNAME2_NEW"].ToString();
                        item.SSEXCLIEN_NEW = dr["SSEXCLIEN_NEW"] == DBNull.Value ? "" : dr["SSEXCLIEN_NEW"].ToString();
                        item.SE_MAIL_NEW = dr["SE_MAIL_NEW"] == DBNull.Value ? "" : dr["SE_MAIL_NEW"].ToString().Trim();
                        item.SPHONE_NEW = dr["SPHONE_NEW"] == DBNull.Value ? "" : dr["SPHONE_NEW"].ToString();
                        item.DBIRTHDAT_NEW = dr["DBIRTHDAT_NEW"] == DBNull.Value ? "" : dr["DBIRTHDAT_NEW"].ToString();
                        item.NREMUNERACION_NEW = dr["NREMUNERACION_NEW"] == DBNull.Value ? "" : dr["NREMUNERACION_NEW"].ToString();
                        errorList.changeList.Add(item);
                    }
                }
                catch (Exception) { }

                errorList.P_FLAG_EXC = validaTramaBM.P_NREM_EXC; // ENDOSO TECNICA JTV 18042023 revisar

                errorList.P_NCOD_ERROR = ((int.TryParse(P_COD_ERR?.Value?.ToString(), out int err) ? err : 0) == -1 ? 1 : err);
                errorList.P_SMESSAGE = P_MESSAGE.Value.ToString();
                //ELog.CloseConnection(dr);
                errorList.P_FLAG_TOPE = int.TryParse(P_FLAG_TOPE?.Value?.ToString(), out int tmp) ? tmp : 0;
            }
            catch (Exception ex)
            {
                errorList.P_NCOD_ERROR = 1;
                errorList.P_SMESSAGE = ex.ToString();
                LogControl.save("ValidateTramaEndosoVL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            //return response;
        }

        public SalidaTramaBaseVM readInfoTramaEndoso(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM response) // INI ENDOSO TECNICA JTV 22022023
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.sp_DetalleCotizacionEndoso;
            OracleDataReader dr = null;

            try
            {
                string json = JsonHelper.Serialize(validaTramaBM.P_JTASAS).ToString();

                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, validaTramaBM.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, validaTramaBM.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Decimal, validaTramaBM.P_NPOLICY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, validaTramaBM.DEFFECDATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, validaTramaBM.P_DEXPIRDAT, ParameterDirection.Input));

                string[] arrayCursor = { "C_CATEGORIA", "C_DET_PLAN", "C_AMOUNT_PRIMA", "C_AMOUNT_DET_TOTAL" };
                OracleParameter C_CATEGORIA = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_DET_PLAN = new OracleParameter(arrayCursor[1], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_AMOUNT_PRIMA = new OracleParameter(arrayCursor[2], OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter C_AMOUNT_DET_TOTAL = new OracleParameter(arrayCursor[3], OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(C_CATEGORIA);
                parameter.Add(C_DET_PLAN);
                parameter.Add(C_AMOUNT_PRIMA);
                parameter.Add(C_AMOUNT_DET_TOTAL);

                OracleParameter P_NERROR = new OracleParameter("P_NERROR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_NERROR.Size = 3;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_NERROR);
                parameter.Add(P_MESSAGE);

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, arrayCursor, parameter);

                response.P_COD_ERR = P_NERROR.Value.ToString(); // ENDOSOS TECNICA JTV 23022023
                response.P_MESSAGE = P_MESSAGE.Value.ToString(); // ENDOSOS TECNICA JTV 23022023

                if (response.P_COD_ERR == "0") // ENDOSOS TECNICA JTV 23022023
                {
                    if (dr.HasRows)
                    {
                        string SCATE = "";
                        for (int f = 0; f < 4; f++)
                        {
                            while (dr.Read())
                            {
                                switch (f)
                                {
                                    case 0:

                                        CategoryQuotationVM item1 = new CategoryQuotationVM();
                                        item1.SCATEGORIA = dr["CATEGORIA"] == DBNull.Value ? "" : dr["CATEGORIA"].ToString();
                                        item1.SCATEGORIA_view = (dr["CATEGORIA"].ToString() == SCATE) ? "" : dr["CATEGORIA"].ToString(); // GCAA 22122023
                                        item1.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();
                                        item1.NCOUNT = dr["NCOUNT"] == DBNull.Value ? 0 : int.Parse(dr["NCOUNT"].ToString());
                                        item1.NTOTAL_PLANILLA = dr["TOTAL_PLANILLA"] == DBNull.Value ? 0.0 : double.Parse(dr["TOTAL_PLANILLA"].ToString());
                                        SCATE = dr["CATEGORIA"] == DBNull.Value ? "" : dr["CATEGORIA"].ToString();
                                        response.categoryList.Add(item1);

                                        break;
                                    case 1:
                                        DetailPlanQuotationVM item2 = new DetailPlanQuotationVM();
                                        item2.COD_PLAN = dr["COD_PLAN"] == DBNull.Value ? 0 : int.Parse(dr["COD_PLAN"].ToString());
                                        item2.DET_PLAN = dr["DET_PLAN"] == DBNull.Value ? "" : dr["DET_PLAN"].ToString();
                                        response.detailPlanList.Add(item2);

                                        break;
                                    case 2:
                                        AmountPremiumQuotationVM item3 = new AmountPremiumQuotationVM();
                                        item3.SCATEGORIA = dr["CATEGORIA"] == DBNull.Value ? "" : dr["CATEGORIA"].ToString();
                                        item3.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();
                                        item3.NTASA = dr["TASA"] == DBNull.Value ? 0.0 : double.Parse(dr["TASA"].ToString());
                                        item3.NPREMIUMN_TOT = dr["PRIMA"] == DBNull.Value ? 0.0 : double.Parse(dr["PRIMA"].ToString());
                                        response.amountPremiumList.Add(item3);

                                        break;
                                    case 3:
                                        AmountDetailTotalQuotationVM item4 = new AmountDetailTotalQuotationVM();
                                        item4.NORDER = dr["NORDER"] == DBNull.Value ? "" : dr["NORDER"].ToString();
                                        item4.SDESCRIPCION = dr["SDESCRIPCION"] == DBNull.Value ? "" : dr["SDESCRIPCION"].ToString();
                                        item4.NAMOUNT_TOT = dr["NAMOUNT"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT"].ToString());
                                        response.amountDetailTotalList.Add(item4);

                                        break;
                                }
                            }

                            dr.NextResult();
                        }
                    }

                } // ENDOSOS TECNICA JTV 23022023
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1"; // ENDOSOS TECNICA JTV 23022023
                response.P_MESSAGE = ex.ToString(); // ENDOSOS TECNICA JTV 23022023
                LogControl.save("readInfoTramaEndoso", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return response;
        }

        public async Task<GenericResponseVM> getFechaFin(string fecha, int freq)
        {
            var response = new GenericResponseVM();

            if (string.IsNullOrEmpty(fecha) || fecha == "NaN/NaN/NaN" || fecha == "null")
            {
                return response;
            }

            if (!DateTime.TryParseExact(fecha, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime fechaParsed))
            {
                if (!DateTime.TryParse(fecha, new System.Globalization.CultureInfo("es-PE"), System.Globalization.DateTimeStyles.None, out fechaParsed))
                {
                    return response;
                }
            }

            try
            {
                await using var cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP"));
                await using var cmd = new OracleCommand(ProcedureName.sp_GenerarFechaFin, cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, fechaParsed, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("NPAYFREQ", OracleDbType.Int32, freq, ParameterDirection.Input));

                var P_DEXPIRDAT = new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, ParameterDirection.Output);
                cmd.Parameters.Add(P_DEXPIRDAT);

                await cn.OpenAsync();

                await using var dr = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);

                if (P_DEXPIRDAT.Value != null && P_DEXPIRDAT.Value != DBNull.Value)
                {
                    DateTime fechaFinObtenida;

                    if (P_DEXPIRDAT.Value is Oracle.ManagedDataAccess.Types.OracleDate oracleDate)
                    {
                        fechaFinObtenida = oracleDate.Value;
                    }
                    else
                    {
                        fechaFinObtenida = Convert.ToDateTime(P_DEXPIRDAT.Value.ToString());
                    }

                    response.FechaExp = fechaFinObtenida.ToString("MM/dd/yyyy");
                }
                else
                {
                    response.FechaExp = string.Empty;
                }
            }
            catch (Exception ex)
            {
                response.FechaExp = string.Empty;
                LogControl.save("getFechaFin", $"Error: {ex.Message}\nFecha enviada: {fecha} - freq: {freq}\n{ex}", "3");
            }

            return response;
        }

        public void InsertLog(long cotizacion, string proceso, string url, string parametros, string resultados, string nid_proc = null)
        {
            var sPackageName = ProcedureName.sp_InsertarLog;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            //CONTROL DE PARAMETROS
            proceso = string.IsNullOrEmpty(proceso) ? string.Empty : (proceso.Length > 200 ? proceso.Substring(0, 200) : proceso);
            url = string.IsNullOrEmpty(url) ? string.Empty : (url.Length > 4000 ? url.Substring(0, 4000) : url);
            resultados = string.IsNullOrEmpty(resultados) ? string.Empty : (resultados.Length > 4000 ? resultados.Substring(0, 4000) : resultados);
            nid_proc = string.IsNullOrEmpty(nid_proc) ? string.Empty : (nid_proc.Length > 30 ? nid_proc.Substring(0, 30) : nid_proc);
            parametros = string.IsNullOrEmpty(parametros) ? string.Empty : parametros;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_PROCESS", OracleDbType.Varchar2, proceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SURL", OracleDbType.Varchar2, url, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SJSON", OracleDbType.Clob, parametros, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRESULT", OracleDbType.Varchar2, resultados, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, nid_proc, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
            }
            catch (Exception ex)
            {
                LogControl.save("InsertLog", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }


        public QuotationResponseVM UpdateDetalleModFinal(QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_DET_MOD_FINAL";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                LogControl.save("UpdateDetalleModFinal", ex.ToString(), "3");
            }
            return result;
        }

        public List<StatusVM> GetStatusListRQ(string certype, string codProduct)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            string[] statusList = ELog.obtainConfig("statusList1" + certype + codProduct).Split(';');
            List<StatusVM> list = new List<StatusVM>();
            OracleDataReader odr = null;

            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_EST_COTIZA";
            try
            {
                parameter.Add(new OracleParameter("P_SCERTYPE", OracleDbType.Varchar2, certype, ParameterDirection.Input));
                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    StatusVM item = new StatusVM();
                    item.Id = odr["COD_ESTADO"].ToString();
                    item.Name = odr["DES_ESTADO"].ToString();

                    list.Add(item);

                }
                //ELog.CloseConnection(odr);

                list = list.Where((x) => statusList.Contains(x.Id.ToString())).ToList();
            }
            catch (Exception ex)
            {
                LogControl.save("GetStatusListRQ", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return list;
        }

        public void deleteProcess(string idProcess)
        {
            var sPackageName = ProcedureName.sp_EliminarProcessPayment;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, idProcess, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
            }
            catch (Exception ex)
            {
                LogControl.save("deleteProcess", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public List<insuredGraph> GetTramaAsegurado(string codProceso, string nbranch = null)
        {
            var aseguradosList = new List<insuredGraph>();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_ValidadorGenPD + ".SP_TRAMA_SEND";
            OracleDataReader dr = null;

            try
            {

                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, codProceso, ParameterDirection.Input));
                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, nbranch, ParameterDirection.Input));

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);
                while (dr.Read())
                {
                    var det = new insuredGraph();
                    det.role = dr["ROLE"] == DBNull.Value ? "" : Convert.ToString(dr["ROLE"].ToString());
                    det.name = dr["NAME"] == DBNull.Value ? "" : Convert.ToString(dr["NAME"].ToString());
                    det.surname1 = dr["SURNAME1"] == DBNull.Value ? "" : Convert.ToString(dr["SURNAME1"].ToString());
                    det.surname2 = dr["SURNAME2"] == DBNull.Value ? "" : Convert.ToString(dr["SURNAME2"].ToString());
                    det.documentType = dr["DOCUMENTTYPE"] == DBNull.Value ? "" : Convert.ToString(dr["DOCUMENTTYPE"].ToString());
                    det.documentNumber = dr["DOCUMENTNUMBER"] == DBNull.Value ? "" : Convert.ToString(dr["DOCUMENTNUMBER"].ToString());
                    det.birthDate = dr["BIRTHDATE"] == DBNull.Value ? new DateTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ") : Convert.ToDateTime(dr["BIRTHDATE"].ToString()).ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                    det.gender = dr["GENDER"] == DBNull.Value ? "" : Convert.ToString(dr["GENDER"].ToString());
                    det.salary = dr["SALARY"] == DBNull.Value ? 0 : Convert.ToDouble(dr["SALARY"].ToString());
                    det.workerType = new WorkerType()
                    {
                        code_core = dr["CODE_CORE"] == DBNull.Value ? "0" : Convert.ToString(dr["CODE_CORE"].ToString()),
                        description = dr["DESCRIPTION"] == DBNull.Value ? "" : Convert.ToString(dr["DESCRIPTION"].ToString())

                    };
                    det.status = dr["STATUS"] == DBNull.Value ? "" : Convert.ToString(dr["STATUS"].ToString());
                    det.countryOfBirth = dr["COUNTRYOFBITH"] == DBNull.Value ? "Peru" : Convert.ToString(dr["COUNTRYOFBITH"].ToString());
                    det.documentType2 = dr["DOCUMENTTYPE2"] == DBNull.Value ? "" : Convert.ToString(dr["DOCUMENTTYPE2"].ToString());
                    det.documentNumber2 = dr["DOCUMENTNUMBER2"] == DBNull.Value ? "" : Convert.ToString(dr["DOCUMENTNUMBER2"].ToString());
                    det.relation = dr["RELATION"] == DBNull.Value ? "" : Convert.ToString(dr["RELATION"].ToString());
                    det.entryGrade = dr["ENTRYGRADE"] == DBNull.Value ? "" : Convert.ToString(dr["ENTRYGRADE"].ToString());

                    aseguradosList.Add(det);
                }
                //ELog.CloseConnection(dr);
            }
            catch (Exception ex)
            {
                LogControl.save("GetTramaAsegurado", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return aseguradosList;
        }


        public PremiumFixVM TotalPremiumFix(PremiumFixBM request)
        {
            var response = new PremiumFixVM();
            var sPackageName = ProcedureName.sp_FixPrimaCotiza;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.quotation, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, request.codBranch, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_IN", OracleDbType.Double, request.premium, ParameterDirection.Input));
                // OUTPUT
                OracleParameter P_NPREMIUM_OUT = new OracleParameter("P_NPREMIUM_OUT", OracleDbType.Varchar2, 200, response.premium, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, response.codError, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 200, response.desError, ParameterDirection.Output);

                parameter.Add(P_NPREMIUM_OUT);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.codError = Convert.ToInt32(P_NCODE.Value.ToString());
                response.desError = P_SMESSAGE.Value.ToString();
                response.premium = Convert.ToDecimal(P_NPREMIUM_OUT.Value.ToString());
            }
            catch (Exception ex)
            {
                response = new PremiumFixVM()
                {
                    codError = 1,
                    desError = ex.ToString(),
                    premium = 0
                };
                LogControl.save("TotalPremiumFix", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public PremiumFixVM TotalPremiumCred(PremiumFixBM request) //AVS PRY NC
        {
            var response = new PremiumFixVM();
            var sPackageName = ProcedureName.pkg_paymentNC + ".SP_OBT_PREMIUNNC";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.quotation, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, request.codBranch, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_IN", OracleDbType.Double, request.premium, ParameterDirection.Input));
                // OUTPUT
                OracleParameter P_NPREMIUM_OUT = new OracleParameter("P_NPREMIUM_OUT", OracleDbType.Varchar2, 200, response.premium, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, response.codError, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 200, response.desError, ParameterDirection.Output);

                parameter.Add(P_NPREMIUM_OUT);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.codError = Convert.ToInt32(P_NCODE.Value.ToString());
                response.desError = P_SMESSAGE.Value.ToString();
                response.premium = Convert.ToDecimal(P_NPREMIUM_OUT.Value.ToString());
            }
            catch (Exception ex)
            {
                response = new PremiumFixVM()
                {
                    codError = 1,
                    desError = ex.ToString(),
                    premium = 0
                };
                LogControl.save("TotalPremiumCred", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }


        public CipValidateVM validarCipExistente(CipValidateBM request)
        {
            var response = new CipValidateVM();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleQA")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.pkg_payment + ".SP_VALIDATE_CIP";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.nidproc, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.quotation, ParameterDirection.Input));

                        var P_SOPERATIONNUMBER = new OracleParameter("P_SOPERATIONNUMBER", OracleDbType.Varchar2, ParameterDirection.Output);
                        var P_NCIP_STATUS = new OracleParameter("P_NCIP_STATUS", OracleDbType.Int32, ParameterDirection.Output);
                        var P_FLAG_CIP = new OracleParameter("P_FLAG_CIP", OracleDbType.Int32, ParameterDirection.Output);

                        P_SOPERATIONNUMBER.Size = 200;

                        cmd.Parameters.Add(P_SOPERATIONNUMBER);
                        cmd.Parameters.Add(P_NCIP_STATUS);
                        cmd.Parameters.Add(P_FLAG_CIP);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        response.numberOperation = P_SOPERATIONNUMBER.Value.ToString();
                        response.statusCip = Convert.ToInt32(P_NCIP_STATUS.Value.ToString());
                        response.flagCip = Convert.ToInt32(P_FLAG_CIP.Value.ToString());

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        LogControl.save("validarCipExistente-CIP", ex.ToString() + " - json: " + JsonHelper.Serialize(request), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                        LogControl.save("validarCipExistente-CIP", JsonHelper.Serialize(response), "2");
                    }
                }
            }

            return response;
        }

        public void UpdCargaTramaEndoso(ValidaTramaBM validaTramaBM)
        {
            SalidaErrorBaseVM response = new SalidaErrorBaseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.sp_updRemTramaEndoso;
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);
            }
            catch (Exception ex)
            {
                LogControl.save("UpdCargaTramaEndoso", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public QuotationResponseVM InsertTransact(QuotationCabBM request, int cotizacion, bool update = false, DbConnection connection = null, DbTransaction trx = null)
        {
            QuotationResponseVM result = new QuotationResponseVM();
            RequestTransact requestTransact = new RequestTransact();
            TransactResponse transactResponse = new TransactResponse();
            try
            {
                requestTransact.P_NID_COTIZACION = cotizacion;
                requestTransact.P_NPRODUCT = request.P_NPRODUCT;
                requestTransact.P_NBRANCH = request.P_NBRANCH;
                requestTransact.P_STRANSAC = request.TrxCode;
                requestTransact.P_NUSERCODE = request.P_NUSERCODE;
                requestTransact.P_SMAIL_EJECCOM = request.SMAIL_EJECCOM;
                requestTransact.P_SRUTA = request.FlagCotEstado == 1 || request.FlagCotEstado == 2 ? request.P_SRUTA : "";
                requestTransact.P_SCOMMENT = request.P_SCOMMENT;
                requestTransact.P_SDEVOLPRI = 0;
                requestTransact.P_NTIP_RENOV = Convert.ToInt32(request.P_NTIP_RENOV);
                requestTransact.P_NPAYFREQ = Convert.ToInt32(request.P_NPAYFREQ);
                requestTransact.P_NTYPENDOSO = 0;
                requestTransact.P_NIDPLAN = request.planId;
                requestTransact.P_NINTERMED = 0;
                requestTransact.P_DFEC_REG = request.P_DSTARTDATE;
                requestTransact.P_SPOL_MATRIZ = request.P_SPOL_MATRIZ.ToString();
                requestTransact.P_SPOL_ESTADO = request.P_SPOL_ESTADO;
                requestTransact.P_APROB_CLI = request.P_APROB_CLI;


                if (update)
                {
                    requestTransact.P_NID_TRAMITE = request.P_NID_TRAMITE;
                    transactResponse = transactDA.UpdateTransact(requestTransact, connection, trx);

                    result.P_NID_COTIZACION = cotizacion.ToString();
                    result.P_MESSAGE = transactResponse.P_MESSAGE.ToString();
                    result.P_COD_ERR = Convert.ToInt32(transactResponse.P_COD_ERR);
                    result.P_NID_TRAMITE = request.P_NID_TRAMITE;
                }
                else
                {
                    transactResponse = transactDA.InsertTransact(requestTransact, connection, trx);

                    result.P_NID_COTIZACION = cotizacion.ToString();
                    result.P_MESSAGE = transactResponse.P_MESSAGE.ToString();
                    result.P_COD_ERR = Convert.ToInt32(transactResponse.P_COD_ERR);
                    result.P_NID_TRAMITE = Convert.ToInt32(transactResponse.P_NID_TRAMITE);

                    if (result.P_NID_TRAMITE == 0)
                    {
                        result.P_COD_ERR = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.Message;
                result.P_COD_ERR = 1;
            }

            new QuotationDA().InsertEventLog(cotizacion, request.CodigoProceso, null, "InsertQuotation - InsertTransact - 2", JsonHelper.Serialize(result), "2");

            return result;
        }

        public GenericResponseVM RechazarTramiteProcess(UpdateStatusQuotationBM request)
        {
            var response = new GenericResponseVM();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.pkg_Tramites + ".REVERSE_COTIZA_PEND";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NroCotizacion, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, 1, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, 73, ParameterDirection.Input));

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                        dr.Close();

                        response.ErrorCode = 0;
                        LogControl.save("RechazarTramiteProcess", "Paso X: Se ejecutó " + ProcedureName.pkg_Tramites + ".REVERSE_COTIZA_PEND", "1");
                    }
                    catch (Exception ex)
                    {
                        LogControl.save("RechazarTramiteProcess", ex.ToString(), "3");
                        response.MessageError = "Error en el servidor: " + ex.Message;
                        response.ErrorCode = 1;
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return response;
        }



        public SalidaErrorBaseVM regDPS(int nidcotizacion, string codproceso, int branch, int codprod, int usuario, Entities.QuotationModel.ViewModel.DatosDPS datosdps)
        {
            SalidaErrorBaseVM response = new SalidaErrorBaseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_ReaDataAP + ".INS_DPS_COT";

            DbConnection connection = ConnectionGet(enuTypeDataBase.OracleVTime);
            connection.Open();
            DbTransaction trx = connection.BeginTransaction();

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nidcotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, codproceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, branch, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, codprod, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NQUESTION", OracleDbType.Double, datosdps.question, ParameterDirection.Input)); // AGF 14042023
                parameter.Add(new OracleParameter("P_SDESC_QUESTION", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SVALUE", OracleDbType.Varchar2, datosdps.value, ParameterDirection.Input));
                if (datosdps.detail != null)
                {
                    parameter.Add(new OracleParameter("P_SDESC_ANSWER", OracleDbType.Varchar2, datosdps.detail.value, ParameterDirection.Input));
                }
                else
                {
                    parameter.Add(new OracleParameter("P_SDESC_ANSWER", OracleDbType.Varchar2, "", ParameterDirection.Input));
                }
                if (datosdps.questionFather != null)
                {
                    parameter.Add(new OracleParameter("P_NQUESTION_FATHER", OracleDbType.Varchar2, datosdps.questionFather, ParameterDirection.Input));
                }
                else
                {
                    parameter.Add(new OracleParameter("P_NQUESTION_FATHER", OracleDbType.Varchar2, "", ParameterDirection.Input));
                }
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int64, usuario, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("regDPS", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(connection);
            }
            return response;
        }

        public long getMaxTrama(string param, string codRamo)
        {
            long response = -1;

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_ReaAseguradoTrama;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_STYPE", OracleDbType.Varchar2, param, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, codRamo, ParameterDirection.Input));

                        var P_NASEG_MAX = new OracleParameter("P_NASEG_MAX", OracleDbType.Int64, ParameterDirection.Output);
                        cmd.Parameters.Add(P_NASEG_MAX);

                        cn.Open();

                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                        response = Convert.ToInt64(P_NASEG_MAX.Value.ToString());

                        ELog.CloseConnection(dr);

                    }
                    catch (Exception ex)
                    {
                        response = -1;
                        LogControl.save("getMaxTrama", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return response;
        }


        public QuotationResponseVM UpdateQuotationDetRC(QuotationCabBM request, QuotationDetBM request2, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_DET_RC";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request2.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Varchar2, request2.P_NMODULEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTOTAL_TRABAJADORES", OracleDbType.Int64, request2.P_NTOTAL_TRABAJADORES, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMONTO_PLANILLA", OracleDbType.Decimal, request2.P_NMONTO_PLANILLA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_CALCULADA", OracleDbType.Decimal, request2.P_NTASA_CALCULADA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_PROP", OracleDbType.Decimal, request2.P_NTASA_PROP, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MENSUAL", OracleDbType.Decimal, request2.P_NPREMIUM_MENSUAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MIN", OracleDbType.Decimal, request2.P_NPREMIUM_MIN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MIN_PR", OracleDbType.Decimal, request2.P_NPREMIUM_MIN_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_END", OracleDbType.Decimal, request2.P_NPREMIUM_END, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_PREMIUMN", OracleDbType.Decimal, request2.P_NSUM_PREMIUMN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_IGV", OracleDbType.Decimal, request2.P_NSUM_IGV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_PREMIUM", OracleDbType.Decimal, request2.P_NSUM_PREMIUM, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NRATE", OracleDbType.Decimal, request2.P_NRATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDISCOUNT", OracleDbType.Decimal, request2.P_NDISCOUNT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NACTIVITYVARIACTION", OracleDbType.Decimal, request2.P_NACTIVITYVARIATION, ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG", OracleDbType.Int32, request2.P_FLAG, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_FLAG_AUT = new OracleParameter("P_FLAG_AUT", OracleDbType.Int32, result.P_FLAG_AUT, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);
                parameter.Add(P_FLAG_AUT);

                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Decimal, request2.P_NAMO_AFEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Decimal, request2.P_NIVA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Decimal, request2.P_NAMOUNT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDE", OracleDbType.Decimal, request2.P_NDE, ParameterDirection.Input));                        //RI
                //parameter.Add(new OracleParameter("P_STIPO_APP ", OracleDbType.Varchar2, request.P_STIPO_APP, ParameterDirection.Input));           //RI

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                result.P_FLAG_AUT = Convert.ToInt32(P_FLAG_AUT.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("UpdateQuotationDetRC", ex.ToString(), "3");
            }

            return result;
        }

        public QuotationResponseVM UpdateQuotationDetPremium(QuotationCabBM request, int? NID_COTIZACION, DbConnection connection, DbTransaction trx)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_DET_PRIMA";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("UpdateQuotationDetPremium", ex.ToString(), "3");
            }

            return result;
        }

        public SalidaTramaBaseVM InsertDataEC(ValidaTramaEcommerce data)
        {
            var response = new SalidaTramaBaseVM();
            //List<OracleParameter> parameter = new List<OracleParameter>();
            //string storeprocedure = "PD_INS_DATA_TRAMA_EC";

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_InsertDataEcommerce;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.cod_proceso, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NID_PROC_OLD", OracleDbType.Varchar2, data.cod_proceso_old, ParameterDirection.Input));

                        var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                        var P_MESSAGE = new OracleParameter("P_SERROR", OracleDbType.Varchar2, ParameterDirection.Output);

                        P_MESSAGE.Size = 4000;

                        cmd.Parameters.Add(P_COD_ERR);
                        cmd.Parameters.Add(P_MESSAGE);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        response.P_COD_ERR = P_COD_ERR.Value.ToString();
                        response.P_MESSAGE = P_MESSAGE.Value.ToString();

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        response.P_COD_ERR = "1";
                        response.P_MESSAGE = ex.Message;
                        LogControl.save("InsertDataEC", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return response;
        }
        #region SP OBTENER CORREO BROKER
        public string ObtenerCorreoBroker(string nroCotizacion)
        {
            string respuesta = "";

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;
                        cmd.Connection = cn;
                        cmd.CommandText = "SP_VL_OBTENER_MAIL_USER_EXT"; // ProcedureName.sp_ValEstadoCotizacion;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                        var P_CORREO = new OracleParameter("P_CORREO", OracleDbType.Varchar2, ParameterDirection.Output);
                        P_CORREO.Size = 4000;
                        cmd.Parameters.Add(P_CORREO);
                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                        respuesta = P_CORREO.Value.ToString();
                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        respuesta = "";
                        LogControl.save("ObtenerCorreoBroker", "Paso 1: Error => " + Environment.NewLine + ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return respuesta;
        }
        #endregion


        public bool ValEstadoCotizacion(string nroCotizacion)
        {
            bool valido = false;

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;
                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_ValEstadoCotizacion;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                        var P_NSTATE = new OracleParameter("P_NSTATE", OracleDbType.Int32, ParameterDirection.Output);
                        cmd.Parameters.Add(P_NSTATE);
                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                        valido = Convert.ToInt32(P_NSTATE.Value.ToString()) == 1 ? true : false;
                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        valido = false;
                        LogControl.save("ValEstadoCotizacion", "Paso 1: Error => " + Environment.NewLine + ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            //valido = true;

            return valido;
        }

        // GCAA 30012024
        public bool ValTransaccionCotizacion(string nroCotizacion, int opcion)
        {
            bool valido = false;

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_ValidaTipoCotizacion;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NTYPE_PROCESO", OracleDbType.Int32, opcion, ParameterDirection.Input));
                        var P_NSTATE = new OracleParameter("P_NSTATE", OracleDbType.Int32, ParameterDirection.Output);


                        cmd.Parameters.Add(P_NSTATE);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        valido = Convert.ToInt32(P_NSTATE.Value.ToString()) == 1 ? true : false;

                        dr.Close();
                    }
                    catch (Exception ex)
                    {
                        valido = false;
                        LogControl.save("ValEstadoCotizacion", "Paso 1: Error => " + Environment.NewLine + ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return valido;
        }

        public SalidaErrorBaseVM regBIO(int nidcotizacion, string nrodoc, string nrocli, string algoritmo, string porcsimil, string urlImagen, string fechaeval, string tipoval, string codigoverif)
        {
            SalidaErrorBaseVM response = new SalidaErrorBaseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_ReaDataAP + ".INS_BIOMETRICO_COT";

            DbConnection connection = ConnectionGet(enuTypeDataBase.OracleVTime);
            connection.Open();
            DbTransaction trx = connection.BeginTransaction();

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nidcotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUM_DOC", OracleDbType.Varchar2, nrodoc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOM_CLI", OracleDbType.Varchar2, nrocli, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ALGORITMO", OracleDbType.Varchar2, algoritmo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PORC_SIMIL", OracleDbType.Double, Convert.ToDouble(porcsimil), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_URL_IMG", OracleDbType.Varchar2, urlImagen, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_EVAL", OracleDbType.Varchar2, fechaeval, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_VAL", OracleDbType.Int32, tipoval, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_COD_VER", OracleDbType.Varchar2, codigoverif, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("regBIO", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(connection);
            }
            return response;
        }

        public async Task<QuotationResponseVM> updateCotizacionClienteEstado(QuotationCabBM request)
        {
            QuotationResponseVM response = null;
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;
            var NID_COTIZACION = request.NumeroCotizacion.Value;
            try
            {
                var count = new PolicyDA().GetPolizaEmitDet(NID_COTIZACION, request.P_NUSERCODE).Count(); // si existe data actualiza sino inserta

                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                if (request.NumeroCotizacion != null && request.NumeroCotizacion.Value != 0)
                {
                    response = UpdateQuotationCab(request, DataConnection, trx);

                    response.P_NID_COTIZACION = NID_COTIZACION.ToString();


                    if (response.P_COD_ERR == 0)
                    {
                        if (request.QuotationDet != null)
                        {
                            foreach (var item in request.QuotationDet)
                            {

                                if (request.P_SPOL_MATRIZ == 1 && response.P_COD_ERR == 0)
                                {
                                    request.P_DSTARTDATE_ASE = null; // el sp lo sacara de la cabecera de cotizacion
                                    if (count > 0)
                                    {
                                        item.P_NID_COTIZACION = NID_COTIZACION;

                                        response = UpdateQuotationDetRC(request, item, DataConnection, trx);
                                    }

                                    if (count == 0)
                                    {
                                        item.P_NID_COTIZACION = NID_COTIZACION;
                                        response = InsertQuotationDet(request, item, DataConnection, trx);

                                    }
                                }
                            }
                        }
                    }


                }

                if (response.P_COD_ERR == 0 && response.P_NID_COTIZACION != "0")
                {
                    trx.Commit();
                    trx.Dispose();
                    DataConnection.Close();
                }
                else
                {
                    if (trx.Connection != null)
                    {
                        trx.Rollback();
                        trx.Dispose();
                    }
                    DataConnection.Close();
                    DataConnection.Dispose();
                }

            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                if (trx.Connection != null) trx.Rollback();
                if (trx.Connection != null) trx.Dispose();
                DataConnection.Close();
                DataConnection.Dispose();
                LogControl.save("updateCotizacionClienteEstado", ex.ToString(), "3");
            }
            return await Task.FromResult(response);
        }

        public EmitPolVM finalizarCotizacionEstadoVL(ProcesaTramaBM request)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_COTIZACON_ESTADO_FINALIZAR";

            List<OracleParameter> parameter = new List<OracleParameter>();
            var result = new EmitPolVM();
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;
            try
            {
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, Convert.ToInt32(request.nrocotizacion), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, Convert.ToInt32(request.nbranch), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, Convert.ToInt32(request.nproducto), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.idproc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, Convert.ToInt32(request.usercode), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, Convert.ToDateTime(request.fechaini_poliza), ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.message, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.cod_error, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);


                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, DataConnection, trx);

                result.cod_error = Convert.ToInt32(P_COD_ERR.Value.ToString());
                result.message = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.cod_error = 1;
                result.message = ex.ToString();
            }
            finally
            {
                if (result.cod_error == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }
                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(DataConnection);
            }

            return result;
        }

        public SalidaErrorBaseVM updateCargaExclusion(ValidaTramaBM validaTramaBM)
        {
            var sPackageName = ProcedureName.sp_UpdateExlusion;
            var response = new SalidaErrorBaseVM();
            List<OracleParameter> parameters = new List<OracleParameter>();

            DbConnection connection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;
            connection.Open();
            trx = connection.BeginTransaction();

            try


            {
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, validaTramaBM.P_NBRANCH, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, validaTramaBM.P_NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, Convert.ToDateTime(validaTramaBM.DEFFECDATE), ParameterDirection.Input));

                // OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 4000, response.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, response.P_COD_ERR, ParameterDirection.Output);

                parameters.Add(P_MESSAGE);
                parameters.Add(P_COD_ERR);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameters, connection, trx);
                response.P_COD_ERR = int.TryParse(P_COD_ERR?.Value?.ToString(), out int tmp) ? tmp : 0;
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("updateCargaExclusion", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }
                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(connection);
            }

            return response;
        }

        public validateBrokerVL validateBroker(validateBrokerVL data)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".REA_VALIDACION_BROKER";
            var response = new validateBrokerVL();
            var parameters = new List<OracleParameter>();
            using var connection = ConnectionGet(enuTypeDataBase.OracleVTime);
            connection.Open();

            try
            {
                parameters.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, data.P_SCLIENT, ParameterDirection.Input));

                var pMessage = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 500, null, ParameterDirection.Output);
                var pCodErr = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                var pFlagBroker = new OracleParameter("P_FLAG_BROKER", OracleDbType.Int32, ParameterDirection.Output);

                parameters.Add(pMessage);
                parameters.Add(pCodErr);
                parameters.Add(pFlagBroker);

                this.ExecuteByStoredProcedureVT(sPackageName, parameters);

                response.P_COD_ERR = pCodErr.Value != DBNull.Value ? Convert.ToInt32(pCodErr.Value.ToString()) : 0;
                response.P_MESSAGE = pMessage.Value?.ToString() ?? string.Empty;
                response.P_FLAG_BROKER = pFlagBroker.Value != DBNull.Value ? Convert.ToInt32(pFlagBroker.Value.ToString()) : 0;
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("validateBroker", $"Error validando broker: {ex}", "3");
            }

            return response;
        }

        public QuotationResponseVM ValSCTRRetroactividad(QuotationCabBM request, int cotizacion = 0, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_ValidaReglas + ".SPS_VAL_RETROACTIVIDAD";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {

                //INPUT
                string trans = request.TrxCode = request.TrxCode ?? "EM";
                int idtrans = request.TrxCode == "RE" ? 4 : 4;

                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_MOVEMENT", OracleDbType.Int32, idtrans, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, (new string[] { "DE", "IN", "RE", "EX", "EN" }).Contains(trans) ? request.P_DSTARTDATE_ASE : request.P_DSTARTDATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_MES_ADEL_O_VENCI", OracleDbType.Varchar2, null, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_SASIGNAR = new OracleParameter("P_SASIGNAR", OracleDbType.Varchar2, result.P_SASIGNAR, ParameterDirection.Output);
                OracleParameter P_SAPROBADO = new OracleParameter("P_SAPROBADO", OracleDbType.Varchar2, result.P_SAPROBADO, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);

                P_SASIGNAR.Size = 9000;
                P_SAPROBADO.Size = 9000;
                P_SMESSAGE.Size = 9000;

                parameter.Add(P_SASIGNAR);
                parameter.Add(P_SAPROBADO);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_SASIGNAR = P_SASIGNAR.Value.ToString().Trim();
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString().Trim();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString().Trim();
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_SASIGNAR = P_SASIGNAR.Value.ToString().Trim();
                    result.P_SAPROBADO = P_SAPROBADO.Value.ToString().Trim();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString().Trim();
                }

            }
            catch (Exception ex)
            {
                result.P_NCODE = 4;
                result.P_COD_ERR = 1;
                result.P_MESSAGE = "Error al consultar retroactividad - verifique la configuracion registrada para la transaccion.";
                result.P_SMESSAGE = "Error al consultar retroactividad - verifique la configuracion registrada para la transaccion.";
                LogControl.save("ValSCTRRetroactividad", ex.ToString(), "3");
            }

            return result;
        }

        public QuotationResponseVM EnvioBandejaTR(QuotationCabBM request, QuotationResponseVM data, int cotizacion = 0, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_ValidaReglas + ".SPS_ENVIO_BANDEJA_TR";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {

                //INPUT
                string trans = request.TrxCode = request.TrxCode ?? "EM";
                int idtrans = request.TrxCode == "RE" ? 4 : 4;

                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, idtrans, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SASIGNAR", OracleDbType.Varchar2, data.P_SASIGNAR.Trim(), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SAPROBADO", OracleDbType.Varchar2, data.P_SAPROBADO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FACT_MES_VENCIDO", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFLAG_FAC_ANT", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOLTIMRE", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, null, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);
                OracleParameter P_NCONSTANCIA = new OracleParameter("P_NCONSTANCIA", OracleDbType.Int32, result.P_NCONSTANCIA, ParameterDirection.Output);

                P_SMESSAGE.Size = 9000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);
                parameter.Add(P_NCONSTANCIA);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                    result.P_NCONSTANCIA = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SAPROBADO = result.P_NCODE == 2 ? "N" : "S";
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                    result.P_NCONSTANCIA = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SAPROBADO = result.P_NCODE == 2 ? "N" : "S";
                }

            }
            catch (Exception ex)
            {
                result.P_NCODE = 4;
                result.P_COD_ERR = 1;
                result.P_MESSAGE = "Error al consultar retroactividad - verifique la configuracion registrada para la transaccion.";
                result.P_SMESSAGE = "Error al consultar retroactividad - verifique la configuracion registrada para la transaccion.";
                LogControl.save("ValRetroCotizacion", ex.ToString(), "3");
            }

            return result;
        }

        public string GetRangoEdad(string fecha)
        {
            var rango = "";
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.pkg_GeneraTransac + ".SP_SET_RANGO_EDAD_ASEG";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_DBIRTHDAT", OracleDbType.Varchar2, fecha, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_SRANGO_EDAD = new OracleParameter("P_SRANGO_EDAD", OracleDbType.Varchar2, rango, ParameterDirection.Output);
                P_SRANGO_EDAD.Size = 400;

                parameter.Add(P_SRANGO_EDAD);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                rango = P_SRANGO_EDAD.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("GetRangoEdad", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return rango;
        }

        public void UpdateRangosEdad_VL(int quotationNumber, string tipo)
        {

            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_INS_DETA_RANGO";
            var mensaje = "";
            var cod_err = 0;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PROCESO", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NORDER", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NORDER_RANGO", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_AUTOR", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_PROP", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_TARIFARIO", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_QUERY", OracleDbType.Varchar2, tipo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Varchar2, null, ParameterDirection.Input));

                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);

                P_MESSAGE.Size = 4000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                mensaje = P_MESSAGE.Value.ToString();
                cod_err = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                cod_err = 1;
                mensaje = ex.Message;
                LogControl.save("UpdateRangosEdad_VL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public string GetParamConfig(string param)
        {
            string result = string.Empty;
            string connString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            using (OracleConnection cn = new OracleConnection(connString))
            using (OracleCommand cmd = new OracleCommand("SP_REA_PARAM_CONFIG", cn))
            {
                try
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_STYPE", OracleDbType.Varchar2).Value = param;

                    var pData = new OracleParameter("P_SDATA", OracleDbType.Varchar2, 100, null, ParameterDirection.Output);
                    cmd.Parameters.Add(pData);

                    cn.Open();
                    cmd.ExecuteNonQuerySafe();

                    result = pData.Value?.ToString() ?? string.Empty;
                }
                catch (Exception ex)
                {
                    LogControl.save("GetParamConfig", ex.Message, "3");
                }
            }

            return result;
        }

        //GCAA 24102024
        public string getValidarTasaDiferenciada(string quotationNumber, int tipo)
        {
            string result = string.Empty;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, tipo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;

                parameter.Add(P_MENSAJE);
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_ORDER);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                result = P_ORDER.Value.ToString();

                LogControl.save("getValidarTasaDiferenciada", "Paso X: Se ejecutó " + "getValidarTasaDiferenciada", "1");
            }
            catch (Exception ex)
            {
                result = "";
                LogControl.save("getValidarTasaDiferenciada", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }


        //GCAA 24102024
        public string getValidarPolizaMatriz(string quotationNumber)
        {
            string result = string.Empty;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;

            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 7, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quotationNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;

                parameter.Add(P_MENSAJE);
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_ORDER);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                result = P_ORDER.Value.ToString();
            }
            catch (Exception ex)
            {
                result = "";
                LogControl.save("getValidarPolizaMatriz", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;

        }

        //GCAA 24102024
        public string getRecotizacion(string tipo, string cotizacion)
        {
            string result = string.Empty;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 8, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, tipo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;
                parameter.Add(P_MENSAJE);
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_ORDER);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);
                result = P_ORDER.Value.ToString();
            }
            catch (Exception ex)
            {
                result = "";
                LogControl.save("getRecotizacion", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }


        //GCAA 13112024
        public string postInsertCatRangos(string tipo, string cotizacion)
        {
            string result = string.Empty;
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, tipo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;
                parameter.Add(P_MENSAJE);
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_ORDER);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);
                result = P_ORDER.Value.ToString();
            }
            catch (Exception ex)
            {
                result = "";
                LogControl.save("postInsertCatRangos", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public int? getTipoProceso(int nroCotizacion, DbConnection connection = null, DbTransaction trx = null)
        {
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;
            int? proceso = null;

            List<OracleParameter> parameter = new List<OracleParameter>();
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 11, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;
                parameter.Add(P_MENSAJE);
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_ORDER);
                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(storeprocedure, parameter);
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);
                }
                proceso = Convert.ToInt32(P_ORDER.Value.ToString());
            }
            catch (Exception ex)
            {
                proceso = null;
                LogControl.save("getTipoProceso", ex.ToString(), "3");
            }

            return proceso;
        }

        public bool getValidationPremium(PaymentModel data)
        {
            bool success = true;
            var sPackageName = "SP_VALIDATION_PREMIUM";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.Ramo != null ? data.Ramo : data.idRamo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.Producto != null ? data.Producto : data.idProducto, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM", OracleDbType.Decimal, Convert.ToDecimal(data.Amount), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, data.tipoTransac, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.ExternalId, ParameterDirection.Input));

                OracleParameter P_NFLAG = new OracleParameter("P_NFLAG", OracleDbType.Int32, ParameterDirection.Output);
                //OracleParameter P_NPREMIUM_FIX = new OracleParameter("P_NPREMIUM_FIX", OracleDbType.Decimal, ParameterDirection.Output);

                parameter.Add(P_NFLAG);
                //parameter.Add(P_NPREMIUM_FIX);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                success = Convert.ToInt32(P_NFLAG.Value.ToString()) == 0 ? true : false;
            }
            catch (Exception ex)
            {
                success = true;
                LogControl.save("getTipoIntermed", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return success;
        }

        private async Task<GenericResponseVM> InsertCoversTechnicalBulk(List<CoberturaItemRequest> coberturasList, UpdateStatusQuotationBM request)
        {
            var response = new GenericResponseVM { ErrorCode = 0, ErrorMessageList = [] };
            string cnxString = AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            // 1. Una sola conexión para todo el lote (cero Connection Pool Thrashing)
            using var cn = new OracleConnection(cnxString);
            await cn.OpenAsync().ConfigureAwait(false);

            foreach (var item in coberturasList)
            {
                using var cmd = new OracleCommand(ProcedureName.sp_InsCotizacionCover, cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.NroCotizacion, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NMOVEMENT", OracleDbType.Int32, null, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NCODPLAN", OracleDbType.Int32, item.CodigoPlan, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NCOVER", OracleDbType.Int32, item.CodigoCobertura, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NCAPITAL", OracleDbType.Decimal, item.SumaAsegurada, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NCAPMAXIM", OracleDbType.Decimal, item.TopeSumaAsegurada, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NAGEMININSM", OracleDbType.Decimal, item.TopeMinimoEdad, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NAGEMAXINSM", OracleDbType.Decimal, item.TopeMaximoEdad, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NAGEMAXPERM", OracleDbType.Decimal, item.TopeMaximoEdadPermanencia, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.FechaAprobacion, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, null, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_DNULLDATE", OracleDbType.Date, null, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_DCOMPDATE", OracleDbType.Date, null, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.UsuarioAprobador, ParameterDirection.Input));
                cmd.Parameters.Add(new OracleParameter("P_NSTATUS_COVER", OracleDbType.Int32, 0, ParameterDirection.Input));

                var pCodErr = new OracleParameter("P_NERROR", OracleDbType.Int32, ParameterDirection.Output);
                var pMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);

                cmd.Parameters.Add(pCodErr);
                cmd.Parameters.Add(pMessage);

                try
                {
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);

                    int errCode = pCodErr.Value != DBNull.Value ? Convert.ToInt32(pCodErr.Value.ToString()) : 0;
                    string msg = pMessage.Value?.ToString() ?? string.Empty;

                    if (errCode != 0)
                    {
                        response.ErrorCode = errCode;
                        response.ErrorMessageList.Add($"Cobertura {item.CodigoCobertura}: {msg}");
                    }
                }
                catch (Exception ex)
                {
                    response.ErrorCode = 1;
                    response.ErrorMessageList.Add($"Excepción en cobertura {item.CodigoCobertura}: {ex.Message}");
                    LogControl.save($"InsertCoversTechnicalBulk-{request.NroCotizacion}", ex.ToString(), "3");
                }
            }

            return response;
        }

        public SalidaTramaBaseVM readInfoPlanVL(ValidaTramaBM validaTramaBM, SalidaTramaBaseVM data, ref SalidaTramaBaseVM response) //AVS - MEJORA PLAN
        {
            if (response.P_COD_ERR == "0" && response.detailPlanList.Count > 0)
            {
                using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
                {
                    using (OracleCommand cmd = new OracleCommand())
                    {
                        try
                        {
                            OracleDataReader dr;

                            cmd.Connection = cn;
                            cmd.CommandText = ProcedureName.pkg_Cotizacion + ".SP_GET_PLAN_VL";
                            cmd.CommandType = CommandType.StoredProcedure;

                            var prima_neta = data.amountDetailTotalList.FirstOrDefault(x => x.SDESCRIPCION == "PRIMA NETA")?.NAMOUNT_ANU;
                            cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NPRIMA_NETA", OracleDbType.Int32, prima_neta, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));

                            var P_DET_PLAN = new OracleParameter("P_DET_PLAN", OracleDbType.Varchar2, ParameterDirection.Output);
                            var P_COD_PLAN = new OracleParameter("P_COD_PLAN", OracleDbType.Int32, ParameterDirection.Output);
                            P_DET_PLAN.Size = 4000;
                            cmd.Parameters.Add(P_DET_PLAN);
                            cmd.Parameters.Add(P_COD_PLAN);

                            cn.Open();
                            dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                            dr.Close();

                            response.detailPlanList[0].DET_PLAN = P_DET_PLAN.Value.ToString() != String.Empty ? P_DET_PLAN.Value.ToString() : response.detailPlanList[0].DET_PLAN;
                            response.detailPlanList[0].COD_PLAN = Convert.ToInt32(P_COD_PLAN.Value.ToString()) != 0 ? Convert.ToInt32(P_COD_PLAN.Value.ToString()) : response.detailPlanList[0].COD_PLAN;
                        }
                        catch (Exception ex)
                        {
                            response.P_COD_ERR = "1";
                            response.P_MESSAGE = ex.ToString();
                            LogControl.save("readInfoPlanVL", ex.ToString(), "3");
                        }
                        finally
                        {
                            if (cn.State == ConnectionState.Open) cn.Close();
                        }
                    }
                }
            }

            return response;
        }

        public QuotationResponseVM UdpRangosVL(int cotizacion, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_UDP_DETA_RANGO_VL";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_SMESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCOD_ERR", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                P_SMESSAGE.Size = 9000;

                parameter.Add(P_SMESSAGE);
                parameter.Add(P_NCODE);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    //result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    //result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                result.P_SMESSAGE = ex.ToString();
                result.P_NCODE = 1;
                LogControl.save("UdpRangosVL", ex.ToString(), "3");
            }

            return result;
        }



        public GenericResponseVM InsRegisterPerfilamiento(PefilamietoItem data, int id_cotizacion, int ramo, int cod_prd, DbConnection connection, DbTransaction trx)
        {
            string sPackageName = ProcedureName.pkg_quotation_process_vigp + ".INS_PERFILAMIENTO_ANSWER";
            List<OracleParameter> parameter = new List<OracleParameter>();
            GenericResponseVM result = new GenericResponseVM();

            try
            {
                // INPUTS
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, id_cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, ramo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, cod_prd, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NQUESTION", OracleDbType.Int32, data.P_NQUESTION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SANSWER", OracleDbType.Varchar2, 4, data.P_SANSWER, ParameterDirection.Input));

                // OUTPUTS
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_NCODE.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_NCODE);
                parameter.Add(P_MESSAGE);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);

                result.ErrorCode = Convert.ToInt32(P_NCODE.Value.ToString());
                result.MessageError = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                result.ErrorCode = 1;
                result.MessageError = ex.ToString();
                LogControl.save("InsRegisterPerfilamiento", ex.ToString(), "3");
            }
            return result;
        }


        public PerfilamientoVM UpdScoringPerfilamiento(int id_cotizacion, int ramo, int cod_prd, DbConnection connection, DbTransaction trx)
        {
            string sPackageName = ProcedureName.pkg_quotation_process_vigp + ".UPD_SCORING_PERFILAMIENTO";
            List<OracleParameter> parameter = new List<OracleParameter>();
            PerfilamientoVM result = new PerfilamientoVM();

            try
            {
                // INPUTS
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, id_cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, ramo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, cod_prd, ParameterDirection.Input));

                // OUTPUTS
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SUM_SCORING = new OracleParameter("P_SUM_SCORING", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_DESC_SCORING = new OracleParameter("P_DESC_SCORING", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_RECOMENDACION = new OracleParameter("P_RECOMENDACION", OracleDbType.Varchar2, ParameterDirection.Output);


                P_NCODE.Size = 9000;
                P_SUM_SCORING.Size = 9000;
                P_DESC_SCORING.Size = 9000;
                P_RECOMENDACION.Size = 9000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SUM_SCORING);
                parameter.Add(P_DESC_SCORING);
                parameter.Add(P_RECOMENDACION);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SUM_SCORING = P_SUM_SCORING.Value.ToString();
                result.P_DESC_SCORING = P_DESC_SCORING.Value.ToString();
                result.P_RECOMENDACION = P_RECOMENDACION.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_SUM_SCORING = "";
                result.P_DESC_SCORING = "";
                result.P_RECOMENDACION = "";
                LogControl.save("UpdScoringPerfilamiento", ex.ToString(), "3");
            }
            return result;
        }

        public async Task<PerfilamientoVM> InsPerfilamiento(PerfilamientoBM data)
        {

            PerfilamientoVM response = new PerfilamientoVM();

            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;

            try
            {
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();


                if (data.P_UPDATE_PERFILAMIENTO == true)
                {

                    response = DeleteAnswersScoring(data.P_NID_COTIZACION, data.P_NBRANCH, data.P_NPRODUCT, DataConnection, trx);

                    if (response.P_COD_ERR == 1)
                    {
                        if (trx.Connection != null)
                        {
                            trx.Rollback();
                            trx.Dispose();
                        }
                        DataConnection.Close();
                        DataConnection.Dispose();
                        return await Task.FromResult(response);
                    }
                }

                for (int i = 0; i < data.P_PERFILAMIENTO_ITEMS.Count; i++)
                {
                    GenericResponseVM response_item = InsRegisterPerfilamiento(data.P_PERFILAMIENTO_ITEMS[i], data.P_NID_COTIZACION, data.P_NBRANCH, data.P_NPRODUCT, DataConnection, trx);

                    if (response_item.ErrorCode == 1)
                    {
                        response.P_COD_ERR = 1;
                        response.P_SMESSAGE = response_item.MessageError.ToString();
                        if (trx.Connection != null)
                        {
                            trx.Rollback();
                            trx.Dispose();
                        }
                        DataConnection.Close();
                        DataConnection.Dispose();
                        LogControl.save("InsPerfilamiento", response_item.MessageError.ToString(), "3");
                        return response;
                    }
                }
                ;

                response = UpdScoringPerfilamiento(data.P_NID_COTIZACION, data.P_NBRANCH, data.P_NPRODUCT, DataConnection, trx);

                if (response.P_COD_ERR == 1)
                {

                    if (trx.Connection != null)
                    {
                        trx.Rollback();
                        trx.Dispose();
                    }
                    DataConnection.Close();
                    DataConnection.Dispose();
                }
                else
                {
                    trx.Commit();
                    trx.Dispose();
                    DataConnection.Close();
                    DataConnection.Dispose();
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_SMESSAGE = ex.ToString();
                if (trx.Connection != null)
                {
                    trx.Rollback();
                    trx.Dispose();
                }
                DataConnection.Close();
                DataConnection.Dispose();
                LogControl.save("InsPerfilamiento", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }


        public PerfilamientoVM RequestScoring(PerfilamientoBM data)
        {
            //ExecuteByStoredProcedureVT

            PerfilamientoVM result = new PerfilamientoVM();
            List<PefilamietoItemVM> ist = new List<PefilamietoItemVM>();
            List<OracleParameter> parameter = new List<OracleParameter>();

            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".GET_SCORING_PERFILAMIENTO_RESPONSE";
            OracleDataReader odr = null;
            try
            {
                // INPUTS
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCORING", OracleDbType.Int32, data.P_SCORING, ParameterDirection.Input));

                // OUTPUTS
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SUM_SCORING = new OracleParameter("P_SUM_SCORING", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_DESC_SCORING = new OracleParameter("P_DESC_SCORING", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_RECOMENDACION = new OracleParameter("P_RECOMENDACION", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                P_NCODE.Size = 9000;
                P_SUM_SCORING.Size = 9000;
                P_DESC_SCORING.Size = 9000;
                P_RECOMENDACION.Size = 9000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SUM_SCORING);
                parameter.Add(P_DESC_SCORING);
                parameter.Add(P_RECOMENDACION);
                parameter.Add(C_TABLE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SUM_SCORING = P_SUM_SCORING.Value.ToString();
                result.P_DESC_SCORING = P_DESC_SCORING.Value.ToString();
                result.P_RECOMENDACION = P_RECOMENDACION.Value.ToString();
                if (odr.HasRows)
                {
                    while (odr.Read())
                    {

                        PefilamietoItemVM item = new PefilamietoItemVM();

                        item.P_NQUESTION = odr["NQUESTION"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NQUESTION"].ToString());
                        item.P_SANSWER = odr["SANSWER"] == DBNull.Value ? string.Empty : odr["SANSWER"].ToString();
                        item.P_NVALUE = odr["NVALUE"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NVALUE"].ToString());

                        ist.Add(item);
                    }

                    result.P_PERFILAMIENTO_ITEMS_RESPONSE = ist;
                }

                odr.Close();
            }
            catch (Exception ex)
            {
                result = new PerfilamientoVM();
                result.P_COD_ERR = 1;
                LogControl.save("RequestScoring", ex.ToString(), "3");

            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return result;
        }

        public QuotationVM GetCotizacionPre(QuotationCabBM data)
        {
            QuotationVM result = new QuotationVM();
            List<aseguradoMas> items_list = new List<aseguradoMas>();

            List<OracleParameter> parameter = new List<OracleParameter>();

            string storeprocedure = ProcedureName.pkg_quotation_process_vigp + ".GET_INFO_COTIZACION_PRE";
            OracleDataReader odr = null;
            try
            {
                // INPUTS
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_QUOTATIONNUMBER, ParameterDirection.Input));
                // OUTPUTS


                OracleParameter P_NSAVING_TIME = new OracleParameter("P_NSAVING_TIME", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_CONTRIBUTION = new OracleParameter("P_CONTRIBUTION", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_NFUNDS = new OracleParameter("P_NFUNDS", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_NCURRENCY = new OracleParameter("P_NCURRENCY", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_DDATE_FUND = new OracleParameter("P_DDATE_FUND", OracleDbType.Date, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_NIDPROD = new OracleParameter("P_NIDPROD", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_PAYFREQ_SDESCRIPT = new OracleParameter("P_PAYFREQ_SDESCRIPT", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_DDERIV_FIRMAS = new OracleParameter("P_DDERIV_FIRMAS", OracleDbType.Date, ParameterDirection.Output);
                OracleParameter P_NSTATE = new OracleParameter("P_NSTATE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_NSCORE = new OracleParameter("P_NSCORE", OracleDbType.Double, ParameterDirection.Output);
                OracleParameter P_NSCORE_INSU = new OracleParameter("P_NSCORE_INSU", OracleDbType.Double, ParameterDirection.Output); // VIGP-KAFG 08/04/2025
                OracleParameter P_NINTENTOS_CAMBIO_FIRMA = new OracleParameter("P_NINTENTOS_CAMBIO_FIRMA", OracleDbType.Int32, ParameterDirection.Output); // VIGP-KAFG 19/08/2025
                OracleParameter P_NINSDOC_CHANGSIGN = new OracleParameter("P_NINSDOC_CHANGSIGN", OracleDbType.Int32, ParameterDirection.Output);  // VIGP-KAFG 20/08/2025
                OracleParameter P_NSIGNATURE_TYPE = new OracleParameter("P_NSIGNATURE_TYPE", OracleDbType.Int32, ParameterDirection.Output);  // VIGP-KAFG 20/08/2025
                OracleParameter P_NDERIVFIRM_CHANGSIGN = new OracleParameter("P_NDERIVFIRM_CHANGSIGN", OracleDbType.Int32, ParameterDirection.Output);  // VIGP-KAFG 20/08/2025

                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                P_NSAVING_TIME.Size = 9000;
                P_CONTRIBUTION.Size = 9000;
                P_NFUNDS.Size = 9000;
                P_NCURRENCY.Size = 9000;
                P_DDATE_FUND.Size = 9000;
                P_NCODE.Size = 9000;
                P_NIDPROD.Size = 9000;
                P_PAYFREQ_SDESCRIPT.Size = 9000;
                P_DDERIV_FIRMAS.Size = 9000;
                P_NSTATE.Size = 9000;
                P_NSCORE.Size = 9000;

                parameter.Add(P_NSAVING_TIME);
                parameter.Add(P_CONTRIBUTION);
                parameter.Add(P_NFUNDS);
                parameter.Add(P_NCURRENCY);
                parameter.Add(P_DDATE_FUND);
                parameter.Add(P_NCODE);
                parameter.Add(P_NIDPROD);
                parameter.Add(P_PAYFREQ_SDESCRIPT);
                parameter.Add(P_DDERIV_FIRMAS);
                parameter.Add(P_NSTATE);
                parameter.Add(P_NSCORE);
                parameter.Add(P_NSCORE_INSU);  // VIGP-KAFG 08/04/2025
                parameter.Add(P_NINTENTOS_CAMBIO_FIRMA); // VIGP-kafg 19/08/2025
                parameter.Add(P_NINSDOC_CHANGSIGN); // VIGP-KAFG 20/08/2025
                parameter.Add(P_NSIGNATURE_TYPE); // // VIGP-KAFG 20/08/2025
                parameter.Add(P_NDERIVFIRM_CHANGSIGN);// VIGP-KAFG 26/08/2025
                parameter.Add(C_TABLE);


                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        aseguradoMas item = new aseguradoMas();
                        var SCLIENTPP = odr["SCLIENT"];
                        item.niddoc_type_beneficiary = odr["NIDDOC_TYPE_PADRE"] == DBNull.Value ? "" : odr["NIDDOC_TYPE_PADRE"].ToString();
                        item.sclient = odr["SCLIENT"] == DBNull.Value ? "" : odr["SCLIENT"].ToString().Trim();
                        item.sdesc_doc = odr["DESC_TYPE_DOC"] == DBNull.Value ? "" : odr["DESC_TYPE_DOC"].ToString().Trim();
                        item.siddoc_beneficiary = odr["SIDDOC_PADRE"] == DBNull.Value ? "" : odr["SIDDOC_PADRE"].ToString().Trim();
                        item.nnationality = odr["NNATIONALITY"] == DBNull.Value ? "" : odr["NNATIONALITY"].ToString().Trim();
                        item.sdesc_nationality = odr["DESC_NATIONALITY"] == DBNull.Value ? "" : odr["DESC_NATIONALITY"].ToString().Trim();
                        item.sfirstname = odr["SFIRSTNAME"] == DBNull.Value ? "" : odr["SFIRSTNAME"].ToString();
                        item.slastname = odr["SLASTNAME"] == DBNull.Value ? "" : odr["SLASTNAME"].ToString();
                        item.slastname2 = odr["SLASTNAME2"] == DBNull.Value ? "" : odr["SLASTNAME2"].ToString();
                        item.sdesc_srelation = odr["DESC_RELATION"] == DBNull.Value ? "" : odr["DESC_RELATION"].ToString().Trim();
                        item.dbirthdat = odr["DBIRTHDAT"] == DBNull.Value ? "" : Convert.ToDateTime(odr["DBIRTHDAT"]).ToString("dd/MM/yyyy");
                        item.ssexclien = odr["SSEXCLIEN"] == DBNull.Value ? "" : odr["SSEXCLIEN"].ToString();
                        item.srelation = odr["NRELATION"] == DBNull.Value ? "" : odr["NRELATION"].ToString();
                        item.percen_participation = odr["PERCEN_PARTICIPATION"] == DBNull.Value ? "" : odr["PERCEN_PARTICIPATION"].ToString();
                        item.se_mail = odr["SE_MAIL"] == DBNull.Value ? "" : odr["SE_MAIL"].ToString();
                        item.sphone = odr["SPHONE"] == DBNull.Value ? "" : odr["SPHONE"].ToString();
                        item.IsLegalAge = odr["IS_LEGAL_AGE"] == DBNull.Value ? 0 : int.Parse(odr["IS_LEGAL_AGE"].ToString());

                        items_list.Add(item);

                    }
                }
                //response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());

                LogControl.save("GetCotizacionPreScoring", $"scoring param string: {P_NSCORE.Value.ToString()}", "1");
                var someValue = P_NSCORE.Value.ToString() == "null" ? 0.0 : Convert.ToDouble(P_NSCORE.Value.ToString());
                LogControl.save("GetCotizacionPreScoring", $"scoring param double: {someValue}", "1");

                result.P_NSAVING_TIME = Convert.ToInt32(P_NSAVING_TIME.Value.ToString());
                result.P_CONTRIBUTION = Convert.ToInt32(P_CONTRIBUTION.Value.ToString());
                result.P_NFUNDS = Convert.ToInt32(P_NFUNDS.Value.ToString());
                result.NCURRENCY = Convert.ToInt32(P_NCURRENCY.Value.ToString());
                result.P_DDATE_FUND = Convert.ToDateTime(P_DDATE_FUND.Value.ToString()).ToString("dd/MM/yyyy");
                result.P_COD_ERROR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.CodigoProceso = P_NIDPROD.Value.ToString();
                result.PAYFREQ_SDESCRIPT = P_PAYFREQ_SDESCRIPT.Value.ToString();
                result.P_DDERIV_FIRMAS = P_DDERIV_FIRMAS.Value.ToString() == "null" ? "" : Convert.ToDateTime(P_DDERIV_FIRMAS.Value.ToString()).ToString("dd/MM/yyyy");
                result.P_NSTATE = Convert.ToInt32(P_NSTATE.Value.ToString());
                result.NINTENTOS_CAMBIO_FIRMA = Convert.ToInt32(P_NINTENTOS_CAMBIO_FIRMA.Value.ToString()); // VIGP-KAFG 20/08/2025
                result.NINSDOC_CHANGSIGN = Convert.ToInt32(P_NINSDOC_CHANGSIGN.Value.ToString());  // VIGP-KAFG 20/08/2025
                result.P_NSCORE = P_NSCORE.Value.ToString() == "null" ? 0.0 : Convert.ToDouble(P_NSCORE.Value.ToString());
                result.P_NSCORE_INSU = P_NSCORE_INSU.Value.ToString() == "null" ? 0.0 : Convert.ToDouble(P_NSCORE_INSU.Value.ToString());  // VIGP-KAFG 08/04/2025
                result.NSIGNATURE_TYPE = P_NSIGNATURE_TYPE.Value.ToString() == "null" ? 0 : Convert.ToInt32(P_NSIGNATURE_TYPE.Value.ToString());  // VIGP-KAFG 08/04/2025
                result.P_NDERIVFIRM_CHANGSIGN = P_NDERIVFIRM_CHANGSIGN.Value.ToString() == "null" ? 0 : Convert.ToInt32(P_NDERIVFIRM_CHANGSIGN.Value.ToString());  // VIGP-KAFG 26/08/2025
                result.List_beneficiary = items_list;

                //odr.Close();
            }
            catch (Exception ex)
            {
                result = new QuotationVM();
                result.P_COD_ERROR = 1;
                LogControl.save("GetCotizacionPre", ex.ToString(), "3");

            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return result;
        }

        public PerfilamientoVM DeleteAnswersScoring(int id_cotizacion, int ramo, int cod_prd, DbConnection connection, DbTransaction trx)
        {
            string sPackageName = ProcedureName.pkg_quotation_process_vigp + ".DELETE_PERFILAMIENTO_ANSWERS";
            List<OracleParameter> parameter = new List<OracleParameter>();
            PerfilamientoVM result = new PerfilamientoVM();

            try
            {
                // INPUTS
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, id_cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, ramo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, cod_prd, ParameterDirection.Input));

                // OUTPUTS
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_NCODE.Size = 9000;
                P_SMESSAGE.Size = 9000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("DELETE_PERFILAMIENTO_ANSWERS", ex.ToString(), "3");
            }

            return result;
        }

        public int GetOmitirRiesgo(ConsultBM request)
        {
            int flagOmitir = 0;

            var sPackageName = "SP_PD_CLIENT_OMI_DEUDA_RIESGO";

            var parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.nbranch, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, request.sclient, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NFLAG = new OracleParameter("P_INDICADOR", OracleDbType.Int32, flagOmitir, ParameterDirection.Output);

                parameter.Add(P_NFLAG);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);

                flagOmitir = Convert.ToInt32(P_NFLAG.Value.ToString());
            }
            catch (Exception ex)
            {
                flagOmitir = 0;
                LogControl.save("GetOmitirRiesgo", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return flagOmitir;
        }

        public void updateCatEdadVL(validaTramaVM request)
        {
            string storeprocedure = ProcedureName.sp_ProcesasNewRango;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;
            int codEstado = 0;
            string mensaje = string.Empty;

            try
            {
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, 13, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, request.codProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("N_ORDER", OracleDbType.Double, 0, ParameterDirection.Input));

                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 4000, ParameterDirection.Output);
                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, ParameterDirection.Output);

                P_MENSAJE.Size = 9000;
                P_COD_ESTADO.Size = 9000;
                P_ORDER.Size = 9000;

                parameter.Add(P_MENSAJE);
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_ORDER);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                mensaje = P_MENSAJE.Value.ToString();
                codEstado = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
            }
            catch (Exception ex)
            {
                codEstado = 1;
                mensaje = ex.Message.ToString();
                LogControl.save("updateCatEdadVL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        private ResponseTramaCTLVM ConvertToCSV(IFormFile upload, validaTramaVM objValida, DataTable dataTable, PrintPathsVM itemPath)
        {
            var response = new ResponseTramaCTLVM() { P_NCODE = "0", P_MESSAGE = "Se creó correctamente el CSV" };
            DateTime StringFecha = new DateTime();
            try
            {
                int rowsExcel = Convert.ToInt32(ELog.obtainConfig("rows" + objValida.codRamo));
                int row_no = rowsExcel - 1;
                int[] colsClave = { 1, 2, 3, 5 };

                Encoding encoding = Encoding.UTF8;
                StringBuilder csvData = new StringBuilder();


                int columnasMax = Convert.ToInt32(GetParamConfig("CCOLUMNAS" + objValida.codRamo));

                while (row_no < dataTable.Rows.Count)
                {
                    bool filaTotalmenteVacia = true;
                    int columnasConMasDeUnCaracter = 0;
                    bool tieneDatoEnColumnasClave = false;

                    for (int col = 1; col <= columnasMax && col < dataTable.Columns.Count; col++)
                    {
                        var valor = dataTable.Rows[row_no][col]?.ToString()?.Trim();

                        if (!string.IsNullOrEmpty(valor))
                        {
                            filaTotalmenteVacia = false;

                            if (valor.Length > 1)
                                columnasConMasDeUnCaracter++;

                            if (colsClave.Contains(col))
                                tieneDatoEnColumnasClave = true;

                        }
                    }

                    // Ignorar fila completamente vacía
                    if (filaTotalmenteVacia)
                    {
                        row_no++;
                        continue;
                    }

                    // Ignorar si TODAS las columnas clave están vacías (1,2,3,5)
                    if (!tieneDatoEnColumnasClave)
                    {
                        row_no++;
                        continue;
                    }

                    // Al menos 1 celda con más de 1 caracter
                    if (columnasConMasDeUnCaracter < 1)
                    {
                        row_no++;
                        continue;
                    }

                    //Procesar columnas válidas
                    for (int i = 1; i <= columnasMax && i < dataTable.Columns.Count; i++)
                    {
                        var cellValue = dataTable.Rows[row_no][i]?.ToString()?.Trim() ?? string.Empty;

                        if (i == 9 && !string.IsNullOrEmpty(cellValue))
                        {
                            cellValue = NormalizarRemuneracion(cellValue);
                        }

                        if (cellValue.Contains(";") || cellValue.Contains("\""))
                            cellValue = "\"" + cellValue.Replace("\"", "\"\"") + "\"";

                        csvData.Append(cellValue);

                        if (i < columnasMax)
                            csvData.Append(";");
                    }

                    csvData.AppendLine();
                    row_no++;
                }

                if (csvData.Length > 0)
                {
                    string outputDirectory = Path.Combine(itemPath.SRUTA_DESTINO, objValida.codProceso);
                    string outputFile = Path.Combine(outputDirectory, "Trama.csv");

                    createFolder(outputDirectory);
                    File.WriteAllText(outputFile, csvData.ToString(), encoding);
                }
                else
                {
                    response.P_NCODE = "1";
                    response.P_MESSAGE = "La trama no contiene filas válidas para generar el CSV.";
                }
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_MESSAGE = ex.ToString();
            }

            return response;
        }

        public static string NormalizarRemuneracion(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return string.Empty;

            string limpio = valor.Trim()
                                 .Replace("S/.", "")
                                 .Replace("S/", "")
                                 .Replace("$", "")
                                 .Replace(" ", "");

            int lastComma = limpio.LastIndexOf(',');
            int lastDot = limpio.LastIndexOf('.');

            if (lastComma != -1 && lastDot != -1)
            {
                if (lastDot > lastComma)
                {
                    limpio = limpio.Replace(",", "");
                }
                else
                {
                    limpio = limpio.Replace(".", "").Replace(",", ".");
                }
            }
            else if (lastComma != -1)
            {
                int totalComas = limpio.Count(c => c == ',');

                if (totalComas > 1)
                {
                    string parteEntera = limpio.Substring(0, lastComma).Replace(",", "");
                    string parteDecimal = limpio.Substring(lastComma + 1);
                    limpio = parteEntera + "." + parteDecimal;
                }
                else
                {
                    int digitosDespuesComa = limpio.Length - lastComma - 1;

                    if (digitosDespuesComa == 3 && lastComma <= 3)
                    {
                        limpio = limpio.Replace(",", "");
                    }
                    else
                    {
                        limpio = limpio.Substring(0, lastComma) + "." + limpio.Substring(lastComma + 1);
                    }
                }
            }
            else if (lastDot != -1)
            {
                int totalPuntos = limpio.Count(c => c == '.');
                if (totalPuntos > 1)
                {
                    string parteEntera = limpio.Substring(0, lastDot).Replace(".", "");
                    string parteDecimal = limpio.Substring(lastDot + 1);
                    limpio = parteEntera + "." + parteDecimal;
                }
            }

            if (decimal.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal monto))
            {
                return monto.ToString("0.00", CultureInfo.InvariantCulture);
            }

            return limpio;
        }


        public ResponseTramaCTLVM ExecuteBulkBatVL(string rutaBat)
        {
            var response = new ResponseTramaCTLVM() { P_NCODE = "0", P_MESSAGE = "Se ejecutó correctamente el .bat" };
            try
            {
                Process proceso = new Process();
                proceso.StartInfo.FileName = rutaBat;
                proceso.StartInfo.WorkingDirectory = Path.GetDirectoryName(rutaBat);
                proceso.StartInfo.CreateNoWindow = false;
                proceso.StartInfo.UseShellExecute = true;

                proceso.Start();
                proceso.WaitForExit(); // Espera a que termine el proceso

                int codigoSalida = proceso.ExitCode;
                response.P_NCODE = codigoSalida.ToString();
                response.P_MESSAGE = ManageMessageError(codigoSalida);
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_MESSAGE = ex.ToString();
            }

            return response;
        }


        private string ManageMessageError(int codigoSalida)
        {
            var messageCode = string.Empty;

            switch (codigoSalida)
            {
                case 0:
                    messageCode = "¡Éxito! La carga terminó correctamente.";
                    break;
                case 1:
                    messageCode = "Error: Archivo CTL inválido.";
                    break;
                case 2:
                    messageCode = "Error: No se pudo conectar a la base de datos.";
                    break;
                case 3:
                    messageCode = "Error: Datos inválidos en el archivo de carga.";
                    break;
                case 4:
                    messageCode = "Error: Archivo no encontrado o permisos insuficientes.";
                    break;
                case 100:
                    messageCode = "Error personalizado: El archivo CSV no existe.";
                    break;
                default:
                    messageCode = $"Error desconocido (Código: {codigoSalida}).";
                    break;
            }

            return messageCode;
        }

        public ResponseTramaCTLVM GenerateFiles(validaTramaVM objValida, PrintPathsVM itemPath)
        {
            var response = new ResponseTramaCTLVM() { P_NCODE = "0", P_MESSAGE = "Se generó correctamente los archivos .bat y .CTL" };

            try
            {
                var pathMainTemplate = itemPath.SRUTA_TEMPLATE; // @"D:\doc_templates\carga_masiva\trama";
                var pathMainEnd = itemPath.SRUTA_DESTINO + "\\" + objValida.codProceso;  // @"D:\doc_generated\carga_masiva\qa\trama\" + objValida.codProceso;

                createFolder(pathMainEnd);

                string nameCTL = objValida.codRamo.ToString() == "73" ? "Trama_VL.CTL" :
                                 objValida.codRamo.ToString() == "77" ? "Trama_SCTR.CTL" : "Trama.CTL";

                string TemplateBat = File.ReadAllText(Path.Combine(pathMainTemplate + "\\Trama.bat"));
                string TemplateCTL = File.ReadAllText(Path.Combine(pathMainTemplate + "\\" + nameCTL));

                string FinallyBat = TemplateBat.Replace("[PATH_FILE_PROCESO]", pathMainEnd)
                                                .Replace("[CTL_NAME]", nameCTL);
                string FinallyCTL = TemplateCTL.Replace("[NID_PROC]", objValida.codProceso)
                                               .Replace("[PATH_FILE_PROCESO]", pathMainEnd)
                                               .Replace("[NUSERCODE]", objValida.codUsuario);

                ManageCTLBranch(objValida.codRamo, objValida, ref FinallyCTL);


                File.WriteAllText(Path.Combine(pathMainEnd + "\\Trama.bat"), FinallyBat);
                File.WriteAllText(Path.Combine(pathMainEnd + "\\" + nameCTL), FinallyCTL);

                response.P_SPATH_BAT = pathMainEnd + "\\Trama.bat";
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_MESSAGE = ex.ToString();
            }

            return response;
        }
        public void ManageCTLBranch(string nbranch, validaTramaVM objValida, ref string ObjCTL)
        {
            switch (nbranch)
            {
                case "73":
                    ObjCTL = ObjCTL.Replace("[NACTION]", objValida.flagPolizaEmision.HasValue
                        ? objValida.flagPolizaEmision.Value.ToString()
                        : null);
                    break;

                case "61":
                case "72":
                    ObjCTL = ObjCTL
                        .Replace("[NIDDOC_TYPE_CONT]", objValida.datosContratante.desCodDocumento
                            .Replace("í", "'||CHR(237)||'")
                            .Replace("Í", "'||CHR(237)||'"))
                        .Replace("[SIDDOC_CONT]", objValida.datosContratante.documento);
                    break;
                default:
                    break;
            }
        }


        public void createFolder(string pathMainEnd)
        {
            if (!Directory.Exists(pathMainEnd))
            {
                Directory.CreateDirectory(pathMainEnd);
            }
        }

        private void limpiarTrama(validaTramaVM objValida)
        {
            //flag cot 1 cuando ingresa trama desde poliza matriz  -- flag cot 2 cuando ingresa trama desde el proceso de renovacion
            if ((new string[] { "1", "2" }).Contains(objValida.flagCot) || objValida.codAplicacion == "EC")
            {
                LimpiarTrama(objValida.codProceso);
            }
        }

        public DataTable ReadDataTableCTL(validaTramaVM objValida, out int cantidadTrabajadores, out int countTrama)
        {
            cantidadTrabajadores = 0;
            countTrama = 0;
            var resultTable = new DataTable();
            var role = "";

            string connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (OracleCommand command = new OracleCommand(ProcedureName.pkg_trama_CTL + ".PD_READ_TRAMA_CTL_PD", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.BindByName = true;

                        // Parámetros de entrada
                        command.Parameters.Add("P_NBRANCH", OracleDbType.Int32).Value = objValida.codRamo;
                        command.Parameters.Add("P_NID_PROC", OracleDbType.Varchar2).Value = objValida.codProceso;
                        command.Parameters.Add("P_SROLE", OracleDbType.Varchar2).Value = role;

                        // Parámetros de salida
                        command.Parameters.Add("P_NCOUNT_WORKES", OracleDbType.Int32).Direction = ParameterDirection.Output;
                        command.Parameters.Add("P_NCOUNT_TOTAL", OracleDbType.Int32).Direction = ParameterDirection.Output;
                        command.Parameters.Add("C_TABLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        // Ejecutar el procedimiento
                        command.ExecuteNonQuerySafe();

                        // Obtener los valores de los parámetros de salida
                        cantidadTrabajadores = Convert.ToInt32(command.Parameters["P_NCOUNT_WORKES"].Value.ToString());
                        countTrama = Convert.ToInt32(command.Parameters["P_NCOUNT_TOTAL"].Value.ToString());

                        // Procesar el cursor de resultados
                        using (OracleDataReader reader = ((OracleRefCursor)command.Parameters["C_TABLE"].Value).GetDataReader())
                        {
                            resultTable.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejar errores
                    throw new Exception("Error al ejecutar el procedimiento almacenado: " + ex.Message, ex);
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                        connection.Close();
                }
            }

            return resultTable;
        }

        public async Task<int> validateDataQuality(string nbranch)
        {
            int nactive = 0;
            string connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (OracleCommand command = new OracleCommand($"{ProcedureName.pkg_trama_CTL}.VAL_DATA_QUALITY", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        int.TryParse(nbranch, out int branchId);

                        command.Parameters.Add("P_NBRANCH", OracleDbType.Int32).Value = branchId;

                        var paramActive = new OracleParameter("P_NACTIVE", OracleDbType.Int32, ParameterDirection.Output);
                        command.Parameters.Add(paramActive);

                        OracleParameterNormalizer.Normalize(command);
                        await command.ExecuteNonQueryAsync().ConfigureAwait(false);

                        int.TryParse(paramActive.Value?.ToString(), out nactive);
                    }
                }
                catch (Exception ex)
                {
                    LogControl.save("validateDataQualityAsync", ex.Message, "3");
                    nactive = 0;
                }
            }
            return nactive;
        }

        public void InsertEventLog(long cotizacion, string nid_proc, string npolicy, string nombre, string json, string tipo)
        {
            var sPackageName = ProcedureName.sp_InsertarLogEvent;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, nid_proc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Varchar2, npolicy, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SNAME", OracleDbType.Varchar2, nombre, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Clob, json, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIPO", OracleDbType.Varchar2, tipo, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
            }
            catch (Exception ex)
            {
                LogControl.save("InsertEventLog", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public async Task<SourceXClientVM> SourceXClient(SourceXClientBM data)
        {
            var response = new SourceXClientVM();

            try
            {
                string urlBase = GetParamConfig("CLIENTE_CM_SERVICE");
                string urlSource_client = GetParamConfig("SOURCEXCLIENT_ENDPOINT");

                string urlServicio = String.Format(urlBase + "/" + urlSource_client + data.Sclient);

                var json = await WebServiceUtil.invocarServicio(JsonHelper.Serialize(data), urlServicio);
                response = JsonHelper.Deserialize<SourceXClientVM>(json);
            }
            catch (Exception ex)
            {
                LogControl.save("SourceXClient", ex.ToString(), "3");
            }

            return await Task.FromResult(response);
        }

        public void InsStatusQuotationTeq(InsStatusTeq data)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_INS_COTIZACION_STATUS_TEQ";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;
            var message = "Exito";
            var code = 0;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_CJSON", OracleDbType.Clob, data.CJSON, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                message = P_MESSAGE.Value?.ToString();
                code = int.Parse(P_COD_ERR.Value?.ToString());


                if (code == 1)
                {
                    LogControl.save("InsStatusQuotationTeq", message, "3");
                }
            }
            catch (Exception ex)
            {
                LogControl.save("InsStatusQuotationTeq", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public void UpdStatusQuotationTeqDA(UpdStatusTeq data)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_UPD_COTIZACION_STATUS_TEQ";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;
            var message = "Exito";
            var code = 0;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.P_NIDCOTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSTATUS", OracleDbType.Int64, data.P_NSTATUS, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRESULT", OracleDbType.Varchar2, data.P_SRESULT, ParameterDirection.Input));

                OracleParameter P_MESSAGE = new OracleParameter("P_SMESSAGEO", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                message = P_MESSAGE.Value?.ToString();
                code = int.Parse(P_COD_ERR.Value?.ToString());


                if (code == 1)
                {
                    LogControl.save("UpdStatusQuotationTeq", message, "3");
                }
            }
            catch (Exception ex)
            {
                LogControl.save("UpdStatusQuotationTeq", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

        }

        public bool ValQuotationTeq(string data)
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_GET_VAL_TEQ";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;
            var message = "Exito";
            var code = 0;
            bool validacion = false;
            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data, ParameterDirection.Input));

                OracleParameter P_NSTATUS = new OracleParameter("P_NSTATUS", OracleDbType.Int64, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int64, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_SMESSAGE.Size = 9000;

                parameter.Add(P_NSTATUS);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                message = P_SMESSAGE.Value?.ToString();
                code = int.Parse(P_NCODE.Value?.ToString());
                validacion = Convert.ToInt32(P_NSTATUS.Value.ToString()) == 1 ? true : false;

                if (code == 1)
                {
                    LogControl.save("UpdStatusQuotationTeq", message, "3");
                }
            }
            catch (Exception ex)
            {
                validacion = false;
                LogControl.save("UpdStatusQuotationTeq", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return validacion;
        }

        public void UpdStatusQuotationTeqLog(string NIDCOTIZACION, int NSTATUS, string MESSAGE)
        {
            LogControl.save("UpdStatusQuotationTeq", $"Numero de cotizacion => {NIDCOTIZACION} / Estado cotizacion = {NSTATUS} / Mensaje = // {MESSAGE}//", "2");

            UpdStatusTeq obj = new UpdStatusTeq()
            {
                P_NIDCOTIZACION = int.Parse(NIDCOTIZACION),
                P_NSTATUS = NSTATUS,
                P_SRESULT = MESSAGE

            };

            UpdStatusQuotationTeqDA(obj);
        }

        public TramiteResultado ObtenerNumeroTramite(long idCotizacion, int tipoBusqueda)
        {
            string storeprocedure = ProcedureName.pkg_Tramites + ".SP_GET_TRAMITE";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;
            TramiteResultado resultado = new TramiteResultado();

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, idCotizacion, ParameterDirection.Input));

                OracleParameter P_NID_TRAMITE = new OracleParameter("P_NID_TRAMITE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_NUSERCODE = new OracleParameter("P_NUSERCODE", OracleDbType.Int32, ParameterDirection.Output);

                parameter.Add(P_NID_TRAMITE);
                parameter.Add(P_NUSERCODE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                resultado.NidTramite = Convert.ToInt32(P_NID_TRAMITE.Value.ToString());
                resultado.NuserCode = Convert.ToInt32(P_NUSERCODE.Value.ToString());
            }
            catch (Exception ex)
            {
                resultado.NidTramite = 0;
                resultado.NuserCode = 0;
                LogControl.save("ObtenerNumeroTramite", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultado;
        }

        public bool ValJobInProgress(string nid_Cotizacion) // TRUE EN PROGRESO
        {
            var sPackageName = ProcedureName.pkg_Cotizacion + ".SP_GET_COTIZA_PROGRESS";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;
            var message = "Exito";
            var code = 1;
            bool validacion = true;
            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, nid_Cotizacion, ParameterDirection.Input));

                OracleParameter P_NSTATUS = new OracleParameter("P_NSTATUS", OracleDbType.Int64, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int64, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_SMESSAGE.Size = 9000;

                parameter.Add(P_NSTATUS);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                message = P_SMESSAGE.Value?.ToString();
                code = int.Parse(P_NCODE.Value?.ToString());
                validacion = Convert.ToInt32(P_NSTATUS.Value.ToString()) == 1 ? true : false;

                if (code == 1)
                {
                    LogControl.save("UpdStatusQuotationTeq", message, "3");
                }
            }
            catch (Exception ex)
            {
                validacion = false;
                LogControl.save("UpdStatusQuotationTeq", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return validacion;
        }


        public SalidaErrorBaseVM updateAsegReniecVL(clientList item, validaTramaVM objValida = null)
        {
            var response = new SalidaErrorBaseVM();
            var sPackageName = ProcedureName.pkg_trama_CTL_Desactivado + ".VAL_DATA_CLIENT_VL";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, item.P_SIDDOC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Varchar2, item.P_NIDDOC_TYPE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DBIRTHDAT", OracleDbType.Varchar2, item.P_DBIRTHDAT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSEXCLIEN", OracleDbType.Varchar2, item.P_SSEXCLIEN, ParameterDirection.Input));
                if (objValida != null)
                {
                    parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, objValida.codRamo, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, objValida.codProducto, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, objValida.codUsuario, ParameterDirection.Input));
                }
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, objValida.codProceso == null ? item.P_NID_PROC : objValida.codProceso, ParameterDirection.Input));

                // OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, response.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 500, response.P_MESSAGE, ParameterDirection.Output);

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);


                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();

            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("updateAsegReniec", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public async Task<CalidadDatosResponseVM> GesCliente360Reniec(DataQualityReniecBM data, string token)
        {
            var response = new CalidadDatosResponseVM();

            try
            {
                string urlServicio = String.Format(ELog.obtainConfig("cliente360Reniec"));
                string jsonData = JsonHelper.Serialize(data);
                var jsonResponse = await WebServiceUtil.invocarServicio(jsonData, urlServicio, token);
                response = JsonHelper.Deserialize<CalidadDatosResponseVM>(jsonResponse);
            }
            catch (Exception ex)
            {
                string jsonDataError = JsonHelper.Serialize(data);
                LogControl.save("GesCliente360Reniec - Error", $"Error con data {jsonDataError} | Exception: {ex}", "3");
            }

            return response;
        }


        public DataTable prepareDataTable(IFormFile upload, DataTable dataTable, validaTramaVM objValida, ref int cantidadTrabajadores, ref int countTrama, ref SalidaTramaBaseVM responseMain)
        {
            DataTable dt = new DataTable();

            try
            {
                var itemPath = new PrintPolicyDA().GetPathsPrint(158).FirstOrDefault();

                if (itemPath != null)
                {
                    var response = ConvertToCSV(upload, objValida, dataTable, itemPath);
                    response = response.P_NCODE == "0" ? GenerateFiles(objValida, itemPath) : response;
                    limpiarTrama(objValida); // Limpiar información de trama Ecommerce
                    response = response.P_NCODE == "0" ? ExecuteBulkBatVL(response.P_SPATH_BAT) : response;
                    dt = response.P_NCODE == "0" ? ReadDataTableCTL(objValida, out cantidadTrabajadores, out countTrama) : null;

                    new SharedMethods().DeleteFiles(itemPath.SRUTA_DESTINO + "\\" + objValida.codProceso);

                    responseMain.P_COD_ERR = countTrama == 0 ? "3" : response.P_NCODE;
                    responseMain.P_MESSAGE = countTrama == 0 ? "La trama no tiene ninguna fila valida." : response.P_MESSAGE;
                    responseMain.P_CALIDAD = responseMain.P_COD_ERR == "3" ? 2 : responseMain.P_COD_ERR == "1" ? 2 : responseMain.P_CALIDAD;
                    dt = responseMain.P_COD_ERR == "3" ? null : responseMain.P_COD_ERR == "1" ? null : dt;
                }
                else
                {
                    responseMain.P_CALIDAD = 2;
                    responseMain.P_COD_ERR = "1";
                    responseMain.P_MESSAGE = "No se ha encontrado las rutas de configuración del formato";
                    dt = null;
                }
            }
            catch (Exception ex)
            {
                responseMain.P_CALIDAD = 2;
                responseMain.P_COD_ERR = "1";
                responseMain.P_MESSAGE = ex.ToString();
                dt = null;
            }


            return dt;
        }

        public valTramaError GetEstadoTrama(getEstadoTrama data)
        {
            string procedure = ProcedureName.pkg_val_tramas + ".SP_VAL_FIN_TRAMA";

            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;
            var response = new valTramaError();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.nid_proc, ParameterDirection.Input));
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_SMESSAGE.Size = 9000;
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameter);

                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("GetEstadoTrama", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return response;
        }

        public async Task<ErrorServiceVM> GetReniecStatus(int ramo)
        {
            var response = new ErrorServiceVM();
            var sPackageName = ProcedureName.pkg_val_tramas + ".REA_CLIENT_RENIEC";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, ramo, ParameterDirection.Input));
                // OUTPUT
                OracleParameter P_RESPUESTA = new OracleParameter("P_NINDICADOR", OracleDbType.Int32, response.P_RESPUESTA, ParameterDirection.Output);

                parameter.Add(P_RESPUESTA);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.P_RESPUESTA = Convert.ToInt32(P_RESPUESTA.Value.ToString());
            }
            catch (Exception)
            {
                response.P_RESPUESTA = 0;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public async Task<ErrorServiceVM> UdpReniecCliente(ReniecUdp data)
        {
            var response = new ErrorServiceVM();
            var sPackageName = ProcedureName.pkg_val_tramas + ".VAL_DATA_CLIENT";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                // INPUT
                parameter.Add(new OracleParameter("P_NIDPROC", OracleDbType.Varchar2, data.P_NIDPROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, data.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, data.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, data.P_NUSERCODE, ParameterDirection.Input));

                // OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, response.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, response.P_SMESSAGE, ParameterDirection.Output);

                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.P_NCODE = P_NCODE.Value.ToString();
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();

                if (response.P_NCODE == "1")
                {
                    LogControl.save("GetReniecStatus", $"Error en proceso {data.P_NIDPROC} | P_NCODE: {response.P_NCODE} | P_SMESSAGE: {response.P_SMESSAGE}", "3");
                }
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("GetReniecStatus", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public async Task<DataTable> spGetTramaDtable(string nid_proc)
        {
            var sPackageName = ProcedureName.pkg_val_tramas + ".SP_GET_DTABLE";
            var parameter = new List<DbParameter>();
            OracleDataReader odr = null;

            try
            {
                // INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, nid_proc, ParameterDirection.Input));

                // OUTPUT
                OracleParameter P_DTABLE = new OracleParameter("P_DTABLE", OracleDbType.Clob, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);

                parameter.Add(P_DTABLE);
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);

                string table = P_DTABLE.Value?.ToString();
                if (string.IsNullOrWhiteSpace(table)) return null;

                return await Task.Run(() => JsonHelper.Deserialize<DataTable>(table));
            }
            catch (Exception ex)
            {
                LogControl.save("spGetTramaDtable", ex.ToString(), "3");
                return null;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public void listTramaError(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true, int validaTramaMasiva = 0)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter("C_TABLE_ENDOSO", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            OracleDataReader dr = null;

            var errorDictionary = errorList.insuredErrorList
                .Where(x => !string.IsNullOrEmpty(x.NID_REG))
                .GroupBy(x => x.NID_REG)
                .ToDictionary(g => g.Key, g => g.First());

            try
            {
                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT($"{ProcedureName.pkg_val_tramas}.SP_LIST_TRAMA_DET_ERROR_SCTR", parameters);

                if (dr.HasRows)
                {
                    ProcesarCursorErrores(dr, errorDictionary, errorList);
                }

                if (dr.NextResult() && dr.HasRows)
                {
                    ProcesarCursorCambios(dr, errorList);
                }

                errorList.P_NCOD_ERROR = 0;
                errorList.P_SMESSAGE = "Se obtuvo la respuesta con exito.";
            }
            catch (Exception ex)
            {
                errorList.P_NCOD_ERROR = 1;
                errorList.P_SMESSAGE = ex.ToString();
                LogControl.save("listTramaError", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }
        }

        private void ProcesarCursorErrores(OracleDataReader dr, Dictionary<string, ErrorDataQuality> errorDictionary, InsuredDataQuality errorList)
        {
            var policyDA = new PolicyDA();

            while (dr.Read())
            {
                var item = MapErrorDataQuality(dr);

                if (errorDictionary.TryGetValue(item.NID_REG, out var existingItem))
                {
                    ActualizarErrorExistente(existingItem, item);
                    policyDA.valMensajeError(existingItem, item);
                    SincronizarCamposFaltantes(existingItem, item);
                }
                else
                {
                    errorDictionary[item.NID_REG] = item;
                    errorList.insuredErrorList.Add(item);
                    policyDA.valMensajeError(item, item);
                }
            }
        }

        private void SincronizarCamposFaltantes(ErrorDataQuality existingItem, ErrorDataQuality item)
        {
            existingItem.SLASTNAME_FIX = existingItem.SLASTNAME_FIX ?? item.SLASTNAME_FIX;
            existingItem.SLASTNAME2_FIX = existingItem.SLASTNAME2_FIX ?? item.SLASTNAME2_FIX;
            existingItem.SFIRSTNAME_FIX = existingItem.SFIRSTNAME_FIX ?? item.SFIRSTNAME_FIX;
            existingItem.DBIRTHDAT_FIX = existingItem.DBIRTHDAT_FIX ?? item.DBIRTHDAT_FIX;
            existingItem.NID_PROC = existingItem.NID_PROC ?? item.NID_PROC;

            if (string.IsNullOrWhiteSpace(existingItem.SSEXCLIEN_FIX))
            {
                existingItem.SSEXCLIEN_FIX = item.SSEXCLIEN_FIX;
            }
        }

        private void ProcesarCursorCambios(OracleDataReader dr, InsuredDataQuality errorList)
        {
            try
            {
                while (dr.Read())
                {
                    errorList.changeList.Add(MapChangesVM(dr));
                }
            }
            catch (Exception)
            {
            }
        }

        private ErrorDataQuality MapErrorDataQuality(OracleDataReader dr)
        {
            return new ErrorDataQuality
            {
                NID_PROC = GetValue(dr, "NID_PROC"),
                NID_REG = GetValue(dr, "NID_REG"),
                NID_ERROR = GetValue(dr, "NID_ERROR"),
                SERROR_MESSAGE = dr["SERROR"] == DBNull.Value ? "" : $"{dr["SERROR"]}\r",
                SERROR_TYPE = GetValue(dr, "STIPO"),
                SFIRSTNAME_FIX = GetValue(dr, "SNOMBRES_CORREC"),
                SLASTNAME_FIX = GetValue(dr, "SAPE_PATERNO_CORREC"),
                SLASTNAME2_FIX = GetValue(dr, "SAPE_MATERNO_CORREC"),
                SAPE_CASADA_CORREC = GetValue(dr, "SAPE_CASADA_CORREC"),
                SSEXCLIEN_FIX = GetValue(dr, "SSEXCLIEN_CORREC"),
                DBIRTHDAT_FIX = GetValue(dr, "DBIRTHDAT_CORREC"),
                NIDDOC_TYPE = GetValue(dr, "NIDDOC_TYPE"),
                SIDDOC = GetValue(dr, "SIDDOC"),
                SLASTNAME = GetValue(dr, "SLASTNAME"),
                SLASTNAME2 = GetValue(dr, "SLASTNAME2"),
                SFIRSTNAME = GetValue(dr, "SFIRSTNAME"),
                SSEXCLIEN = GetValue(dr, "SSEXCLIEN"),
                DBIRTHDAT = GetValue(dr, "DBIRTHDAT"),
                NMODULEC = GetValue(dr, "NMODULEC") == "NULL" ? string.Empty : GetValue(dr, "NMODULEC"),
                NREMUNERACION = GetValue(dr, "NREMUNERACION"),
                SE_MAIL = GetValue(dr, "SE_MAIL"),
                SPHONE = GetValue(dr, "SPHONE"),
                NIDCLIENTLOCATION = GetValue(dr, "NIDCLIENTLOCATION"),
                NCOD_NETEO = GetValue(dr, "NCOD_NETEO"),
                NNATIONALITY = GetValue(dr, "NNATIONALITY")
            };
        }

        private ChangesVM MapChangesVM(OracleDataReader dr)
        {
            return new ChangesVM
            {
                NID_COTIZACION = GetValue(dr, "NID_COTIZACION", false),
                NID_PROC = GetValue(dr, "NID_PROC", false),
                NIDDOC_TYPE = GetValue(dr, "NIDDOC_TYPE", false),
                SIDDOC = GetValue(dr, "SIDDOC", false),
                SFIRSTNAME = GetValue(dr, "SFIRSTNAME", false),
                SLASTNAME = GetValue(dr, "SLASTNAME", false),
                SLASTNAME2 = GetValue(dr, "SLASTNAME2", false),
                SSEXCLIEN = GetValue(dr, "SSEXCLIEN", false),
                SE_MAIL = GetValue(dr, "SE_MAIL"),
                SPHONE = GetValue(dr, "SPHONE", false),
                DBIRTHDAT = GetValue(dr, "DBIRTHDAT", false),
                NREMUNERACION = GetValue(dr, "NREMUNERACION", false),
                SFIRSTNAME_NEW = GetValue(dr, "SFIRSTNAME_NEW", false),
                SLASTNAME_NEW = GetValue(dr, "SLASTNAME_NEW", false),
                SLASTNAME2_NEW = GetValue(dr, "SLASTNAME2_NEW", false),
                SSEXCLIEN_NEW = GetValue(dr, "SSEXCLIEN_NEW", false),
                SE_MAIL_NEW = GetValue(dr, "SE_MAIL_NEW"),
                SPHONE_NEW = GetValue(dr, "SPHONE_NEW", false),
                DBIRTHDAT_NEW = GetValue(dr, "DBIRTHDAT_NEW", false),
                NREMUNERACION_NEW = GetValue(dr, "NREMUNERACION_NEW", false)
            };
        }

        private void ActualizarErrorExistente(ErrorDataQuality existente, ErrorDataQuality nuevo)
        {
            if (!existente.SERROR_TYPE.Contains(nuevo.SERROR_TYPE))
            {
                existente.SERROR_TYPE = nuevo.SERROR_TYPE;
            }

            bool esErrorReg2Invalido = nuevo.NID_REG == "2" &&
                (nuevo.SERROR_MESSAGE.Contains("apellido paterno") || nuevo.SERROR_MESSAGE.Contains("nombre"));

            if (!esErrorReg2Invalido)
            {
                existente.SERROR_MESSAGE += nuevo.SERROR_MESSAGE;
            }
        }

        private string GetValue(OracleDataReader dr, string col, bool trim = true)
        {
            var val = dr[col];
            if (val == DBNull.Value) return string.Empty;
            return trim ? val.ToString().Trim() : val.ToString();
        }

        public void UpdateConsultaCotizacion(UpdateStatusQuotationBM data)
        {
            var response = new GenericResponseVM();
            var sPackageName = ProcedureName.sp_UpdateConsultaCotizacion;
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NroCotizacion, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);

                response.ErrorCode = 0;
            }
            catch (Exception ex)
            {
                response.ErrorCode = 1;
                response.MessageError = ex.ToString();
                LogControl.save("UpdateConsultaCotizacion", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public SalidaErrorBaseVM UpdateSalaryCabVley(TopeRemVley obj)
        {
            var response = new SalidaErrorBaseVM();
            var ProcedureName = "UPD_TOPE_REM_EXC_VLEY";
            List<OracleParameter> parameter = new List<OracleParameter>();

            try
            {
                // INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, obj.P_NID_PROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, obj.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTOPE_REM", OracleDbType.Int64, obj.P_NTOPE_REM, ParameterDirection.Input));

                // OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                P_SMESSAGE.Size = 5000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                this.ExecuteByStoredProcedureVT(ProcedureName, parameter);
                response.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_MESSAGE = P_SMESSAGE.Value.ToString().Trim();

            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 0;
                LogControl.save("UpdateSalaryCabVley", ex.ToString(), "3");
            }

            return response;
        }

        public UpdateStatusQuotationVM UpdStatusQuotationVL(UpdStatusQuotationBM request)
        {
            var sPackageName = ProcedureName.pkg_UpdStatusQuotation_VL + ".SP_UPD_STATUS_QUOT_VL";
            List<OracleParameter> parameter = new List<OracleParameter>();
            var response = new UpdateStatusQuotationVM();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.NroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SUSER", OracleDbType.Varchar2, request.Username, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOPCION", OracleDbType.Int64, request.Opcion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTATE", OracleDbType.Varchar2, request.Estado, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_CJSON", OracleDbType.Clob, request.CJSON, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_NSUCCESS = new OracleParameter("P_NSUCCESS", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SERRORS = new OracleParameter("P_SERRORS", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter L_SUSERCODE = new OracleParameter("L_SUSERCODE", OracleDbType.Varchar2, ParameterDirection.Output);
                P_SERRORS.Size = 5000;
                L_SUSERCODE.Size = 100;

                parameter.Add(P_NCODE);
                parameter.Add(P_NSUCCESS);
                parameter.Add(P_SERRORS);
                parameter.Add(L_SUSERCODE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.P_SERRORS = P_SERRORS.Value.ToString();
                response.P_SUSERCODE = L_SUSERCODE.Value.ToString();
                response.P_NCODE = P_NCODE.Value != DBNull.Value && Convert.ToInt32(P_NCODE.Value.ToString()) == 1;
                response.P_NSUCCESS = P_NSUCCESS.Value != DBNull.Value && Convert.ToInt32(P_NSUCCESS.Value.ToString()) == 1;
            }
            catch (Exception ex)
            {
                response.P_SERRORS = ex.ToString();
                response.P_NCODE = false;
                LogControl.save("UpdStatusQuotationVL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public UpdateStatusQuotationVM SetDataVL(UpdStatusQuotationBM request)
        {
            var sPackageName = ProcedureName.pkg_UpdStatusQuotation_VL + ".SP_BULK_DATA_VL";
            List<OracleParameter> parameter = new List<OracleParameter>();
            var response = new UpdateStatusQuotationVM();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.NroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.IdProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOPCION", OracleDbType.Int64, request.Opcion, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SERRORS = new OracleParameter("P_SERRORS", OracleDbType.Varchar2, ParameterDirection.Output);
                P_SERRORS.Size = 5000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SERRORS);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.P_SERRORS = P_SERRORS.Value.ToString();
                response.P_NCODE = P_NCODE.Value != DBNull.Value && Convert.ToInt32(P_NCODE.Value.ToString()) == 0;
            }
            catch (Exception ex)
            {
                response.P_SERRORS = ex.ToString();
                response.P_NCODE = false;
                LogControl.save("UpdStatusQuotationVL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public GenericResponseVM ProcesaRangos(UpdStatusQuotationBM request)
        {
            var sPackageName = ProcedureName.pkg_UpdStatusQuotation_VL + ".SP_JOB_PROCESA_RANGOS";
            List<OracleParameter> parameter = new List<OracleParameter>();
            var response = new GenericResponseVM();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.NroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.IdProceso, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SERRORS = new OracleParameter("P_SERRORS", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_TRANSAC = new OracleParameter("P_TRANSAC", OracleDbType.Varchar2, ParameterDirection.Output);
                OracleParameter P_GENERIC_FLAG = new OracleParameter("P_GENERIC_FLAG", OracleDbType.Int32, ParameterDirection.Output);
                P_SERRORS.Size = 5000;
                P_TRANSAC.Size = 5000;

                parameter.Add(P_NCODE);
                parameter.Add(P_SERRORS);
                parameter.Add(P_TRANSAC);
                parameter.Add(P_GENERIC_FLAG);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.MessageError = P_SERRORS.Value.ToString();
                response.ErrorCode = Convert.ToInt32(P_NCODE.Value.ToString());
                response.GenericFlag = Convert.ToInt32(P_GENERIC_FLAG.Value.ToString());
                response.Transaction = Convert.ToString(P_TRANSAC.Value.ToString());
            }
            catch (Exception ex)
            {
                response.MessageError = ex.ToString();
                response.ErrorCode = 1;
                response.GenericFlag = 0;
                LogControl.save("UpdStatusQuotationVL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public void GetCotizadorVley(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM response, int isRateProposal = 0)
        {
            if (response.P_COD_ERR == "0")
            {
                using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
                {
                    using (OracleCommand cmd = new OracleCommand())
                    {
                        try
                        {
                            OracleDataReader dr;

                            cmd.Connection = cn;
                            cmd.CommandText = ProcedureName.pkg_pd_calculos + ".SP_GET_COTIZADOR";
                            cmd.CommandType = CommandType.StoredProcedure;

                            string json = JsonHelper.Serialize(validaTramaBM.P_JTASAS).ToString();

                            cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, validaTramaBM.NID_PROC, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_COMMISSION", OracleDbType.Int32, validaTramaBM.NTYPE_COMMISSION, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NCOMMISSION_VALUE", OracleDbType.Int32, validaTramaBM.NTARIFA_COMMISSION, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, validaTramaBM.P_NBRANCH, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, validaTramaBM.P_NPRODUCT, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, validaTramaBM.NID_COTIZACION, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, validaTramaBM.NTYPE_TRANSAC, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_FLAG_RECOT", OracleDbType.Int32, validaTramaBM.SFLAGRECOT, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_JSON_PROPUESTA", OracleDbType.Varchar2, json == "null" ? null : json, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NIS_RATE_PROPOSAL", OracleDbType.Int32, isRateProposal, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Varchar2, validaTramaBM.DEFFECDATE, ParameterDirection.Input));
                            cmd.Parameters.Add(new OracleParameter("P_NFREQ_PAYMENT", OracleDbType.Int32, validaTramaBM.NPAYFREQ, ParameterDirection.Input));

                            cmd.Parameters.Add(new OracleParameter("C_CATEGORIA", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(new OracleParameter("C_TASA_X_PLAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(new OracleParameter("C_DET_PLAN", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(new OracleParameter("C_AMOUNT_PRIMA", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(new OracleParameter("C_AMOUNT_DET_TOTAL", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

                            var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                            var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                            P_MESSAGE.Size = 4000;

                            cmd.Parameters.Add(P_COD_ERR);
                            cmd.Parameters.Add(P_MESSAGE);




                            cn.Open();
                            dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                            if (dr.HasRows)
                            {
                                string SCATE = "";
                                while (dr.Read())
                                {
                                    var item = new CategoryQuotationVM();
                                    item.SCATEGORIA = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                                    item.SCATEGORIA_view = (dr["SCATEGORIA"].ToString() == SCATE) ? "" : dr["SCATEGORIA"].ToString();//GCAA 28/09/2023
                                    item.NCOUNT = dr["NCOUNT"] == DBNull.Value ? 0 : int.Parse(dr["NCOUNT"].ToString());
                                    item.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();//GCAA 28/09/2023
                                    item.NTOTAL_PLANILLA = dr["NTOTAL_PLANILLA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTOTAL_PLANILLA"].ToString());
                                    item.NTASA = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                                    item.ProposalRate = dr["NTASA_PR"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA_PR"].ToString());
                                    item.ModuleCode = dr["NMODULEC"] == DBNull.Value ? 0 : int.Parse(dr["NMODULEC"].ToString());
                                    SCATE = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                                    response.categoryList.Add(item);
                                }

                                dr.NextResult();

                                while (dr.Read())
                                {
                                    var item = new RateXPlanQuotationVM();
                                    item.NTASA = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                                    response.rateByPlanList.Add(item);
                                }

                                dr.NextResult();

                                while (dr.Read())
                                {
                                    var item = new DetailPlanQuotationVM();
                                    item.PRIMA_MINIMA = dr["PRIMA_MINIMA"] == DBNull.Value ? 0.0 : double.Parse(dr["PRIMA_MINIMA"].ToString());
                                    item.DET_PLAN = dr["DET_PLAN"] == DBNull.Value ? "" : dr["DET_PLAN"].ToString();
                                    item.COD_PLAN = dr["COD_PLAN"] == DBNull.Value ? 0 : Convert.ToInt32(dr["COD_PLAN"].ToString());
                                    response.detailPlanList.Add(item);
                                }

                                dr.NextResult();

                                while (dr.Read())
                                {
                                    var item = new AmountPremiumQuotationVM();
                                    double Tasa = 0.0;
                                    item.SCATEGORIA = dr["SCATEGORIA"] == DBNull.Value ? "" : dr["SCATEGORIA"].ToString();
                                    item.SRANGO_EDAD = dr["SEDADES"] == DBNull.Value ? "" : dr["SEDADES"].ToString();
                                    Tasa = dr["NTASA"] == DBNull.Value ? 0.0 : double.Parse(dr["NTASA"].ToString());
                                    item.NTASA = Tasa;
                                    item.NPREMIUMN_MEN = dr["NPREMIUMN_MEN"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_MEN"].ToString());
                                    item.NPREMIUMN_BIM = dr["NPREMIUMN_BIM"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_BIM"].ToString());
                                    item.NPREMIUMN_TRI = dr["NPREMIUMN_TRI"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_TRI"].ToString());
                                    item.NPREMIUMN_SEM = dr["NPREMIUMN_SEM"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_SEM"].ToString());
                                    item.NPREMIUMN_ANU = dr["NPREMIUMN_ANU"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_ANU"].ToString());
                                    item.NPREMIUMN_TOT = dr["NPREMIUMN_TOT"] == DBNull.Value ? 0.0 : double.Parse(dr["NPREMIUMN_TOT"].ToString());

                                    response.amountPremiumList.Add(item);
                                }

                                dr.NextResult();

                                while (dr.Read())
                                {
                                    var item = new AmountDetailTotalQuotationVM();
                                    item.SDESCRIPCION = dr["SDESCRIPCION"] == DBNull.Value ? "" : dr["SDESCRIPCION"].ToString();
                                    item.NAMOUNT_MEN = dr["NAMOUNT_MEN"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_MEN"].ToString());
                                    item.NAMOUNT_BIM = dr["NAMOUNT_BIM"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_BIM"].ToString());
                                    item.NAMOUNT_TRI = dr["NAMOUNT_TRI"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_TRI"].ToString());
                                    item.NAMOUNT_SEM = dr["NAMOUNT_SEM"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_SEM"].ToString());
                                    item.NAMOUNT_ANU = dr["NAMOUNT_ANU"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_ANU"].ToString());
                                    item.NAMOUNT_TOT = dr["NAMOUNT_TOT"] == DBNull.Value ? 0.0 : double.Parse(dr["NAMOUNT_TOT"].ToString());

                                    response.amountDetailTotalList.Add(item);
                                }

                                dr.Close();

                            }

                            ELog.CloseConnection(dr);


                            response.P_COD_ERR = P_COD_ERR.Value.ToString();
                            response.P_MESSAGE = P_MESSAGE.Value.ToString();


                        }
                        catch (Exception ex)
                        {
                            response.P_COD_ERR = "1";
                            response.P_MESSAGE = ex.ToString();
                            LogControl.save("readInfoTrama", ex.ToString(), "3");
                        }
                        finally
                        {
                            if (cn.State == ConnectionState.Open) cn.Close();
                        }
                    }
                }
            }
        }

        public bool ValidateCotizador(int NidCotizacion, int NidBranch, int NidProduct, int NTypeTransac)
        {
            bool result = false;
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var conn = new OracleConnection(connectionString))
                using (var cmd = new OracleCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = ProcedureName.pkg_pd_calculos + ".SP_VALIDATE_TRANSAC"; ;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, NTypeTransac, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, NidCotizacion, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, NidBranch, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, NidProduct, ParameterDirection.Input));
                    var RESULTADO = new OracleParameter("P_NRESULT", OracleDbType.Int32, ParameterDirection.Output);
                    cmd.Parameters.Add(RESULTADO);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    result = Convert.ToInt32(RESULTADO.Value.ToString()) == 1 ? true : false;
                }

            }
            catch (Exception ex)
            {
                result = false;
                LogControl.save("ValidateCotizador", ex.ToString(), "3");

            }

            return result;
        }
        //INI- CREA MOVIMIENTO DE APROBACION VL--
        public bool PD_FLAG_APROCOT()
        {
            bool result = false;
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var conn = new OracleConnection(connectionString))
                using (var cmd = new OracleCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "SP_PD_FLAG_APROCOT"; ;
                    cmd.CommandType = CommandType.StoredProcedure;

                    var P_NFLAG = new OracleParameter("P_NFLAG", OracleDbType.Int32, ParameterDirection.Output);
                    cmd.Parameters.Add(P_NFLAG);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    result = Convert.ToInt32(P_NFLAG.Value.ToString()) == 1 ? true : false;
                }

            }
            catch (Exception)
            {
                result = false;
                //LogControl.save("PD_FLAG_APROCOT", ex.ToString(), "3");

            }

            return result;
        }
        //FIN- CREA MOVIMIENTO DE APROBACION VL--

        public SourceXClientVM ClientAgeStatus(ClientAgeStatusBM data, int flag_delete = 0)
        {
            var parameters = new List<OracleParameter>();
            var response = new SourceXClientVM();
            string storedProcedureName = ProcedureName.pkg_quotation_process_vigp + ".SP_INS_TBL_PD_CLIENT_AGE_STATUS";
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.NidProc, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.NidCotizacion, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SDOC", OracleDbType.Varchar2, data.Sdoc, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_IS_LEGAL_AGE", OracleDbType.Int32, data.IsLegalAge, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NROLE", OracleDbType.Int32, data.Nrole, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_FLAG_DELETE", OracleDbType.Int32, flag_delete, ParameterDirection.Input));

                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                P_MESSAGE.Size = 5000;

                parameters.Add(P_MESSAGE);
                parameters.Add(P_NCODE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameters);

                response.p_NCODE = int.TryParse(P_NCODE.Value?.ToString(), out int result) ? result : 0;
                response.p_MESSAGE = P_MESSAGE.Value?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                response.p_NCODE = 1;
                response.p_MESSAGE = ex.ToString();
                LogControl.save("ClientAgeStatus", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return response;
        }

        public void InsQuotationSendDevmente(QuotationSendToDevmente data)
        {
            QuotationSendToDevmente result = new QuotationSendToDevmente();
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var conn = new OracleConnection(connectionString))
                using (var cmd = new OracleCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = ProcedureName.pkg_pd_quotation_to_devmente + ".SP_INS_QUOTATION_SEND"; ;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_TRX_CODE", OracleDbType.Varchar2, data.P_TRX_CODE, ParameterDirection.Input));
                    var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                    var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                    P_SMESSAGE.Size = 9999;

                    cmd.Parameters.Add(P_NCODE);
                    cmd.Parameters.Add(P_SMESSAGE);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();

                    if (result.P_NCODE != 0)
                    {
                        LogControl.save("InsQuotationSendDevmente", $"Data: Cotizacion=> {data.P_NID_COTIZACION} || Transaccion => {data.P_TRX_CODE} || Error => {result.P_SMESSAGE}", "3");
                    }

                }

            }
            catch (Exception ex)
            {
                LogControl.save("InsQuotationSendDevmente", $"Data: Cotizacion=> {data.P_NID_COTIZACION} || Transaccion => {data.P_TRX_CODE} || Error => {ex}", "3");
            }

        }

        public void UpdQuotationSendDevmente(QuotationSendToDevmente data)
        {
            QuotationSendToDevmente result = new QuotationSendToDevmente();
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var conn = new OracleConnection(connectionString))
                using (var cmd = new OracleCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = ProcedureName.pkg_pd_quotation_to_devmente + ".SP_UPD_QUOTATION_STATUS"; ;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NSTATUS", OracleDbType.Int32, data.P_NSTATUS, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_SRESULT", OracleDbType.Varchar2, data.P_SRESULT, ParameterDirection.Input));
                    var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                    var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                    P_SMESSAGE.Size = 9999;

                    cmd.Parameters.Add(P_NCODE);
                    cmd.Parameters.Add(P_SMESSAGE);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                    result.P_SMESSAGE = P_SMESSAGE.Value.ToString();

                    if (result.P_NCODE != 0)
                    {
                        LogControl.save("UpdQuotationSendDevmente", $"Data: Cotizacion=> {data.P_NID_COTIZACION} || Transaccion => {data.P_TRX_CODE} || Error => {result.P_SMESSAGE}", "3");
                    }

                }

            }
            catch (Exception ex)
            {
                LogControl.save("UpdQuotationSendDevmente", $"Data: Cotizacion=> {data.P_NID_COTIZACION} || Transaccion => {data.P_TRX_CODE} || Error => {ex}", "3");
            }

        }

        public bool GetFlagRMV(int? nbranch, int? nproduct)
        {
            bool result = false;
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var conn = new OracleConnection(connectionString))
                using (var cmd = new OracleCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = ProcedureName.pkg_rmv_vl + ".SP_PD_GET_ONOFF_RMV";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, nbranch, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, nproduct, ParameterDirection.Input));

                    var response = new OracleParameter("P_NFLAG_RMV", OracleDbType.Int32, ParameterDirection.Output);
                    cmd.Parameters.Add(response);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    result = Convert.ToInt32(response.Value.ToString()) == 1;
                }

            }
            catch (Exception)
            {
                result = false;
                //LogControl.save("GetFlagRMV", ex.ToString(), "3");

            }

            return result;
        }

        public RMVVM GetRMV(RMVBM request)
        {
            RMVVM result = new RMVVM();
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var conn = new OracleConnection(connectionString))
                using (var cmd = new OracleCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = ProcedureName.pkg_rmv_vl + ".SP_GET_RMV";
                    cmd.CommandType = CommandType.StoredProcedure;

                    OracleDataReader dr;

                    cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.NBRANCH, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.NPRODUCT, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NIDPROFILE", OracleDbType.Int32, request.NIDPROFILE, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, request.NTIP_RENOV, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.NPAYFREQ, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.NID_PROC, ParameterDirection.Input));
                    //--INI<SD-85936 - 12/06/2026>--
                    cmd.Parameters.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, request.SCLIENT_CONTR, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.NID_COTIZACION, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, request.NTYPE_TRANSAC, ParameterDirection.Input));
                    //--FIN<SD-85936 - 12/06/2026>--
                    OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                    OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                    OracleParameter P_NFLAG_RMV = new OracleParameter("P_NFLAG_RMV", OracleDbType.Int32, ParameterDirection.Output);
                    OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                    P_NCODE.Size = 4000;
                    P_SMESSAGE.Size = 4000;

                    cmd.Parameters.Add(P_NCODE);
                    cmd.Parameters.Add(P_SMESSAGE);
                    cmd.Parameters.Add(P_NFLAG_RMV);
                    cmd.Parameters.Add(C_TABLE);

                    conn.Open();
                    dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                    result.TypeRMVList = dr.ReadRowsList<TypeRMV>();
                    dr.Close();

                    ELog.CloseConnection(dr);

                    result.FlagRMV = Convert.ToInt32(P_NFLAG_RMV.Value.ToString());

                    if (Convert.ToInt32(P_NCODE.Value.ToString()) != 0)
                    {
                        LogControl.save("GetRMV", $"Data: NID_PROC=> {request.NID_PROC} || Error => {P_SMESSAGE.Value}", "3");
                    }

                }

            }
            catch (Exception ex)
            {
                //result = false;
                LogControl.save("GetRMV", ex.ToString(), "3");

            }

            return result;
        }
        public QuotationResponseVM SP_PD_UPD_COTIZACION_CAB_RMV(int cotizacion, int P_NFACTURA_VENCIDO, int P_NTYPEFACT_VENCIDO, int P_NCOMMIT, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_rmv_vl + ".SP_PD_UPD_COTIZACION_CAB_RMV";
            List<OracleParameter> parameter = new List<OracleParameter>();
            QuotationResponseVM result = new QuotationResponseVM();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, cotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFACTURA_VENCIDO", OracleDbType.Int32, P_NFACTURA_VENCIDO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPEFACT_VENCIDO", OracleDbType.Int32, P_NTYPEFACT_VENCIDO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMMIT", OracleDbType.Int32, P_NCOMMIT, ParameterDirection.Input));
                //OUTPUT
                OracleParameter P_SMESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_NCOD_ERR", OracleDbType.Int32, result.P_NCODE, ParameterDirection.Output);
                P_SMESSAGE.Size = 9000;

                parameter.Add(P_SMESSAGE);
                parameter.Add(P_NCODE);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    //result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    //result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                    result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                result.P_SMESSAGE = ex.ToString();
                result.P_NCODE = 1;
                LogControl.save("SP_PD_UPD_COTIZACION_CAB_RMV", ex.ToString(), "3");
            }

            return result;
        }
        //--INI<SD-85936 - 12/06/2026>--
        public void getValRMV(RMVBM request, ref SalidaTramaBaseVM response)
        {
            var connectionString = WSPlataforma.Util.AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var conn = new OracleConnection(connectionString))
                using (var cmd = new OracleCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = ProcedureName.pkg_rmv_vl + ".SP_VAL_TRANSACTION_RMV";
                    cmd.CommandType = CommandType.StoredProcedure;

                    OracleDataReader dr;
                    cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.NID_COTIZACION, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.NBRANCH, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.NPRODUCT, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, request.NPOLICY, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NIDPROFILE", OracleDbType.Int64, request.NIDPROFILE, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, request.NTIP_RENOV, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.NPAYFREQ, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.NID_PROC, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_SJSONAMOUNT", OracleDbType.Clob, request.SJSONAMOUNT, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, request.NTYPE_TRANSAC, ParameterDirection.Input));
                    cmd.Parameters.Add(new OracleParameter("P_NTYPE_END", OracleDbType.Int32, request.NTYPE_END, ParameterDirection.Input));
                    OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                    OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                    P_NCODE.Size = 4000;
                    P_SMESSAGE.Size = 4000;

                    cmd.Parameters.Add(P_NCODE);
                    cmd.Parameters.Add(P_SMESSAGE);

                    conn.Open();
                    dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);
                    dr.Close();

                    ELog.CloseConnection(dr);

                    response.P_COD_ERR = P_NCODE.Value.ToString();
                    response.P_MESSAGE = P_SMESSAGE.Value.ToString();

                }

            }
            catch (Exception ex)
            {
                //result = false;
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.ToString();
                LogControl.save("GetRMV", ex.ToString(), "3");

            }
        }

        public List<QuotationCoverVM> GetQuotationCoverByNumQuotation(long nroCotizacion)
        {
            List<QuotationCoverVM> covers = new List<QuotationCoverVM>();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.sp_InfoCotCover;

            OracleDataReader dr = null;
            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                string[] arrayCursor = { "C_TABLE" };
                OracleParameter C_TABLE = new OracleParameter(arrayCursor[0], OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, arrayCursor, parameter);

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        QuotationCoverVM coverVM = new QuotationCoverVM();
                        coverVM.COD_COVER = dr["COD_COVER"] == DBNull.Value ? 0 : Convert.ToInt32(dr["COD_COVER"].ToString());
                        coverVM.DES_COVER = dr["DES_COVER"] == DBNull.Value ? "" : Convert.ToString(dr["DES_COVER"].ToString());
                        coverVM.RMA = dr["RMA"] == DBNull.Value ? "0" : Convert.ToString(dr["RMA"].ToString());
                        coverVM.CAPITAL_MAX = dr["CAPITAL_MAX"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["CAPITAL_MAX"].ToString());

                        covers.Add(coverVM);
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetQuotationCoverByNumQuotation", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return covers;
        }

        public PremiumFixVM ReverseMovementsIncomplete(PremiumFixBM request)
        {
            var response = new PremiumFixVM();
            var sPackageName = ProcedureName.pkg_Cotizacion + ".REVERSE_MOVEMENTS";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.quotation, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.codBranch, ParameterDirection.Input));
                // OUTPUT
                OracleParameter P_SMESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 200, response.desError, ParameterDirection.Output);
                OracleParameter P_NCODE = new OracleParameter("P_COD_ERR", OracleDbType.Int32, response.codError, ParameterDirection.Output);
                parameter.Add(P_SMESSAGE);
                parameter.Add(P_NCODE);

                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.codUsuario ?? 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.codProceso, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                response.codError = Convert.ToInt32(P_NCODE.Value.ToString());
                response.desError = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                response = new PremiumFixVM()
                {
                    codError = 1,
                    desError = ex.ToString(),
                };
                LogControl.save("ReverseMovementsIncomplete", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }
    }
}