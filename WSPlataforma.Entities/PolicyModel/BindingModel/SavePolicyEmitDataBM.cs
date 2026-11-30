using System;

namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class SavePolicyEmitDataBM
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_NID_PROC { get; set; }
        public int P_NBRANCH { get; set; }
        public int P_NPRODUCT { get; set; }
        public Int64 P_NPOLICY { get; set; }
        public string P_SCOLTIMRE { get; set; }
        public string P_DSTARTDATE { get; set; }
        public string P_DEXPIRDAT { get; set; }
        public int P_NPAYFREQ { get; set; }
        public int P_FACT_MES_VENCIDO { get; set; }
        public int P_SFLAG_FAC_ANT { get; set; }
        public decimal P_NPREM_NETA { get; set; }
        public string SRUTA { get; set; }
        public decimal P_IGV { get; set; }
        public decimal P_NPREM_BRU { get; set; }
        public int P_NUSERCODE { get; set; }
        public string P_SCOMMENT { get; set; }
        public int? P_NIDPAYMENT { get; set; }
        public int FlagCambioFecha { get; set; }
        public int P_NPOLIZA_MATRIZ { get; set; }
        public string P_SPAGO_ELEGIDO { get; set; }
        public decimal P_NPREM_MINIMA { get; set; }             //V.C. ECOMMERCE
        public Nullable<Decimal> P_NAMO_AFEC { get; set; }      //RI
        public Nullable<Decimal> P_NIVA { get; set; }           //RI
        public Nullable<Decimal> P_NAMOUNT { get; set; }        //RI
        public Nullable<Decimal> P_NDE { get; set; }            //RI
        public string P_DSTARTDATE_ASE { get; set; }            //RI
        public string P_DEXPIRDAT_ASE { get; set; }
        public int P_NCOT_MIXTA { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public int P_PAYPF { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public int P_NCURRENCY { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public int P_SDELIMITER { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public string P_NID_PROC_EPS { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public string P_NPREM_MIN_EPS { get; set; } //AVS INTERCONEXION SABSA 27/09/2023
        public string P_NPOLICY_SALUD { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public string P_NEPS { get; set; } //AVS INTERCONEXION SABSA 20/09/2023
        public string sede { get; set; }
        public string P_SCOD_ACTIVITY { get; set; }
        public string P_SCOD_CIUU { get; set; }
    }
}
