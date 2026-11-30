using System.Collections.Generic;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class SalidaTramaBaseVM
    {
        public string P_MESSAGE { get; set; }
        public string P_QUESTION { get; set; }
        public string P_COD_ERR { get; set; }
        public string NIDPROC { get; set; }
        public int TOT_ASEGURADOS { get; set; }
        public double MONT_PLANILLA { get; set; }
        public double SUM_ASEGURADA { get; set; }
        public string TASA { get; set; }
        public double PRIMA { get; set; }
        public int IND_PRIMA_MINIMA { get; set; }
        public double COMISION_BROKER { get; set; }
        public double COMISION_INTER { get; set; }
        public int EDAD_MAX { get; set; }
        public int FLAG_ERROR { get; set; }
        public List<TasasVM> planillaList { get; set; } = new List<TasasVM>();
        public List<ErroresVM> errorList { get; set; } = new List<ErroresVM>();
        public List<ErroresVM> insuredErrorList { get; set; } = new List<ErroresVM>(); //Angelica
        public SalidaErrorBaseVM baseError { get; set; } = new SalidaErrorBaseVM();
        public List<CategoryQuotationVM> categoryList { get; set; } = new List<CategoryQuotationVM>();
        public List<RateXPlanQuotationVM> rateByPlanList { get; set; } = new List<RateXPlanQuotationVM>();
        public List<DetailPlanQuotationVM> detailPlanList { get; set; } = new List<DetailPlanQuotationVM>();
        public List<AmountPremiumQuotationVM> amountPremiumList { get; set; } = new List<AmountPremiumQuotationVM>();
        public List<AmountPremiumList> amountPremiumListAut { get; set; } = new List<AmountPremiumList>();
        public List<AmountDetailTotalQuotationVM> amountDetailTotalList { get; set; } = new List<AmountDetailTotalQuotationVM>();
        public List<AmountPremiumQuotationVM> planesList { get; set; } = new List<AmountPremiumQuotationVM>();
        public List<RateInfoVM> rateInfoList { get; set; } = new List<RateInfoVM>();
        public List<PlanInfoVM> planInfoList { get; set; } = new List<PlanInfoVM>();
        public EmitPolVM errorCert { get; set; }
        public List<AmountPremiumList> amountPremiumListAnu { get; set; } = new List<AmountPremiumList>();
        public List<AmountPremiumList> amountPremiumListProp { get; set; } = new List<AmountPremiumList>();
        public QuotationResponseVM errorQuotation { get; set; }
        public int validacion_asegurados { get; set; }
        public int P_FLAG_EXC { get; set; }
        public double p_ntasa_calculada_desdev { get; set; }
        public List<CotizadorDetalleVM> cotizadorDetalleList { get; set; } = new List<CotizadorDetalleVM>();
        public double PRIMA_ASEG { get; set; }
        public double IGV_ASEG { get; set; }
        public double PRIMAT_ASEG { get; set; }
        public int P_MENSAJE_TECNICA { get; set; } = 0; //AVS - RENTAS
        public bool flagIgv { get; set; } //AVS - COMISION PRIMA PROPUESTAS
        public bool flagIgvComision { get; set; } //AVS - COMISION PRIMA PROPUESTAS
        public string descIgv { get; set; } //AVS - COMISION PRIMA PROPUESTAS
        public List<ComisionList> comisionList { get; set; } = new List<ComisionList>(); //AVS - COMISION PRIMA PROPUESTAS
        public InsuredDataQuality insuredError { get; set; }
        public int P_FLAG_TOPE { get; set; } //AVS - SVL 85 - MEJORA VL
        public int P_CALIDAD { get; set; }
        public RMVVM RMV { get; set; } = new RMVVM();
    }

    public class ComisionList
    {
        public int NBRANCH { get; set; }
        public int NPRODUCT { get; set; }
        public int NINTERTYP { get; set; }
        public string SDESCRIPT { get; set; }
        public double NCOMISION { get; set; }
        public double MAX_COMISION { get; set; }
    }

    public class CotizadorDetalleVM
    {
        public string MONEDA_SYMB { get; set; }
        public string MONT_PLANILLA { get; set; }
        public string TOT_ASEGURADOS { get; set; }
        public string TASA { get; set; }
        public string PRIMA_UNIT { get; set; }
        public string PRIMA { get; set; }
        public string PRIMA_PRO { get; set; }
        public string TASA_PRO { get; set; }
    }

    public class SalidaTramaEcommerce : genericEcommerce
    {
        public List<detTrama> detalleTrama { get; set; } = new List<detTrama>();
        public detailPlanRoot detallePlan { get; set; }
        public InsuredDataQuality insuredError { get; set; }
        //public List<error> errorList { get; set; } = new List<error>();
    }

    public class detTrama : genericEcommerce
    {
        public int cod_renovacion { get; set; }
        public string des_renovacion { get; set; }
        public string cod_proceso { get; set; }
        public int edad_max { get; set; }
        public List<Category> categoriaList { get; set; } = new List<Category>();
        public List<detailPlan> detallePlanList { get; set; } = new List<detailPlan>();
        public List<amountDetailTotalList> detalleMontosList { get; set; } = new List<amountDetailTotalList>();
        public InsuredDataQuality insuredError { get; set; }
        //public List<error> errorList { get; set; } = new List<error>();
    }

    public class genericEcommerce
    {
        public int cod_error { get; set; }
        public string mensaje { get; set; }
    }

    public class Category
    {
        public int cod_categoria { get; set; }
        public string des_categoria { get; set; }
        public double cant_trabajadores { get; set; }
        public double planilla { get; set; }
        public double tasa { get; set; }
        public double prima { get; set; }
        public string rango_edad { get; set; }
    }

    public class detailPlanRoot
    {
        public int cod_plan { get; set; }
        public string des_plan { get; set; }
        public List<coberturasDetail> coberturaList { get; set; } = new List<coberturasDetail>();
    }

    public class coberturasDetail
    {
        public int num { get; set; }
        public int cod_cobertura { get; set; }
        public string des_cobertura { get; set; }
        public bool obligatorio { get; set; }
    }

    public class detailPlan
    {
        public int cod_plan { get; set; }
        public string des_plan { get; set; }
        public double prima_minima { get; set; }
    }

    public class amountDetailTotalList
    {
        public string des_glosa { get; set; }
        public double prima { get; set; }

    }

    public class DeleteIgv
    {
        public double npremiumn { get; set; }
        public double nigv { get; set; }
        public double nde { get; set; }
        public double npremium { get; set; }
        public int ncod_error { get; set; }
        public string smenssage { get; set; }
    }

    public class getEstadoTrama
    {
        public string nid_proc { get; set; }
    }

    public class valTramaError
    {
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    public class insLog
    {
        public long cotizacion { get; set; }
        public string proceso { get; set; }
        public string url { get; set; }
        public string parametros { get; set; }
        public string resultados { get; set; }
        public string nid_proc { get; set; }
    }

}
