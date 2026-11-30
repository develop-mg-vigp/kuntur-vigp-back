using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class QuotationRequestDM
    {
        public QuotationRequestDM()
        {
            Header = new QuotationRequestDMHeader();
            Detail = new List<QuotationRequestDMDetail>();
            DetailTasas = new List<QuotationRequestDMDetailTasas>();
            DetailTasasPreview = new List<QuotationRequestDMDetailTasasPreview>(); // JDD Endosos 20220930
        }

        public QuotationRequestDMHeader Header { get; set; }
        public List<QuotationRequestDMDetail> Detail { get; set; }
        public List<QuotationRequestDMDetailTasas> DetailTasas { get; set; }
        public List<QuotationRequestDMDetailTasasPreview> DetailTasasPreview { get; set; } // JDD Endosos 20220930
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
        public string PROC_TYPE { get; set; }
        public object DAY_ALLOWED { get; set; }
        public double TOPE_REM_EXC { get; set; }
        public int TOPE_REM_AGE { get; set; }
        public string DES_TIPO_COT { get; set; }
        public int MES_FREQ_PAGO { get; set; }
        public decimal PRI_MIN { get; set; }
        public string NUM_POLICY { get; set; }
        public decimal PRI_PREV { get; set; }
        public string TIPO_ENDOSO { get; set; }
        public long NUM_TRAMITE { get; set; }
        public string SEGMENTO { get; set; }
        public string SLA { get; set; }
        public double PREMIUM_MN_ENDOSO { get; set; } // JDD Endosos 20220930
        public int FRECUENCY_PRE { get; set; } // JDD Endosos 20220930
        public decimal PAYROLLAMOUNT { get; set; }
        public int RATE_TYPE { get; set; } //Tipo de tasa VL
        public double COMISION { get; set; }
        public string NID_PROC { get; set; } //AVS - ANULACION
    }

    public class QuotationRequestDMDetailTasasPreview // JDD Endosos 20220930
    {
        public double EXTRA_REM { get; set; } //  Remuneracion extra tope
        public double EXTRA_RATE { get; set; }  // Tasa exceso tope
        public double TOP_REM { get; set; } // Tope de remuneracion
        public decimal EXTRA_BONUS { get; set; } // Prima exceso tope
        public double TOP_RATE { get; set; } // Tope tasa
        public decimal TOP_BONUS { get; set; } // Tope prima
        public string CATEGORY { get; set; } // Código de categoria
    }

    public class QuotationSendToDevmente
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_TRX_CODE { get; set; }
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public int P_NSTATUS { get; set; }
        public string P_SRESULT { get; set; }
    }
}