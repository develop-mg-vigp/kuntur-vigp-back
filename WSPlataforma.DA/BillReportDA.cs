using ClosedXML.Excel;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using WSPlataforma.Entities.ReportModel.BindingModel;
using WSPlataforma.Entities.ReportModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class BillReportDA : ConnectionBase
    {
        public List<PayStateVM> ObtenerEstadosDePago()
        {
            List<OracleParameter> parameters = new List<OracleParameter>();
            List<PayStateVM> lista = new List<PayStateVM>();
            string storedProcedureName = ProcedureName.pkg_ReportesProd + ".REA_FORMA_PAGO";
            OracleDataReader reader = null;

            try
            {
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));
                reader = (OracleDataReader)this.ExecuteByStoredProcedureVTQA(storedProcedureName, parameters);
                while (reader.Read())
                {
                    PayStateVM item = new PayStateVM();
                    item.COD_FORMA = Convert.ToInt16(reader["COD_FORMA"].ToString());
                    item.DES_FORMA = reader["DES_FORMA"].ToString();
                    lista.Add(item);
                }
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                LogControl.save("ObtenerEstadosDePago", ex.ToString(), "3");
                //throw ex;
            }
            finally
            {
                ELog.CloseConnection(reader);
            }
            return lista;
        }

        public List<BillStateVM> ObtenerEstadosFactura()
        {
            List<OracleParameter> parameters = new List<OracleParameter>();
            List<BillStateVM> lista = new List<BillStateVM>();

            string storedProcedureName = ProcedureName.pkg_ReportesProd + ".REA_ESTADO_FACTURA";
            OracleDataReader reader = null;

            try
            {
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));
                reader = (OracleDataReader)this.ExecuteByStoredProcedureVTQA(storedProcedureName, parameters);
                while (reader.Read())
                {
                    BillStateVM item = new BillStateVM();
                    item.COD_ESTADO = Convert.ToInt16(reader["COD_ESTADO"].ToString());
                    item.DES_ESTADO = reader["DES_ESTADO"].ToString();
                    lista.Add(item);
                }
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                LogControl.save("ObtenerEstadosFactura", ex.ToString(), "3");
                //throw ex;
            }
            finally
            {
                ELog.CloseConnection(reader);
            }
            return lista;
        }

        public Dictionary<string, object> ObtenerReporteDeFecturas(BillReportFiltersBM data)
        {
            Dictionary<string, object> map = new Dictionary<string, object>();
            List<OracleParameter> parameters = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.sp_ReporteFactura;
            OracleDataReader reader = null;
            try
            {
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, data.nBranch, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, data.nProduct, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, data.nPolicy, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DEFFECDATE_INICIO", OracleDbType.Date, Convert.ToDateTime(data.startDate), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DEFFECDATE_FIN", OracleDbType.Date, Convert.ToDateTime(data.endDate), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NBILLSTAT", OracleDbType.Int64, data.nState, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPAY_TYPE", OracleDbType.Int64, data.nPayType, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, data.sDoc, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Int64, data.nIdDocType, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SCLIENAME", OracleDbType.Varchar2, data.SLEGALNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SFIRSTNAME", OracleDbType.Varchar2, data.SFIRSTNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, data.SLASTNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, data.SLASTNAME2, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_SFIRSTNAME_BR", OracleDbType.Varchar2, data.SFIRSTNAME_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME_BR", OracleDbType.Varchar2, data.SLASTNAME_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME2_BR", OracleDbType.Varchar2, data.SLASTNAME2_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLEGALNAME_BR", OracleDbType.Varchar2, data.SLEGALNAME_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SIDDOC_BR", OracleDbType.Varchar2, data.sDoc_BR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NIDDOC_TYPE_BR", OracleDbType.Int64, data.nIdDocType_BR, ParameterDirection.Input));

                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int64, ParameterDirection.Output);
                parameters.Add(P_COD_ERR);
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                P_MESSAGE.Size = 2048;
                parameters.Add(P_MESSAGE);
                var C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameters.Add(C_TABLE);

                List<BillReportVM> lista = new List<BillReportVM>();

                reader = (OracleDataReader)this.ExecuteByStoredProcedureVTQA(storedProcedureName, parameters);
                map["codErr"] = Convert.ToInt64(P_COD_ERR.Value.ToString());
                map["message"] = P_MESSAGE.Value.ToString();


                if ((long)map["codErr"] == 0)
                {
                    while (reader.Read())
                    {
                        BillReportVM item = new BillReportVM();
                        item.RAMO = reader["RAMO"];
                        item.PRODUCTO = reader["PRODUCTO"];
                        item.TIPO_DOC = reader["TIPO_DOC"];
                        item.RAZON_SOCIAL = reader["RAZON_SOCIAL"];
                        item.TIPO_MOV = reader["TIPO_MOV"];
                        item.NRO_DOC_CONTR = reader["NRO_DOC_CONTR"];
                        item.NRO_POLIZA = reader["NRO_POLIZA"];
                        item.NRO_RECIBO = reader["NRO_RECIBO"];
                        item.INICIO_DE_VIGENCIA = reader["INICIO_DE_VIGENCIA"];
                        item.FIN_DE_VIGENCIA = reader["FIN_DE_VIGENCIA"];
                        item.NRO_DOC_FACTURA = reader["NRO_DOC_FACTURA"];
                        item.TIPO_COMPROBANTE = reader["TIPO_COMPROBANTE"] == DBNull.Value ? "-" : reader["TIPO_COMPROBANTE"];
                        item.SERIE_DOC = reader["SERIE_DOC"] == DBNull.Value ? "-" : reader["SERIE_DOC"];
                        item.NRO_DOC_FACTURA = reader["NRO_DOC_FACTURA"] == DBNull.Value ? "-" : reader["NRO_DOC_FACTURA"];
                        item.FECHA_EMISION = reader["FECHA_EMISION"] == DBNull.Value ? "-" : reader["FECHA_EMISION"];
                        item.FECHA_DE_PAGO = reader["FECHA_DE_PAGO"] == DBNull.Value ? "-" : reader["FECHA_DE_PAGO"];
                        item.ESTADO = reader["ESTADO"] == DBNull.Value ? "-" : reader["ESTADO"];
                        item.PRIMA_TOTAL = reader["PRIMA_TOTAL"] == DBNull.Value ? "-" : String.Format("{0:#,0.00}", reader["PRIMA_TOTAL"]);
                        item.MONEDA = reader["MONEDA"] == DBNull.Value ? "-" : reader["MONEDA"];
                        item.TIPO_DE_PAGO = reader["TIPO_DE_PAGO"] == DBNull.Value ? "-" : reader["TIPO_DE_PAGO"];
                        item.DIAS_DE_CREDITO = reader["DIAS_DE_CREDITO"] == DBNull.Value ? "-" : reader["DIAS_DE_CREDITO"];
                        item.INTERMEDIARIO = reader["INTERMEDIARIO"] == DBNull.Value ? "-" : reader["INTERMEDIARIO"];
                        item.NOMUSER = reader["NOMUSER"] == DBNull.Value ? "-" : reader["NOMUSER"];
                        lista.Add(item);
                    }
                }
                map["lista"] = lista;
            }
            catch (Exception ex)
            {
                LogControl.save("ObtenerReporteDeFecturas", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(reader);
            }

            return map;
        }

        public string ObtenerPlantilla(BillReportFiltersBM data)
        {
            Dictionary<string, object> mapa = this.ObtenerReporteDeFecturas(data);

            List<BillReportVM> lista = data.searchButtonPressed && mapa.ContainsKey("lista")
                ? mapa["lista"] as List<BillReportVM>
                : new List<BillReportVM>();

            if (lista == null || lista.Count == 0)
            {
                return string.Empty;
            }

            string templatePath = "D:/doc_templates/reportes/dev/MiPlantilla.xlsx";

            if (!File.Exists(templatePath))
            {
                LogControl.save("ObtenerPlantilla", $"No se encontró la plantilla en: {templatePath}", "3");
                return string.Empty;
            }

            try
            {
                using (var workbook = new XLWorkbook(templatePath))
                {
                    var worksheet = workbook.Worksheet(1); // Selecciona la primera hoja

                    worksheet.Cell("B1").Value = data.startDate != null ? data.startDate.ToString() : string.Empty;
                    worksheet.Cell("B2").Value = data.endDate != null ? data.endDate.ToString() : string.Empty;

                    int rowIndex = 7;

                    foreach (BillReportVM item in lista)
                    {
                        int colIndex = 1; // Inicia en la Columna A (1)

                        worksheet.Cell(rowIndex, colIndex++).Value = item.RAMO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PRODUCTO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TIPO_DOC;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.NRO_DOC_CONTR;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.RAZON_SOCIAL;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.NRO_POLIZA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TIPO_MOV;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.NRO_RECIBO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.INICIO_DE_VIGENCIA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.FIN_DE_VIGENCIA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.INTERMEDIARIO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TIPO_COMPROBANTE;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.SERIE_DOC;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.NRO_DOC_FACTURA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.FECHA_EMISION;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.FECHA_DE_PAGO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.ESTADO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.MONEDA;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.PRIMA_TOTAL;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.TIPO_DE_PAGO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.DIAS_DE_CREDITO;
                        worksheet.Cell(rowIndex, colIndex++).Value = item.NOMUSER;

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
                LogControl.save("ObtenerPlantilla", ex.ToString(), "3");
                throw;
            }
        }
    }
}
