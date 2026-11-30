using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.SendNotifactionDevMente.Entities;

namespace WSPlataforma.SendNotifactionDevMente.Repository
{
    public class QuotationDA : ConnectionBase
    {
        public QuotationRequestDM ReadInfoQuotationDM(int nroCotizacion)
        {
            QuotationRequestDM quotationRequestDM = new QuotationRequestDM();

            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = "PD_REA_DATA_SEND";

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
                        header.TIPO_COT = dr["PAYROLLAMOUNT"] == DBNull.Value ? 0 : Convert.ToInt32(dr["PAYROLLAMOUNT"].ToString());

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

                        quotationRequestDM.Detail.Add(det);
                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        QuotationRequestDMDetailTasas dtTasa = new QuotationRequestDMDetailTasas();
                        dtTasa.DES_MODULEC = dr["DES_MODULEC"] == DBNull.Value ? "" : Convert.ToString(dr["DES_MODULEC"].ToString());
                        dtTasa.TASA_PROPUESTA = dr["TASA_PROPUESTA"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["TASA_PROPUESTA"].ToString());

                        quotationRequestDM.DetailTasas.Add(dtTasa);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                if (dr != null)
                    dr.Close();
            }

            return quotationRequestDM;
        }
    }
}
