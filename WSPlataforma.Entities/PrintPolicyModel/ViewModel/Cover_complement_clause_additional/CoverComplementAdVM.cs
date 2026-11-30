using System.Collections.Generic;
using System.Collections.ObjectModel;
using WSPlataforma.Entities.DocQuotationModel.ViewModel.Dto;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.General_conditions;

namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Cover_complement_clause_additional
{
    public class CoverComplementAdVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic SCOD_SBS { get; set; }
        public dynamic NAGEMAXPERM { get; set; }
        public dynamic SCURREN_DES { get; set; }
        public dynamic DISSUEDAT { get; set; }
        public dynamic PORCEN_PN { get; set; }
        public dynamic HOURS_ANUAL { get; set; }
        public dynamic N_EVENTS { get; set; }
        public dynamic STEXT_SUBITEMS { get; set; }
        public dynamic STEXT_EXCLUSION { get; set; }
        public dynamic NTYPE_POLICY { get; set; }
        public dynamic TYPDOC_TIT { get; set; }
        public List<BaseCover> CONDITION_COVER = new List<BaseCover>();
        public ObservableCollection<ExclusionVM> exclusionList = new ObservableCollection<ExclusionVM>();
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
}
