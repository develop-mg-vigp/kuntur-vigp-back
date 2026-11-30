using System.Collections.Generic;
using System.Collections.ObjectModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.General_conditions;

namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate
{
    public class CertificateVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic NCERTIF { get; set; }
        public dynamic SCLIENT_EMP { get; set; }
        public dynamic SIDDOC_EMP { get; set; }
        public dynamic SSTREET_EMP { get; set; }
        public dynamic SPHONE1_EMP { get; set; }
        public dynamic SPHONE2_EMP { get; set; }
        public dynamic SMAIL_EMP { get; set; }
        public dynamic SCLIENT_TIT { get; set; }
        public dynamic SIDDOC_TIT { get; set; }
        public dynamic SSTREET_TIT { get; set; }
        public dynamic SPHONE_TIT { get; set; }

        public dynamic SCLIENAME_ASE { get; set; }
        public dynamic SIDDOC_ASE { get; set; }
        public dynamic SSTREET_ASE { get; set; }
        public dynamic SPHONE_ASE { get; set; }
        public dynamic DBIRTHDAT_ASE { get; set; }
        public dynamic SRELACION_ASE { get; set; }
        public dynamic DINI_VIG_CERT { get; set; }
        public dynamic DFIN_VIG_CERT { get; set; }
        public dynamic SSEXO_ASE { get; set; }
        public dynamic SMAIL_ASE { get; set; }
        public dynamic DINI_VIG { get; set; }
        public dynamic DFIN_VIG { get; set; }
        public dynamic NPREMIUM_COVID { get; set; }
        public dynamic NPREMIUM_TOTAL_COVID { get; set; }
        public dynamic SWAY_PAY { get; set; }
        public dynamic STELEFONO_ASE { get; set; }
        public dynamic SDIRECCION_ASE { get; set; }

        public dynamic SDESCRIPT_CLAU_AD { get; set; }
        public dynamic NEDAD_MIN_COV_CO { get; set; }
        public dynamic NEDAD_MAX_COV_CO { get; set; }
        public dynamic NEDAD_LIM_COV_CO { get; set; }
        public dynamic NEDAD_MIN_COV_AD { get; set; }
        public dynamic NEDAD_MAX_COV_AD { get; set; }
        public dynamic NEDAD_LIM_COV_AD { get; set; }
        public dynamic DISSUEDAT { get; set; }
        public dynamic NAGEMININSM { get; set; }
        public dynamic NREM_EXC { get; set; }

        /*INI CHANGES COVID MARC*/
        public dynamic NAGE_MIN_TIT { get; set; }
        public dynamic NAGE_MAX_TIT { get; set; }
        public dynamic NAGE_LIM_TIT { get; set; }
        public dynamic SSRELACION { get; set; }
        public dynamic SCOD_SBS { get; set; }
        public dynamic SCLIENAME_BRO { get; set; }
        public dynamic NCOMMI_COMER { get; set; }
        public dynamic COD_SBS { get; set; }
        /*FIN CHANGES COVID MARC*/

        /*INI RQ-IMPL-CUADRO-POLICY-SCTR MARC */
        public dynamic SNACIONALITY { get; set; }
        public dynamic SPROFESION { get; set; }
        /*FIN RQ-IMPL-CUADRO-POLICY-SCTR MARC */
        //AP
        public dynamic SCLIENAME_BEN1 { get; set; }
        public dynamic SSTREET_BEN1 { get; set; }
        public dynamic SCLIENAME_BEN2 { get; set; }
        public dynamic SSTREET_BEN2 { get; set; }
        public dynamic SRELACION_BEN1 { get; set; }
        public dynamic SRELACION_BEN2 { get; set; }
        public dynamic NPREMIUM_N { get; set; }
        public dynamic NPREMIUM_T { get; set; }
        public dynamic DINI_VIG_CER { get; set; }
        public dynamic DFIN_VIG_CER { get; set; }
        public dynamic NCOMMI_BROKER { get; set; }
        public dynamic NCOMMI_PROMO { get; set; }
        public dynamic NAGEMAXINSM { get; set; }
        public dynamic NAGEMAXPERM { get; set; }
        public dynamic SWEB_EMP { get; set; }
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
        public dynamic WAYPAY { get; set; }
        public dynamic NMESES_PEN { get; set; }
        public dynamic SIDDOC { get; set; }

        public dynamic SEMAIL_ASE { get; set; }
        public dynamic SFECHANAC_ASE { get; set; }
        public dynamic SGENERO_ASE { get; set; }
        public dynamic SIDDOC_BEN1 { get; set; }
        public dynamic NPARTICIP_BEN1 { get; set; }
        public dynamic NPARTICIP_BEN2 { get; set; }
        public dynamic SBS_PROTECTA { get; set; }
        public dynamic SNAME_BROKER { get; set; }
        public dynamic NINTER_BROKER { get; set; }
        public dynamic SNAME_COMER { get; set; }
        public dynamic NCLIENT_COMER { get; set; }
        public dynamic STEXT_ASSISTENCES { get; set; }
        public dynamic SMESES_R1 { get; set; }
        public dynamic STEXT_BENEFITS { get; set; }
        public dynamic NTYPE_POLICY { get; set; }
        public dynamic TYPDOC_TIT { get; set; }
        public dynamic NPREMIUM_N_ASEG { get; set; }
        public dynamic NPREMIUM_T_ASEG { get; set; }
        //APS

        public ObservableCollection<CertificateCoverVM> coverList = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList2 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList3 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList4 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList5 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList6 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList7 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList8 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverCoVM> coverComplementList = new ObservableCollection<CertificateCoverCoVM>();
        public ObservableCollection<CertificateCoverCoVM> coverComplementList2 = new ObservableCollection<CertificateCoverCoVM>();
        public ObservableCollection<CertificateCoverCoVM> coverComplementList3 = new ObservableCollection<CertificateCoverCoVM>();
        public ObservableCollection<CertificateCoverAdVM> coverAdditionalList = new ObservableCollection<CertificateCoverAdVM>();
        public ObservableCollection<CertificateCoverAdVM> coverAdditionalList2 = new ObservableCollection<CertificateCoverAdVM>();
        public ObservableCollection<CertificateGlossProtectaVM> glossProtectaList = new ObservableCollection<CertificateGlossProtectaVM>();
        public ObservableCollection<CertificateGlossProtectaVM> glossProtectaList1 = new ObservableCollection<CertificateGlossProtectaVM>();
        public ObservableCollection<CertificateClaimGlossProtectaVM> claimGlossProtectaList = new ObservableCollection<CertificateClaimGlossProtectaVM>();
        public ObservableCollection<InfoGlosOtherVM> glossOthersList = new ObservableCollection<InfoGlosOtherVM>(); //AP
        public ObservableCollection<InfoGlosOtherVM> glossOtherList = new ObservableCollection<InfoGlosOtherVM>(); //AP
        public ObservableCollection<InfoGlosOtherVM> glossOthersComerList = new ObservableCollection<InfoGlosOtherVM>(); //AP
        public ObservableCollection<CertificateBenefits> benefitList = new ObservableCollection<CertificateBenefits>(); //AP
        public ObservableCollection<ExclusionVM> exclusionList = new ObservableCollection<ExclusionVM>(); //AP
        public ObservableCollection<ExclusionVM> exclusionList1 = new ObservableCollection<ExclusionVM>(); //AP
        public ObservableCollection<ExclusionVM> exclusionList2 = new ObservableCollection<ExclusionVM>(); //AP
        public ObservableCollection<ExclusionVM> exclusionList3 = new ObservableCollection<ExclusionVM>(); //AP
        public List<CertificateVM> CERTIFICATE_LIST { get; set; }
        public List<BaseCover> CONDITION_COVER = new List<BaseCover>();
    }
}
