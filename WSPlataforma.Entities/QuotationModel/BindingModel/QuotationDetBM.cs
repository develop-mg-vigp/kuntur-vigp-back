using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class QuotationDetBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public Int32 P_NBRANCH { get; set; }
        public Int32 P_NPRODUCT { get; set; }
        public String P_NMODULEC { get; set; }
        public Int64 P_NTOTAL_TRABAJADORES { get; set; }
        public Nullable<Decimal> P_NMONTO_PLANILLA { get; set; }
        public Nullable<Decimal> P_NTASA_CALCULADA { get; set; }
        public Nullable<Decimal> P_NTASA_PROP { get; set; }
        public Nullable<Decimal> P_NPREMIUM_MENSUAL { get; set; }
        public Nullable<Decimal> P_NPREMIUM_MIN { get; set; }
        public Nullable<Decimal> P_NPREMIUM_MIN_PR { get; set; }
        public Nullable<Decimal> P_NPREMIUM_END { get; set; }
        public Nullable<Decimal> P_NSUM_PREMIUMN { get; set; }
        public Nullable<Decimal> P_NSUM_IGV { get; set; }
        public Nullable<Decimal> P_NSUM_PREMIUM { get; set; }
        public Nullable<Decimal> P_NRATE { get; set; }
        public Nullable<Decimal> P_NDISCOUNT { get; set; }
        public Nullable<Decimal> P_NACTIVITYVARIATION { get; set; }
        public Int32 P_FLAG { get; set; }
        public Nullable<Decimal> P_NAMO_AFEC { get; set; }
        public Nullable<Decimal> P_NIVA { get; set; }
        public Nullable<Decimal> P_NAMOUNT { get; set; }
        public Nullable<Decimal> P_NDE { get; set; }
        public string P_SID_TARIFARIO { get; set; } // Descripcion del plan del tarifario
        public string P_NVERSION_TARIFARIO { get; set; } // Descripcion del plan del tarifario
        public string P_SNAME_TARIFARIO { get; set; } // Descripcion del plan del tarifario
        public string P_NCOT_TARIFARIO { get; set; }
        public string P_RANGO { get; set; } //GCAA 14112023
        public string P_TIPO_COT { get; set; }
        public string P_VALIDA_TRAMA { get; set; }
        public string P_SCOMERCIALNAME { get; set; }
    }
}
