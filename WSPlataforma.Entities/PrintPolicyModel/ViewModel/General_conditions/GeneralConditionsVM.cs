using System.Collections.ObjectModel;
using WSPlataforma.Entities.DocQuotationModel.ViewModel.Dto;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Particular_conditions;

namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.General_conditions
{
    public class GeneralConditionsVM : BaseFormatVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic SCOD_SBS { get; set; }
        public dynamic STEXT_ASSISTENCES { get; set; }
        public dynamic NTYPE_POLICY { get; set; }
        public dynamic TYPDOC_TIT { get; set; }
        public ObservableCollection<ParticularConditionsGlossProtectaVM> glossProtectaList = new ObservableCollection<ParticularConditionsGlossProtectaVM>();
        public ObservableCollection<InfoGlosOtherVM> glossOthersList = new ObservableCollection<InfoGlosOtherVM>();
        public ObservableCollection<ExclusionVM> exclusionList = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<ExclusionVM> exclusionList1 = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<ExclusionVM> exclusionList2 = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<ExclusionVM> exclusionList3 = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<CertificateCoverVM> coverList = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList2 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList3 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList4 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList5 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList6 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList7 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList8 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<InfoBenefitQuotationVM> benefitList = new ObservableCollection<InfoBenefitQuotationVM>();
    }

    public class InfoGlosOtherVM
    {
        public dynamic SGLOSA_OTROS { get; set; }
        public dynamic SGLOSA_PROTECTA { get; set; } //AP
        public dynamic NCOMMI_BROKER { get; set; }
        public dynamic NCOMMI_PROMO { get; set; }
        public dynamic NCOMMI_COMER { get; set; }
        public dynamic WAYPAY { get; set; }
        public dynamic NAGEMAXINSM { get; set; }
        public dynamic NAGEMAXPERM { get; set; }
        public dynamic DINI_VIG_CERT { get; set; }
        public dynamic DFIN_VIG_CERT { get; set; }
        public dynamic REQUEST_GLOSS_PROTE { get; set; }
    }

    public class ExclusionVM
    {
        public dynamic NCOD_EXCLUSION { get; set; }
        public dynamic SBASE { get; set; }
        public dynamic NSTATREGT { get; set; }
        public dynamic SCUSTOM { get; set; }
        public dynamic STEXT_EXCLUSION { get; set; }
        //public dynamic NSTATREG { get; set; }
    }
}
