using System;
using System.Collections.Generic;
using WSPlataforma.Entities.Graphql;
using WSPlataforma.Entities.QuotationModel.BindingModel;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class validaTramaVM : RecalculoTramaVM
    {
        // public string codUsuario { get; set; }
        public string fechaEfecto { get; set; }
        public string fechaFin { get; set; }
        public double? comision { get; set; }
        public double? comision_porcentaje { get; set; }
        public int? ntype_inter { get; set; }  //AVS - AP Y VG - COMISION
        public int tipoRenovacion { get; set; } //AVS - AP Y VG - COMISION
        public int freqPago { get; set; }
        // public string type_mov { get; set; }
        //public string codProducto { get; set; }
        public string codRamo { get; set; }
        public string flagCot { get; set; }
        public Int64 planillaMax { get; set; }
        public Int64 topeLey { get; set; }
        public Nullable<DateTime> fechaActual { get; set; }
        // public string codProceso { get; set; }
        public List<planesTariffList> planTariffList { get; set; }
        public string codActividad { get; set; } // MRC
        public int flagComisionPro { get; set; } // MRC
        public Nullable<double> comisionPro { get; set; } // MRC
        public Nullable<double> tasaObreroPro { get; set; } // MRC
        public Nullable<double> tasaEmpleadoPro { get; set; } // MRC
        public Nullable<int> flagPolizaEmision { get; set; } //MRC
        public Nullable<Int64> nroCotizacion { get; set; } //MRC
        public Nullable<double> premiumPlan { get; set; } // Covid
        public string premiumPlanPro { get; set; } // Covid
        public int flagCalcular { get; set; }
        public int flagpremium { get; set; }
        //public string premium { get; set; }
        //public List<coberturaPropuesta> lcoberturas { get; set; }
        public List<beneficioPropuesto> lbeneficios { get; set; } = new List<beneficioPropuesto>();
        public List<asistenciaPropuesta> lasistencias { get; set; } = new List<asistenciaPropuesta>();
        public List<recargoPropuesto> lrecargos { get; set; } = new List<recargoPropuesto>();
        public List<servicioAdicionalPropuesto> lservAdicionales { get; set; } = new List<servicioAdicionalPropuesto>();

        //public DatosPoliza datosPoliza { get; set; }
        public string desPlan { get; set; } // Accidente personal
        public int p_ntasa_calculada { get; set; }
        public int p_ntasa_prop { get; set; }
        public int p_npremium_min { get; set; }
        public int p_npremium_min_pr { get; set; }
        public int p_npremium_end { get; set; }
        public int p_nrate { get; set; }
        public int p_ndiscount { get; set; }
        public int p_nactivityvariaction { get; set; }
        public int p_flag { get; set; }
        public string nroPoliza { get; set; }
        public string fechaExpiracion { get; set; }
        public string excludeType { get; set; }
        public List<CategoryQuotationVM> categoryList { get; set; }//cotizacion
        public int remExc { get; set; }
        public string nbranch { get; set; }
        public dynamic PolizaMatriz { get; set; }
        public string fechaExclusion { get; set; }
        public string tipoExclusion { get; set; }
        public string devolucionPrima { get; set; }
        public string codCanal { get; set; }
        public string ruta { get; set; }
        public Graphql.Range range { get; set; }
        public int codError { get; set; }
        public string desError { get; set; }
        public int condicion { get; set; }
        public bool? flagSubirTrama { get; set; } // AGF 25052023
        public string nCurrency { get; set; }
        public int TYPE_ENDOSO { get; set; }
        public double p_ntasa_calculada_desdev { get; set; }
        public int ntecnica { get; set; } = 0;
        public int nconfigdcd { get; set; } = 0;   //arjg 28112023
        public string sclientdcd { get; set; } = ""; //arjg 28112023
        public double ntasa_tariff { get; set; }
        public string url_student { get; set; }
        public string detailId { get; set; }
        public int flagProcesartrama { get; set; } //AVS - RENTAS
        public double tasaProp { get; set; } = 0;
        public double primaProp { get; set; } = 0;
        public string origen { get; set; }
        public int nintermed { get; set; } //AVS - COMISION
        public Commission commissionDetail { get; set; } = new Commission();
        public dynamic contribution_decimal { get; set; } //  reversar el tipo dinamic AGF VIGP
        public int flagRecotizacion { get; set; } //AVS - TARIFICACION VL
        public int? flagVal { get; set; }
        public string nidProcVal { get; set; }
        public int? flagNoCC { get; set; }
        public int? nrecarga_trama { get; set; }
        public string profile { get; set; }
        //--INI<SD-85936 - 12/06/2026>--
        public string SCLIENT_CONTR { get; set; }
        //--FIN<SD-85936 - 12/06/2026>--
    }

    public class Commission
    {
        public double commission_broker { get; set; }
        public double commission_inter { get; set; }
    }

    public class planesTariffList
    {
        public string planId { get; set; }
        public string planDes { get; set; }
        public int? prima { get; set; }
    }

    public class beneficioPropuesto
    {
        public string codBeneficio { get; set; }
        public string desBenefit { get; set; }
        public string beneficio_pri { get; set; }
        public bool exc_beneficio { get; set; } //AVS - RENTAS
        public string studentRentBenefit { get; set; } //AVS - RENTAS

    }

    public class asistenciaPropuesta
    {
        public string codAsistencia { get; set; }
        public string desAssist { get; set; }
        public Provider provider { get; set; }
        public string document { get; set; }
        public string asistencia_pri { get; set; }
    }
    public class recargoPropuesto
    {
        public string codRecargo { get; set; }
        public string desRecargo { get; set; }
        public double amount { get; set; }
        public bool? esBeneficio { get; set; }
        public string recargo_pri { get; set; }
        public string comment { get; set; }
        public string print { get; set; }

    }
    public class servicioAdicionalPropuesto
    {
        public string codServAdicionales { get; set; }
        public string desServAdicionales { get; set; }
        public double amount { get; set; }
        public double nhoras { get; set; }
    }

    public class ReniecUdp
    {
        public string P_SIDDOC { get; set; }
        public string P_NIDDOC_TYPE { get; set; }
        public string P_DBIRTHDAT { get; set; }
        public string P_SSEXCLIEN { get; set; }
        public string P_NBRANCH { get; set; }
        public string P_NPRODUCT { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_NIDPROC { get; set; }
    }
}