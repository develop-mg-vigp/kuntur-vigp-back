using System;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class SavePolicyEmit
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
        public Char P_FACT_MES_VENCIDO { get; set; }
        public int? P_NFLAG_RMV { get; set; }
        public int? P_NFACTURA_VENCIDO { get; set; }
        public int? P_NTYPE_RMV { get; set; }
        public int? P_NTYPEFACT_VENCIDO { get; set; }
        public string P_NTIPO_FACTURACION { get; set; }
        public decimal P_SFLAG_FAC_ANT { get; set; }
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
        public string P_DEXPIRDAT_ASE { get; set; }             //RI
        public DpsTokenEC datosDPS { get; set; }
        public Int32 P_NCOT_MIXTA { get; set; } //poliza mixta SCTR
        public Int32 P_NCOT_NC { get; set; } //pry nc AVS 17/03/2023
        public int P_AMBOS_PRODUCTOS_SCTR { get; set; } // ED 06/07/2023
        public int P_PAYPF { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public int P_NCURRENCY { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public int P_SDELIMITER { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public string P_NID_PROC_EPS { get; set; } //AVS INTERCONEXION SABSA 05/09/2023
        public string P_NPREM_MIN_EPS { get; set; } //AVS INTERCONEXION SABSA 27/09/2023
        public int P_NEPS { get; set; } //AVS INTERCONEXION SABSA 27/09/2023
        public int? P_NTYPE_TRANSAC { get; set; } // AGF SABSA
        public string sede { get; set; }
        //Ini RQ2025-4
        public string P_NIDCLIENTLOCATION { get; set; }
        //Fin RQ2025-4
        public string P_SCOD_ACTIVITY { get; set; }
        public string P_SCOD_CIUU { get; set; }
        public int P_SIN_FACT { get; set; } = 0;
        public int? P_FACT_ACUMULADA { get; set; } = 0; //SCTR-1325
        public int? P_FACT_MIXTA { get; set; } = 0; //SCTR-1325
    }

    public class DpsTokenEC
    {
        public string P_CODCONTRATANTE { get; set; }
        public int P_PRIVACIDAD { get; set; }
        public int P_TERMINOS { get; set; }
        public string P_NRODOCUMENTO { get; set; }
        public string P_NOMCLIENTE { get; set; }
        public string P_ALGORITMO { get; set; }
        public string P_PORCSIMILITUD { get; set; }
        public string P_URLIMAGEN { get; set; }
        public string P_FECHAEVAL { get; set; }
        public string P_TIPOVAL { get; set; }
        public string P_CODIGOVER { get; set; }

    }
}