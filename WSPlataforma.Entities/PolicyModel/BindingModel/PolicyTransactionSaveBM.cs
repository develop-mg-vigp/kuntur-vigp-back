using System;

namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class PolicyTransactionSaveBM
    {
        public string P_NBRANCH { get; set; }
        public string P_NPRODUCTO { get; set; }
        public int P_NID_COTIZACION { get; set; }
        public string P_DEFFECDATE { get; set; }
        public string P_DEXPIRDAT { get; set; }
        public int P_NUSERCODE { get; set; }
        public int P_NTYPE_TRANSAC { get; set; }
        public string P_NID_PROC { get; set; }
        // Devolucion a prima cobrada
        public Nullable<int> P_DEVOLVPRI { get; set; } // Add JTV
        public Nullable<Char> P_FACT_MES_VENCIDO { get; set; }
        public int? P_NFLAG_RMV { get; set; }
        public int? P_NFACTURA_VENCIDO { get; set; }
        public int? P_NTYPE_RMV { get; set; }
        public int? P_NTYPEFACT_VENCIDO { get; set; }
        public string P_NTIPO_FACTURACION { get; set; }
        public Nullable<decimal> P_SFLAG_FAC_ANT { get; set; }
        public string P_SCOLTIMRE { get; set; }
        public Nullable<int> P_NPAYFREQ { get; set; }
        public Nullable<int> P_NMOV_ANUL { get; set; }
        public Nullable<int> P_NNULLCODE { get; set; }
        public string P_SCOMMENT { get; set; }
        public string P_SRUTA { get; set; }
        public string P_NID_PENSION { get; set; }
        public int? P_NIDPAYMENT { get; set; }
        public string P_STRAN { get; set; } = "";
        public string P_DSTARTDATE_ASE { get; set; }
        public int FlagCambioFecha { get; set; }
        public string P_SPAGO_ELEGIDO { get; set; }
        public string P_DSTARTDATE_POL { get; set; }    //Add R.P.
        public string P_DEXPIRDAT_POL { get; set; }     //Add R.P.
        public Nullable<Decimal> P_NAMO_AFEC { get; set; }
        public Nullable<Decimal> P_NIVA { get; set; }
        public Nullable<Decimal> P_NAMOUNT { get; set; }
        public Nullable<Decimal> P_NDE { get; set; }
        public int P_NMOVEMENT_PH { get; set; }
        public bool flagTramite { get; set; } = false;
        public Int32 P_NCOT_MIXTA { get; set; } //poliza mixta SCTR
        public Int32 P_NCOT_NC { get; set; } //pry nc AVS 17/03/2023
        public string P_SCOMMENT_FACT { get; set; } //AVS - PRY FACTURACION 23/08/2023
        public int P_PAYPF { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public int P_NCURRENCY { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public int P_SDELIMITER { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public string P_NPOLICY_SALUD { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public string P_NID_PROC_EPS { get; set; } //AVS INTERCONEXION SABSA 20/09/2023
        public string P_NPREM_MINIMA { get; set; } //AVS INTERCONEXION SABSA 20/09/2023
        public string P_NPREM_NETA { get; set; } //AVS INTERCONEXION SABSA 20/09/2023
        public string P_IGV { get; set; } //AVS INTERCONEXION SABSA 20/09/2023
        public string P_NPREM_BRU { get; set; } //AVS INTERCONEXION SABSA 20/09/2023
        public decimal P_NPREM_MIN_EPS { get; set; } //AVS INTERCONEXION SABSA 27/09/2023
        public int P_NEPS { get; set; } //AVS INTERCONEXION SABSA 
        public int flagComisionPension { get; set; }
        public int flagComisionSalud { get; set; }

        //Ini RQ2024-243
        public int P_NIDCLIENTLOCATION { get; set; }
        //Fin RQ2024-243
        public string sede { get; set; }
        public string P_SCOD_ACTIVITY { get; set; }
        public string P_SCOD_CIUU { get; set; }
        public int P_SIN_FACT { get; set; } = 0;
        public int? P_FACT_ACUMULADA { get; set; } = 0;
        public int? P_FACT_MIXTA { get; set; } = 0;
        public int? P_TIPO_DEVOL { get; set; } = 0; //SCTR-1836
    }
}