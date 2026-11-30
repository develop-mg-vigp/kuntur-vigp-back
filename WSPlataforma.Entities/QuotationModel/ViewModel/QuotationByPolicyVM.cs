using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class QuotationByPolicyVM
    {
        public QuotationByPolicyVM()
        {
            Detail = new List<QuotationByPolicyDetailVM>();
            DetailComer = new List<QuotationByPolicyComerVM>();
        }
        public QuotationByPolicyHeaderVM Header { get; set; }
        public List<QuotationByPolicyDetailVM> Detail { get; set; }
        public List<QuotationByPolicyComerVM> DetailComer { get; set; }
    }

    public class QuotationByPolicyHeaderVM
    {
        public QuotationByPolicyHeaderVM() { }

        public string P_SCLIENT { get; set; }
        public string P_NCURRENCY { get; set; }
        public string P_NBRANCH { get; set; }
        public string P_DSTARTDATE { get; set; }
        public string P_DEXPIRDAT { get; set; }
        public string P_NIDCLIENTLOCATION { get; set; }
        public string P_SCOMMENT { get; set; }
        public string P_SRUTA { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_NACT_MINA { get; set; }
        public string P_NTIP_RENOV { get; set; }
        public string P_NPAYFREQ { get; set; }
        public string P_SCOD_ACTIVITY_TEC { get; set; }
        public string P_SCOD_CIUU { get; set; }
        public string P_NTIP_NCOMISSION { get; set; }
        public string P_NPRODUCT { get; set; }
        public string P_NCOMISION_SAL_PR { get; set; }
        public string P_DSTARTDATE_ASE { get; set; }
        public string P_DEXPIRDAT_ASE { get; set; }
        public string P_NCOMPANY_LNK { get; set; }
        public string P_SCOTIZA_LNK { get; set; }
        public string P_NIDPLAN { get; set; }
    }

    public class QuotationByPolicyDetailVM
    {
        public string P_NPRODUCT { get; set; }
        public string P_NMODULEC { get; set; }
        public string P_NTOTAL_TRABAJADORES { get; set; }
        public string P_NMONTO_PLANILLA { get; set; }
        public string P_NTASA_CALCULADA { get; set; }
        public string P_NTASA_PROP { get; set; }
        public string P_NPREMIUM_MENSUAL { get; set; }
        public string P_NPREMIUM_MIN { get; set; }
        public string P_NPREMIUM_MIN_PR { get; set; }
        public string P_NPREMIUM_END { get; set; }
        public string P_NSUM_PREMIUMN { get; set; }
        public string P_NSUM_IGV { get; set; }
        public string P_NSUM_PREMIUM { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_NRATE { get; set; }
        public string P_NDISCOUNT { get; set; }
        public string P_NACTIVITYVARIACTION { get; set; }
        public string P_DEFFECDATE { get; set; }
        public string P_FLAG { get; set; }
    }

    public class QuotationByPolicyComerVM
    {
        public string P_NID_COTIZACION { get; set; }
        public string P_NIDTYPECHANNEL { get; set; }
        public string P_NINTERMED { get; set; }
        public string P_SCLIENT_COMER { get; set; }
        public string P_NCOMISION_SAL { get; set; }
        public string P_NCOMISION_SAL_PR { get; set; }
        public string P_NCOMISION_PEN { get; set; }
        public string P_NCOMISION_PEN_PR { get; set; }
        public string P_NPRINCIPAL { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_NSHARE { get; set; }
    }

}
