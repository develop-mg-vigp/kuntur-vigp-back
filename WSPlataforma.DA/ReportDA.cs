using ClosedXML.Excel;
using Oracle.ManagedDataAccess.Client;
using SpreadsheetLight;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using WSPlataforma.Entities.ReportModel.BindingModel;
using WSPlataforma.Entities.ReportModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class ReportDA : ConnectionBase
    {
        public List<ChannelTypeVM> GetChannelTypeAllList()
        {
            List<ChannelTypeVM> contactTypeList = new List<ChannelTypeVM>();
            List<OracleParameter> parameter = new List<OracleParameter>();

            try
            {
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, contactTypeList, ParameterDirection.Output);

                parameter.Add(C_TABLE);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(ProcedureName.pkg_ReportesPD + ".REA_CANAL", parameter);
                while (odr.Read())
                {
                    ChannelTypeVM item = new ChannelTypeVM();
                    item.NID_TYPE_CHANNEL = odr["NID_TYPE_CHANNEL"] == DBNull.Value ? 0 : double.Parse(odr["NID_TYPE_CHANNEL"].ToString());
                    item.SDES_TYPE_CHANNEL = odr["SDES_TYPE_CHANNEL"] == DBNull.Value ? "" : odr["SDES_TYPE_CHANNEL"].ToString();

                    contactTypeList.Add(item);
                }

                ELog.CloseConnection(odr);

            }
            catch (Exception ex)
            {
                LogControl.save("GetChannelTypeAllList", ex.ToString(), "3");
            }

            return contactTypeList;
        }

        public List<DocumentTypeQRVM> DocumentTypeQuotationReport()
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<DocumentTypeQRVM> listDocumentType = new List<DocumentTypeQRVM>();

            string storedProcedureName = ProcedureName.pkg_ReportesPD + ".REA_TIPO_DOCUMENTO";

            try
            {
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        DocumentTypeQRVM item = new DocumentTypeQRVM();
                        item.NIDDOC_TYPE = odr["NIDDOC_TYPE"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NIDDOC_TYPE"].ToString());
                        item.SDESCRIPT = odr["SDESCRIPT"] == DBNull.Value ? string.Empty : odr["SDESCRIPT"].ToString();
                        listDocumentType.Add(item);
                    }
                }

                ELog.CloseConnection(odr);

            }
            catch (Exception)
            {
                throw;
            }

            return listDocumentType;

        }

        public List<RequestAllTypeVM> GetRequestAllList()
        {
            List<RequestAllTypeVM> contactTypeList = new List<RequestAllTypeVM>();
            List<OracleParameter> parameter = new List<OracleParameter>();

            try
            {
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, contactTypeList, ParameterDirection.Output);

                parameter.Add(C_TABLE);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVTQA(ProcedureName.pkg_ReporteIndicadores + ".READ_TIPO_SOLICITUD", parameter);
                while (odr.Read())
                {
                    RequestAllTypeVM item = new RequestAllTypeVM();
                    item.NTYPE_MOVEMENT = odr["NTYPE_MOVEMENT"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NTYPE_MOVEMENT"].ToString());
                    item.SDESCRIPT = odr["SDESCRIPT"] == DBNull.Value ? string.Empty : odr["SDESCRIPT"].ToString();

                    contactTypeList.Add(item);
                }

                ELog.CloseConnection(odr);

            }
            catch (Exception ex)
            {
                LogControl.save("GetRequestAllList", ex.ToString(), "3");
            }

            return contactTypeList;
        }

        public List<UsersReportPRVM> ObtenerUsersList(string productId, string branch)
        {
            List<OracleParameter> parameters = new List<OracleParameter>();
            List<UsersReportPRVM> listUsers = new List<UsersReportPRVM>();

            string storedProcedureName = ProcedureName.pkg_ReporteIndicadores + ".READ_USERS_OPE";

            try
            {

                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, branch, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, productId, ParameterDirection.Input));

                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameters.Add(C_TABLE);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameters);
                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        UsersReportPRVM item = new UsersReportPRVM();
                        item.NIDUSER = odr["NIDUSER"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NIDUSER"].ToString());
                        item.SNAMES = odr["SNAMES"] == DBNull.Value ? string.Empty : odr["SNAMES"].ToString();
                        listUsers.Add(item);
                    }
                }

                ELog.CloseConnection(odr);

            }
            catch (Exception)
            {
                throw;
            }

            return listUsers;

        }

        public List<ProcedureStatus> GetProcedureStatusList()
        {
            List<ProcedureStatus> response = new List<ProcedureStatus>();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_Tramites + ".READ_TRAMITE_ESTADO";
            OracleDataReader dr = null;
            try
            {
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(C_TABLE);

                dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storeprocedure, parameter);

                foreach (var obj in dr.ReadRowsList<ProcedureStatus>())
                {
                    response.Add(obj);
                }
                ELog.CloseConnection(dr);
            }
            catch (Exception)
            {
                response = new List<ProcedureStatus>();
                ELog.CloseConnection(dr);
            }
            return response;
        }

        public Dictionary<string, object> ObtenerReporteDeCotizaciones(QuotationReportFiltersBM data)
        {
            Dictionary<string, object> map = new Dictionary<string, object>();
            List<OracleParameter> parameters = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.sp_ReporteCotizacion;
            try
            {
                #region COMPLETO COMENT
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, data.nBranch, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, data.nProduct, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NQUOTATION", OracleDbType.Int64, data.nQuotation, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, data.nPolicy, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NSTATE", OracleDbType.Int64, data.nState, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_NTRX_PEND", OracleDbType.Int64, data.trxPendiente, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_NTYPE_CANAL", OracleDbType.Int64, data.typeCanal, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Int64, data.nIdDocType, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, data.sDoc, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SCLIENAME", OracleDbType.Varchar2, data.SLEGALNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SFIRSTNAME", OracleDbType.Varchar2, data.SFIRSTNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, data.SLASTNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, data.SLASTNAME2, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_NIDDOC_TYPE_BR", OracleDbType.Int64, data.nIdDocType_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SIDDOC_BR", OracleDbType.Varchar2, data.sDoc_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLEGALNAME_BR", OracleDbType.Varchar2, data.SLEGALNAME_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SFIRSTNAME_BR", OracleDbType.Varchar2, data.SFIRSTNAME_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME_BR", OracleDbType.Varchar2, data.SLASTNAME_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME2_BR", OracleDbType.Varchar2, data.SLASTNAME2_BR, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_NIDDOC_TYPE_US", OracleDbType.Int64, data.nIdDocType_US, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SIDDOC_US", OracleDbType.Varchar2, data.sDoc_US, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLEGALNAME_US", OracleDbType.Varchar2, data.SLEGALNAME_US, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SFIRSTNAME_US", OracleDbType.Varchar2, data.SFIRSTNAME_US, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME_US", OracleDbType.Varchar2, data.SLASTNAME_US, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME2_US", OracleDbType.Varchar2, data.SLASTNAME2_US, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_FLAG_DATE", OracleDbType.Int64, data.flagDate, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DEFFECDATE_INICIO", OracleDbType.Date, data.startDate, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DEFFECDATE_FIN", OracleDbType.Date, data.endDate, ParameterDirection.Input));

                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int64, ParameterDirection.Output);
                parameters.Add(P_COD_ERR);
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                P_MESSAGE.Size = 2048;
                parameters.Add(P_MESSAGE);
                #endregion
                var C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameters.Add(C_TABLE);

                List<QuotationReportVM> lista = new List<QuotationReportVM>();

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameters);
                map["codErr"] = Convert.ToInt64(P_COD_ERR.Value.ToString());
                map["message"] = P_MESSAGE.Value.ToString();


                if ((long)map["codErr"] == 0)
                {
                    //if (odr.HasRows)
                    //{
                    while (odr.Read())
                    {
                        #region COMPLETO
                        QuotationReportVM item = new QuotationReportVM();
                        item.RAMO = odr["RAMO"];
                        item.PRODUCTO = odr["PRODUCTO"];
                        item.COTIZACION = odr["COTIZACION"];
                        item.FECHA_COTIZACION = odr["FECHA_COTIZACION"] == DBNull.Value ? "" : odr["FECHA_COTIZACION"];
                        item.FECHA_APROBACION = odr["FECHA_APROBACION"] == DBNull.Value ? "" : odr["FECHA_APROBACION"];
                        item.TRX_PENDIENTE = odr["TRX_PENDIENTE"] == DBNull.Value ? "" : odr["TRX_PENDIENTE"];
                        item.ESTADO = odr["ESTADO"] == DBNull.Value ? "" : odr["ESTADO"];
                        item.POLIZA = odr["POLIZA"] == DBNull.Value ? "" : odr["POLIZA"];
                        item.FECHA_EMISION = odr["FECHA_EMSION_POLIZA"] == DBNull.Value ? "" : odr["FECHA_EMSION_POLIZA"];
                        item.TIPO_DOCUMENTO_CO = odr["TIPO_DOCUMENTO_CO"] == DBNull.Value ? "" : odr["TIPO_DOCUMENTO_CO"];
                        item.DOC_CONTRATANTE = odr["DOC_CONTRATANTE"] == DBNull.Value ? "" : odr["DOC_CONTRATANTE"];
                        item.CONTRATANTE = odr["CONTRATANTE"] == DBNull.Value ? "" : odr["CONTRATANTE"];
                        item.TIPO_CANAL = odr["CATEGORIA_CANAL"] == DBNull.Value ? "" : odr["CATEGORIA_CANAL"];
                        item.TIPO_DOCUMENTO_BR = odr["TIPO_DOCUMENTO_BR"] == DBNull.Value ? "" : odr["TIPO_DOCUMENTO_BR"];
                        item.DOC_BROKER = odr["DOC_BROKER"] == DBNull.Value ? "" : odr["DOC_BROKER"];
                        item.BROKER = odr["BROKER"] == DBNull.Value ? "" : odr["BROKER"];
                        item.PRIMA_MINIMA = odr["PRIMA_MINIMA"] == DBNull.Value ? "0.00" : odr["PRIMA_MINIMA"];
                        item.PLANILLA = odr["PLANILLA"] == DBNull.Value ? "0.00" : odr["PLANILLA"];
                        item.PRIMA_NETA = odr["PRIMA_NETA"] == DBNull.Value ? "0.00" : odr["PRIMA_NETA"];
                        item.USUARIO = odr["USUARIO"] == DBNull.Value ? "" : odr["USUARIO"];
                        item.PROCEDENCIA = odr["PROCEDENCIA"] == DBNull.Value ? "" : odr["PROCEDENCIA"];
                        item.TIPO_OPERACION = odr["TIPO_OPERACION"] == DBNull.Value ? "" : odr["TIPO_OPERACION"];
                        lista.Add(item);
                        #endregion
                    }
                    //}
                }
                ELog.CloseConnection(odr);
                map["lista"] = lista;
            }
            catch (Exception)
            {
                throw;
            }
            return map;
        }

        public Dictionary<string, object> ObtenerReporteDeTramites(ProcedureReportFiltersBM data)
        {
            Dictionary<string, object> map = new Dictionary<string, object>();
            List<OracleParameter> parameters = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.pkg_ReporteIndicadores + ".SP_REA_TRAMITE_REPORT";
            try
            {
                #region COMPLETO COMENT
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, data.nProduct, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, data.nBranch, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_TYPE_REPORT", OracleDbType.Int64, data.nTypeReport, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_FECHA_DESDE", OracleDbType.Date, data.startDate.ToShortDateString(), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_FECHA_HASTA", OracleDbType.Date, data.endDate.ToShortDateString(), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NHOUR_CORTE", OracleDbType.Int64, data.nCut, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_TRAMITE", OracleDbType.Int64, data.nProcedure, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.nQuotation, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_POLICY", OracleDbType.Int64, data.nPolicy, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NSTATUS_TRA", OracleDbType.Int64, data.nState, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SISCLIENT_GBD", OracleDbType.Int64, data.nTypeBill, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_STRANSAC", OracleDbType.Int64, data.nTypeRequest, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int64, data.nUserCode, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NFECHA_OPERA", OracleDbType.Int64, data.flagDate, ParameterDirection.Input));

                #endregion
                var C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameters.Add(C_TABLE);
                var C_TABLE_PEN = new OracleParameter("C_TABLE_PEN", OracleDbType.RefCursor, ParameterDirection.Output);
                parameters.Add(C_TABLE_PEN);
                var C_TABLE_PRO = new OracleParameter("C_TABLE_PRO", OracleDbType.RefCursor, ParameterDirection.Output);
                parameters.Add(C_TABLE_PRO);
                var C_TABLE_TIP = new OracleParameter("C_TABLE_TIP", OracleDbType.RefCursor, ParameterDirection.Output);
                parameters.Add(C_TABLE_TIP);

                List<ReportProcedureVM> lista = new List<ReportProcedureVM>();
                List<ReportProcedureProcessVM> listaPend = new List<ReportProcedureProcessVM>();
                List<ReportProcedureProductivityVM> listaProd = new List<ReportProcedureProductivityVM>();
                List<ReportProcedureTypeVM> listaType = new List<ReportProcedureTypeVM>();

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameters);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        #region COMPLETO
                        ReportProcedureVM item = new ReportProcedureVM();
                        item.NPRODUCT = odr["NPRODUCT"];
                        item.NBRANCH = odr["NBRANCH"];
                        item.NID_TRAMITE = odr["NID_TRAMITE"] == DBNull.Value ? "" : odr["NID_TRAMITE"];
                        item.NID_COTIZACION = odr["NID_COTIZACION"] == DBNull.Value ? "" : odr["NID_COTIZACION"];
                        item.POLICY = odr["POLICY"] == DBNull.Value ? "" : odr["POLICY"];
                        item.DFECHA_CREATE = odr["DFECHA_CREATE"] == DBNull.Value ? "" : odr["DFECHA_CREATE"];
                        item.DHORA_CREATE = odr["DHORA_CREATE"] == DBNull.Value ? "" : odr["DHORA_CREATE"];
                        item.SUUSERCODE_OPERA = odr["SUUSERCODE_OPERA"] == DBNull.Value ? "" : odr["SUUSERCODE_OPERA"];
                        item.STRANSAC_TYPE = odr["STRANSAC_TYPE"] == DBNull.Value ? "" : odr["STRANSAC_TYPE"];
                        item.SSTATUS_TRA = odr["SSTATUS_TRA"] == DBNull.Value ? "" : odr["SSTATUS_TRA"];
                        item.NSTATUS_TRA_HOMOLOG = odr["NSTATUS_TRA_HOMOLOG"] == DBNull.Value ? "" : odr["NSTATUS_TRA_HOMOLOG"];
                        item.SSTATUS_TRA_HOMOLOG = odr["SSTATUS_TRA_HOMOLOG"] == DBNull.Value ? "" : odr["SSTATUS_TRA_HOMOLOG"];
                        item.TYPE_ACCOUNT = odr["TYPE_ACCOUNT"] == DBNull.Value ? "" : odr["TYPE_ACCOUNT"];
                        item.SMOTIVO_RECHAZO = odr["SMOTIVO_RECHAZO"] == DBNull.Value ? "" : odr["SMOTIVO_RECHAZO"];
                        item.SCOMENTARIO_OPERA = odr["SCOMENTARIO_OPERA"] == DBNull.Value ? "" : odr["SCOMENTARIO_OPERA"];
                        item.DFECHA_ASSIGNED_OPERA = odr["DFECHA_ASSIGNED_OPERA"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_ASSIGNED_OPERA"]);
                        item.DFECHA_ASSIGNED_OPERA_HORA = odr["DFECHA_ASSIGNED_OPERA_HORA"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_ASSIGNED_OPERA_HORA"]);
                        item.DFECHA_DER_TECNICA = odr["DFECHA_DER_TECNICA"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_DER_TECNICA"]);
                        item.DFECHA_DER_TECNICA_HOUR = odr["DFECHA_DER_TECNICA_HOUR"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_DER_TECNICA_HOUR"]);
                        item.DFECHA_RES_TECNICA = odr["DFECHA_RES_TECNICA"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_RES_TECNICA"]);
                        item.DFECHA_RES_TECNICA_HOUR = odr["DFECHA_RES_TECNICA_HOUR"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_RES_TECNICA_HOUR"]);
                        item.NTIME_ATTENDED_TECNICA = odr["NTIME_ATTENDED_TECNICA"] == DBNull.Value ? "" : odr["NTIME_ATTENDED_TECNICA"];
                        item.NTIME_MIN_ATTEND_TECNICA = odr["NTIME_MIN_ATTEND_TECNICA"] == DBNull.Value ? "" : odr["NTIME_MIN_ATTEND_TECNICA"];
                        item.DFECHA_RES_EJECCOM = odr["DFECHA_RES_EJECCOM"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_RES_EJECCOM"]);
                        item.DFECHA_RES_EJECCOM_HOUR = odr["DFECHA_RES_EJECCOM_HOUR"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_RES_EJECCOM_HOUR"]);
                        item.DFECHA_RES_CCOM = odr["DFECHA_RES_CCOM"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_RES_CCOM"]);
                        item.DFECHA_RES_CCOM_HOUR = odr["DFECHA_RES_CCOM_HOUR"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_RES_CCOM_HOUR"]);
                        item.DFECHA_ATTENDED_OPERA = odr["DFECHA_ATTENDED_OPERA"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_ATTENDED_OPERA"]);
                        item.DFECHA_ATTENDED_OPERA_HOUR = odr["DFECHA_ATTENDED_OPERA_HOUR"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", odr["DFECHA_ATTENDED_OPERA_HOUR"]);
                        item.NTIME_ATTENDED = odr["NTIME_ATTENDED"] == DBNull.Value ? "" : odr["NTIME_ATTENDED"];
                        item.NTIME_MIN_ATTENDED = odr["NTIME_MIN_ATTENDED"] == DBNull.Value ? "" : odr["NTIME_MIN_ATTENDED"];
                        item.NTIME_MIN_ATTENDED_OPERA_TECNICA = odr["NTIME_MIN_ATTENDED_OPERA_TECNICA"] == DBNull.Value ? "" : odr["NTIME_MIN_ATTENDED_OPERA_TECNICA"];
                        item.SUUSERCODE_COMMER = odr["SUUSERCODE_COMMER"] == DBNull.Value ? "" : odr["SUUSERCODE_COMMER"];
                        item.NTIME_MIN_TOTAL = odr["NTIME_MIN_TOTAL"] == DBNull.Value ? "" : odr["NTIME_MIN_TOTAL"];
                        item.NFLAG_HOURS = odr["NFLAG_HOURS"] == DBNull.Value ? "" : odr["NFLAG_HOURS"];
                        item.NTIME_COMM_TIME_TOTAL = odr["NTIME_COMM_TIME_TOTAL"] == DBNull.Value ? "" : odr["NTIME_COMM_TIME_TOTAL"];
                        item.NTIME_COMM_TIME_TOTAL_MINUTE = odr["NTIME_COMM_TIME_TOTAL_MINUTE"] == DBNull.Value ? "" : odr["NTIME_COMM_TIME_TOTAL_MINUTE"];
                        item.NTIME_HOUR_TOTAL = odr["NTIME_HOUR_TOTAL"] == DBNull.Value ? "" : odr["NTIME_HOUR_TOTAL"];
                        lista.Add(item);
                        #endregion
                    }


                    odr.NextResult();

                    while (odr.Read())
                    {
                        #region COMPLETO
                        ReportProcedureProcessVM item = new ReportProcedureProcessVM();
                        item.SUUSERCODE_OPERA = odr["SUUSERCODE_OPERA"] == DBNull.Value ? "" : odr["SUUSERCODE_OPERA"];
                        item.NFROM0TO2 = odr["NFROM0TO2"] == DBNull.Value ? "" : odr["NFROM0TO2"];
                        item.NFROM3TO5 = odr["NFROM3TO5"] == DBNull.Value ? "" : odr["NFROM3TO5"];
                        item.NFRO6TO10 = odr["NFRO6TO10"] == DBNull.Value ? "" : odr["NFRO6TO10"];
                        item.NFROM11TOMAS = odr["NFROM11TOMAS"] == DBNull.Value ? "" : odr["NFROM11TOMAS"];
                        listaPend.Add(item);
                        #endregion
                    }

                    odr.NextResult();

                    while (odr.Read())
                    {
                        #region COMPLETO
                        ReportProcedureProductivityVM item = new ReportProcedureProductivityVM();
                        item.SUUSERCODE_OPERA = odr["SUUSERCODE_OPERA"] == DBNull.Value ? "" : odr["SUUSERCODE_OPERA"];
                        item.NCOUNT_TRAMITE = odr["NCOUNT_TRAMITE"] == DBNull.Value ? "" : odr["NCOUNT_TRAMITE"];
                        item.NPORCENTAJE = odr["NPORCENTAJE"] == DBNull.Value ? "" : odr["NPORCENTAJE"];
                        listaProd.Add(item);
                        #endregion
                    }

                    odr.NextResult();

                    while (odr.Read())
                    {
                        #region COMPLETO
                        ReportProcedureTypeVM item = new ReportProcedureTypeVM();
                        item.SUUSERCODE_OPERA = odr["SUUSERCODE_OPERA"] == DBNull.Value ? "" : odr["SUUSERCODE_OPERA"];
                        item.DFECHA_CREATE = odr["DFECHA_CREATE"] == DBNull.Value ? "" : odr["DFECHA_CREATE"];
                        item.NINCLUSION = odr["NINCLUSION"] == DBNull.Value ? "" : odr["NINCLUSION"];
                        item.NRENOVACION = odr["NRENOVACION"] == DBNull.Value ? "" : odr["NRENOVACION"];
                        item.NDECLARACION = odr["NDECLARACION"] == DBNull.Value ? "" : odr["NDECLARACION"];
                        item.NEXCLUSION = odr["NEXCLUSION"] == DBNull.Value ? "" : odr["NEXCLUSION"];
                        item.NENDOSO = odr["NENDOSO"] == DBNull.Value ? "" : odr["NENDOSO"];
                        item.NBROKER = odr["NBROKER"] == DBNull.Value ? "" : odr["NBROKER"];
                        item.NTOTAL_TRAMITE = odr["NTOTAL_TRAMITE"] == DBNull.Value ? "" : odr["NTOTAL_TRAMITE"];
                        listaType.Add(item);
                        #endregion
                    }
                }

                //}
                ELog.CloseConnection(odr);

                if (data.nTypeReport == 1)
                {
                    map["listaPend"] = listaPend;
                }
                if (data.nTypeReport == 2)
                {
                    map["listaProd"] = listaProd;
                }
                if (data.nTypeReport == 4)
                {
                    map["listaType"] = listaType;
                }
                map["lista"] = lista;
            }
            catch (Exception)
            {
                throw;
            }
            return map;
        }

        public string ObtenerPlantillaReporteTramite(ProcedureReportFiltersBM data)
        {
            Dictionary<string, object> mapa = this.ObtenerReporteDeTramites(data);

            string templatebase = ELog.obtainConfig("pathSLA");
            string templatePath = string.Empty;

            // 1. Mejora de legibilidad usando pattern matching (Switch Expression)
            string corte = data.nCut switch
            {
                1 => "09:00 AM",
                2 => "12:00 PM",
                3 => "06:00 PM",
                _ => string.Empty
            };

            // 2. Determinación de la plantilla según el tipo de reporte
            switch (data.nTypeReport)
            {
                case 1: templatePath = templatebase + "Template_Tramites_Pendientes.xlsx"; break;
                case 2: templatePath = templatebase + "Template_Tramites_Productividad.xlsx"; break;
                case 3: templatePath = templatebase + "Template_Tramites_TiempoTotal.xlsx"; break;
                case 4: templatePath = templatebase + "Template_Tramites_Tipos.xlsx"; break;
                default: return string.Empty;
            }

            // 3. Validación de existencia física del archivo
            if (!File.Exists(templatePath))
            {
                LogControl.save("ObtenerPlantillaReporteTramite", $"No se encontró la plantilla en: {templatePath}", "3");
                return string.Empty;
            }

            try
            {
                // 4. Implementación nativa de ClosedXML (XLWorkbook)
                using (var workbook = new XLWorkbook(templatePath))
                {
                    var worksheet = workbook.Worksheet(1); // Selecciona la primera hoja

                    switch (data.nTypeReport)
                    {
                        case 1: // TRÁMITES PENDIENTES
                            var listaPend = mapa["listaPend"] as List<ReportProcedureProcessVM>;
                            if (listaPend == null || listaPend.Count == 0) return string.Empty;

                            worksheet.Cell("B1").Value = "TRÁMITES PENDIENTES";
                            worksheet.Cell("B2").Value = "POR HORA";
                            worksheet.Cell("C2").Value = corte;
                            worksheet.Cell("B3").Value = data.startDate.ToShortDateString();
                            worksheet.Cell("C3").Value = data.endDate.ToShortDateString();

                            int rowPend = 6;
                            foreach (var item in listaPend)
                            {
                                int colIndex = 2; // B
                                worksheet.Cell(rowPend, colIndex++).Value = item.SUUSERCODE_OPERA;
                                worksheet.Cell(rowPend, colIndex++).Value = item.NFROM0TO2;
                                worksheet.Cell(rowPend, colIndex++).Value = item.NFROM3TO5;
                                worksheet.Cell(rowPend, colIndex++).Value = item.NFRO6TO10;
                                worksheet.Cell(rowPend, colIndex++).Value = item.NFROM11TOMAS;
                                rowPend++;
                            }
                            break;

                        case 2: // PRODUCTIVIDAD
                            var listaProd = mapa["listaProd"] as List<ReportProcedureProductivityVM>;
                            if (listaProd == null || listaProd.Count == 0) return string.Empty;

                            worksheet.Cell("B1").Value = DateTime.Now.ToShortDateString();
                            worksheet.Cell("B2").Value = "PRODUCTIVIDAD";
                            worksheet.Cell("B3").Value = data.startDate.ToShortDateString();
                            worksheet.Cell("C3").Value = data.endDate.ToShortDateString();

                            int rowProd = 7;
                            foreach (var item in listaProd)
                            {
                                int colIndex = 1; // A
                                worksheet.Cell(rowProd, colIndex++).Value = item.SUUSERCODE_OPERA;
                                worksheet.Cell(rowProd, colIndex++).Value = item.NCOUNT_TRAMITE;
                                worksheet.Cell(rowProd, colIndex++).Value = item.NPORCENTAJE;
                                rowProd++;
                            }
                            break;

                        case 3: // TIEMPO TOTAL
                            var lista = mapa["lista"] as List<ReportProcedureVM>;
                            if (lista == null || lista.Count == 0) return string.Empty;

                            worksheet.Cell("B1").Value = DateTime.Now.ToShortDateString();
                            worksheet.Cell("B2").Value = "TIEMPO TOTAL DE ATENCIÓN";
                            worksheet.Cell("B3").Value = data.startDate.ToShortDateString();
                            worksheet.Cell("C3").Value = data.endDate.ToShortDateString();

                            int rowTotal = 7;
                            foreach (var item in lista)
                            {
                                int colIndex = 1;

                                worksheet.Cell(rowTotal, colIndex++).Value = item.NID_COTIZACION;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.POLICY;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NID_TRAMITE;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.STRANSAC_TYPE;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.TYPE_ACCOUNT;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.SSTATUS_TRA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.SSTATUS_TRA_HOMOLOG;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.SUUSERCODE_COMMER;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_CREATE;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DHORA_CREATE;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_ASSIGNED_OPERA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_ASSIGNED_OPERA_HORA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.SUUSERCODE_OPERA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.SCOMENTARIO_OPERA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_ATTENDED_OPERA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_ATTENDED_OPERA_HOUR;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.SMOTIVO_RECHAZO;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_RES_CCOM;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_RES_CCOM_HOUR;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_DER_TECNICA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_DER_TECNICA_HOUR;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_RES_TECNICA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_RES_TECNICA_HOUR;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_RES_EJECCOM;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.DFECHA_RES_EJECCOM_HOUR;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_COMM_TIME_TOTAL;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_COMM_TIME_TOTAL_MINUTE;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_ATTENDED;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_MIN_ATTENDED;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_ATTENDED_TECNICA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_MIN_ATTEND_TECNICA;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NFLAG_HOURS;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_MIN_TOTAL;
                                worksheet.Cell(rowTotal, colIndex++).Value = item.NTIME_HOUR_TOTAL;

                                rowTotal++;
                            }
                            break;

                        case 4:
                            var listaType = mapa["listaType"] as List<ReportProcedureTypeVM>;
                            if (listaType == null || listaType.Count == 0) return string.Empty;

                            worksheet.Cell("B1").Value = DateTime.Now.ToShortDateString();
                            worksheet.Cell("B2").Value = "TIPOS DE TRÁMITE";

                            int rowType = 6;
                            foreach (var item in listaType)
                            {
                                int colIndex = 2; // B
                                worksheet.Cell(rowType, colIndex++).Value = item.SUUSERCODE_OPERA;
                                worksheet.Cell(rowType, colIndex++).Value = item.DFECHA_CREATE;
                                worksheet.Cell(rowType, colIndex++).Value = item.NINCLUSION;
                                worksheet.Cell(rowType, colIndex++).Value = item.NRENOVACION;
                                worksheet.Cell(rowType, colIndex++).Value = item.NDECLARACION;
                                worksheet.Cell(rowType, colIndex++).Value = item.NEXCLUSION;
                                worksheet.Cell(rowType, colIndex++).Value = item.NENDOSO;
                                worksheet.Cell(rowType, colIndex++).Value = item.NBROKER;
                                worksheet.Cell(rowType, colIndex++).Value = item.NTOTAL_TRAMITE;
                                rowType++;
                            }
                            break;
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
                LogControl.save("ObtenerPlantillaReporteTramite", ex.ToString(), "3");
                throw;
            }
        }

        public string ObtenerPlantillaCotizacion(QuotationReportFiltersBM data)
        {
            Dictionary<string, object> mapa = this.ObtenerReporteDeCotizaciones(data);
            List<QuotationReportVM> lista = mapa["lista"] as List<QuotationReportVM>;

            if (lista == null || lista.Count == 0)
            {
                return string.Empty;
            }

            string templatePath = "D:/doc_templates/reportes/dev/MiPlantillaCotizacion.xlsx";

            if (!File.Exists(templatePath))
            {
                LogControl.save("ObtenerPlantillaCotizacion", $"No se encontró la plantilla en: {templatePath}", "3");
                return string.Empty;
            }

            try
            {
                using (var workbook = new XLWorkbook(templatePath))
                {
                    var worksheet = workbook.Worksheet(1); // Selecciona la primera hoja

                    worksheet.Cell("B1").Value = lista[0].TIPO_OPERACION;
                    worksheet.Cell("B2").Value = data.startDate.ToString("dd/MM/yyyy");
                    worksheet.Cell("B3").Value = data.endDate.ToString("dd/MM/yyyy");

                    int rowIndex = 7;

                    foreach (QuotationReportVM item in lista)
                    {
                        int colIndex = 1; // Columna A

                        worksheet.Cell(rowIndex, colIndex++).Value = item.RAMO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PRODUCTO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.COTIZACION;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.FECHA_COTIZACION;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.FECHA_APROBACION;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TRX_PENDIENTE;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.ESTADO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.POLIZA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.FECHA_EMISION;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TIPO_DOCUMENTO_CO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.DOC_CONTRATANTE;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.CONTRATANTE;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TIPO_CANAL;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TIPO_DOCUMENTO_BR;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.DOC_BROKER;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.BROKER;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PRIMA_MINIMA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PLANILLA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PRIMA_NETA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.USUARIO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PROCEDENCIA;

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
                LogControl.save("ObtenerPlantillaCotizacion", ex.ToString(), "3");
                throw;
            }
        }
    }
}
