using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class ValidaTramaBM
    {
        public string NID_PROC { get; set; }
        public string NTYPE_TRANSAC { get; set; }
        public double? NTYPE_COMMISSION { get; set; }
        public double? NTARIFA_COMMISSION { get; set; } // TASA X COMISION JRIOS
        public int NTIP_RENOV { get; set; }
        public int NPAYFREQ { get; set; }
        public int NUSERCODE { get; set; }
        public string DEFFECDATE { get; set; }
        public int NID_COTIZACION { get; set; } = 0;
        public string SFLAGCOT { get; set; }
        public string P_NTECHNICAL { get; set; } //MRC
        public int P_FLAG_PR { get; set; } //MRC
        public double P_COMISSION_PR { get; set; } //MRC
        public double P_TASA_OB { get; set; } //MRC
        public double P_TASA_EM { get; set; } //MRC
        public string P_NPRODUCT { get; set; } //MRC
        public string P_NBRANCH { get; set; } //MRC
        public double P_TASA_OAR { get; set; } //cotizacion
        public List<CategoryRateBM> P_JTASAS { get; set; }
        public int P_NREM_EXC { get; set; }
        public int P_FLAG_EXC { get; set; }
        public string P_DEXPIRDAT { get; set; }
        //endoso
        public string P_NCURRENCY { get; set; }
        public int TYPE_ENDOSO { get; set; }
        public string P_NPOLICY { get; set; }
        public int NFLAG_MINA { get; set; }
        public int SFLAGRECOT { get; set; } //AVS - TARIFICACION VL
    }

    public class ValidaTramaEcommerce
    {
        public string cod_proceso { get; set; }
        public string cod_proceso_old { get; set; }
        public int? tip_comision { get; set; }
        public int tip_renovacion { get; set; }
        public int freq_pago { get; set; }
        public string tip_transac { get; set; }
        public int cod_usuario { get; set; }
        public string fec_efecto { get; set; }
        public string cod_actividad { get; set; }
        public string flag_cotizacion { get; set; }
        public Int64 max_planilla { get; set; }
        public Int64 tope_ley { get; set; }
        public string cod_producto { get; set; }
        public string cod_ramo { get; set; }
        public int cod_moneda { get; set; }
        public DateTime fec_actual { get; set; }
        public int flag_mina { get; set; }
    }

}
