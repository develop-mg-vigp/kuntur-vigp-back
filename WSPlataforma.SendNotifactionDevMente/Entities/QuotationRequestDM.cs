using System;
using System.Collections.Generic;

namespace WSPlataforma.SendNotifactionDevMente.Entities
{
    public class QuotationRequestDM
    {
        public QuotationRequestDM()
        {
            Header = new QuotationRequestDMHeader();
            Detail = new List<QuotationRequestDMDetail>();
            DetailTasas = new List<QuotationRequestDMDetailTasas>();
        }

        public QuotationRequestDMHeader Header { get; set; }
        public List<QuotationRequestDMDetail> Detail { get; set; }
        public List<QuotationRequestDMDetailTasas> DetailTasas { get; set; }
    }
    public class QuotationRequestDMHeader
    {
        public int NUM_COTIZACION { get; set; }
        public decimal TAZA_PROPUESTA { get; set; }
        public int COD_BROKER { get; set; }
        public string DES_BROKER { get; set; }
        public string COD_CONTRATANTE { get; set; }
        public string DES_CONTRATANTE { get; set; }
        public string COD_ACT_TEC { get; set; }
        public string DES_ACT_TEC { get; set; }
        public string COD_ACT_TEC_ASOC { get; set; }
        public string DES_ACT_TEC_ASOC { get; set; }
        public DateTime INI_VIG { get; set; }
        public DateTime FIN_VIG { get; set; }
        public int COD_PLAN { get; set; }
        public int COD_USUARIO { get; set; }
        public DateTime FEC_ENVIO { get; set; }
        public string COMENTARIO { get; set; }
        public int TIPO_COT { get; set; }
    }
}
