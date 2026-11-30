using System.Collections.Generic;
using System.Collections.ObjectModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.General_conditions;

namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Summary
{
    public class SummaryVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic SCLIENT_EMP { get; set; }
        public dynamic SIDDOC_EMP { get; set; }
        public dynamic SSTREET_EMP { get; set; }
        public dynamic SPHONE1_EMP { get; set; }
        public dynamic SPHONE2_EMP { get; set; }
        public dynamic SMAIL_EMP { get; set; }
        public dynamic SCOND_CLAU_ADIC { get; set; }
        public dynamic NEDAD_MIN_COV_CO { get; set; }
        public dynamic NEDAD_MAX_COV_CO { get; set; }
        public dynamic NEDAD_LIM_COV_CO { get; set; }
        public dynamic SWAY_PAY { get; set; }
        public dynamic NAGE_MIN_TIT { get; set; }
        public dynamic NAGE_MAX_TIT { get; set; }
        public dynamic NAGE_LIM_TIT { get; set; }
        public dynamic NAGE_MIN_HIJO { get; set; }
        public dynamic NAGE_MAX_HIJO { get; set; }
        public dynamic NAGE_LIM_HIJO { get; set; }
        public dynamic SDESC_RENOV { get; set; }
        public dynamic NREM_EXC { get; set; }
        public dynamic NAGEMININSM { get; set; } //AP
        public dynamic NAGEMAXINSM { get; set; } //AP
        public dynamic NAGEMAXPERM { get; set; } //AP
        // AP
        public dynamic WAYPAY { get; set; }
        public dynamic PORCEN_PN { get; set; }
        public dynamic HOURS_ANUAL { get; set; }
        public dynamic N_EVENTS { get; set; }
        public dynamic NMESES_R1 { get; set; }
        public dynamic NMESES_R2 { get; set; }
        public dynamic NMESES_S1 { get; set; }
        public dynamic NMESES_S2 { get; set; }
        public dynamic NSEMESTT_T1 { get; set; }
        public dynamic NSEMESTT_T2 { get; set; }
        public dynamic NANIOS_T { get; set; }
        public dynamic NPENSION_U { get; set; }
        public dynamic NSESIONES_AA { get; set; }
        public dynamic NMESES_BB { get; set; }
        public dynamic NANEXO { get; set; }
        public dynamic P_TCEA { get; set; }
        public dynamic SDEDUCIBLE { get; set; }
        public dynamic SCOPAGO { get; set; }
        public dynamic SLIMITE_AGREG { get; set; }
        public dynamic P_CARENCIA { get; set; }
        public dynamic NMESES_PEN { get; set; }

        //AP
        //INI RQ-IMPL-CUADRO-POLICY-SCTR MARC
        public dynamic SPHONE1_BR { get; set; }
        public dynamic SMAIL_BR { get; set; }
        public dynamic SSTREET_BR { get; set; }
        public dynamic SWEB_BR { get; set; }
        public dynamic DISSUEDAT { get; set; }
        //FIN RQ-IMPL-CUADRO-POLICY-SCTR MARC

        public dynamic NPREMIUM_N { get; set; }
        public dynamic NPREMIUM_T { get; set; }
        public dynamic DINI_VIG { get; set; }
        public dynamic DFIN_VIG { get; set; }

        public dynamic NTYPE_POLICY { get; set; }
        public dynamic TYPDOC_TIT { get; set; }
        public dynamic SCOD_SBS { get; set; }

        public ObservableCollection<CertificateCoverVM> coverList = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList2 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList3 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList4 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList5 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList6 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList7 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList8 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<SummaryCoverCoVM> coverComplementList = new ObservableCollection<SummaryCoverCoVM>();
        public ObservableCollection<SummaryGlossProtectaVM> glossProtectaList = new ObservableCollection<SummaryGlossProtectaVM>();
        public ObservableCollection<SummaryGlossProtectaVM> glossProtectaList1 = new ObservableCollection<SummaryGlossProtectaVM>();
        public ObservableCollection<InfoGlossOtherVM> glossOtherList = new ObservableCollection<InfoGlossOtherVM>();
        public ObservableCollection<InfoGlossOtherVM> glossOthersComerList = new ObservableCollection<InfoGlossOtherVM>(); //AP
        public ObservableCollection<InfoGlossOtherVM> glossOthersList = new ObservableCollection<InfoGlossOtherVM>(); // AP
        public ObservableCollection<SummaryClaimGlossProtectaVM> claimGlossProtectaList = new ObservableCollection<SummaryClaimGlossProtectaVM>();
        public List<BaseCover> CONDITION_COVER = new List<BaseCover>();
        public ObservableCollection<ExclusionVM> exclusionList = new ObservableCollection<ExclusionVM>(); //AP
        public ObservableCollection<ExclusionVM> exclusionList1 = new ObservableCollection<ExclusionVM>(); //AP
        public ObservableCollection<ExclusionVM> exclusionList2 = new ObservableCollection<ExclusionVM>(); //AP
        public ObservableCollection<ExclusionVM> exclusionList3 = new ObservableCollection<ExclusionVM>(); //AP
    }
}
