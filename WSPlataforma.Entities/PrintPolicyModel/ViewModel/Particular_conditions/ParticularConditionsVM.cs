using System.Collections.ObjectModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate;

namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Particular_conditions
{
    public class ParticularConditionsVM : BaseFormatVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic SCURREN_DES { get; set; }
        public dynamic DINI_VIG { get; set; }
        public dynamic DFIN_VIG { get; set; }
        public dynamic SCLIENT_TIT { get; set; }
        public dynamic SIDDOC_TIT { get; set; }
        public dynamic SSTREET_TIT { get; set; }
        public dynamic SMUNI_PROV_TIT { get; set; }
        public dynamic SPHONE_TIT { get; set; }
        public dynamic SCURREN_SDES { get; set; }
        public dynamic NPREMIUM_N { get; set; }
        public dynamic NPREMIUM_T { get; set; }
        public dynamic NCOMMISSION_BR { get; set; }
        public dynamic NCOMMISSION_PR { get; set; }
        public dynamic SCOD_SBS { get; set; }
        public dynamic SRATEPAY { get; set; }
        public dynamic SBROKER { get; set; }
        public dynamic SREGISTERNUM { get; set; }
        public dynamic DISSUEDAT { get; set; }
        public dynamic SWAY_PAY { get; set; }
        public dynamic NPREMIUM_COVID { get; set; }
        public dynamic NPREMIUM_TOTAL_COVID { get; set; }
        public dynamic SCLIENTNAME { get; set; }
        public dynamic NCOMMI_COMER { get; set; }
        public dynamic NAGE_MIN_TIT { get; set; }
        public dynamic NAGE_MAX_TIT { get; set; }
        public dynamic NAGE_LIM_TIT { get; set; }
        public dynamic NAGE_MIN_HIJO { get; set; }
        public dynamic NAGE_MAX_HIJO { get; set; }
        public dynamic NAGE_LIM_HIJO { get; set; }
        public dynamic SDESC_RENOV { get; set; }
        public dynamic COD_SBS { get; set; }
        public dynamic NREM_EXC { get; set; }
        public dynamic STEXT_ASG { get; set; } //AP
        public dynamic NCOMMI_BROKER { get; set; } //AP
        public dynamic NCOMMI_PROMO { get; set; } //AP
        public dynamic NAGEMININSM { get; set; } //AP
        public dynamic NAGEMAXINSM { get; set; } //AP
        public dynamic NAGEMAXPERM { get; set; } //AP

        /*INI CHANGES COVID MARC*/
        public dynamic SCLIENAME_ASE { get; set; }
        public dynamic SIDDOC_ASE { get; set; }
        public dynamic SSTREET_ASE { get; set; }
        public dynamic SPHONE_ASE { get; set; }
        public dynamic SCLIENT_CON { get; set; }
        public dynamic SIDDOC_CON { get; set; }
        public dynamic SSTREET_CON { get; set; }
        public dynamic SPHONE_CON { get; set; }
        public dynamic SCLIENT_DEP { get; set; }
        public dynamic SIDDOC_DEP { get; set; }
        public dynamic SSTREET_DEP { get; set; }
        public dynamic SPHONE_DEP { get; set; }
        /*FIN CHANGES COVID MARC*/

        /*INI RQ-IMPL-CUADRO-POLICY-SCTR MARC */
        public dynamic SCLIENT_EMP { get; set; }
        public dynamic SIDDOC_EMP { get; set; }
        public dynamic SSTREET_EMP { get; set; }
        public dynamic SPHONE1_EMP { get; set; }
        public dynamic SPHONE2_EMP { get; set; }
        public dynamic SMAIL_EMP { get; set; }
        public dynamic SBRANCH { get; set; }
        public dynamic SVALIDITY { get; set; }
        public dynamic SACTECO_TIT { get; set; }
        public dynamic SMAIL_TIT { get; set; }
        public dynamic DVAL_COVER_DT_FROM { get; set; }
        public dynamic DVAL_COVER_DT_TO { get; set; }
        public dynamic SLOCATION_DES { get; set; }
        public dynamic SCOMMERCIAL_PREMIUM { get; set; }
        public dynamic SIGV { get; set; }
        public dynamic SPREMIUM_TOT { get; set; }
        public dynamic SSITE_PAY { get; set; }
        public dynamic NTCEA { get; set; }
        public dynamic SCHARGE_BROKER { get; set; }
        public dynamic SCHARGE_SPONSOR { get; set; }
        public dynamic SCHARGE_BANCA { get; set; }
        public dynamic SDATE_FINAL { get; set; }
        //ACCPER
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
        public dynamic has_benefit { get; set; }
        public dynamic SNAME_BROKER { get; set; }
        public dynamic NINTER_BROKER { get; set; }
        public dynamic SNAME_COMER { get; set; }
        public dynamic NCLIENT_COMER { get; set; }
        public dynamic FLAG_COMER { get; set; }
        public dynamic FLAG_CORRE { get; set; }
        public dynamic FLAG_PROMO { get; set; }
        public dynamic STEXT_ASSISTENCES { get; set; }
        public dynamic NTYPE_POLICY { get; set; }
        public dynamic TYPDOC_TIT { get; set; }
        public dynamic STEXT_BENEFITS { get; set; }
        //
        /*FIN RQ-IMPL-CUADRO-POLICY-SCTR MARC */
        public ObservableCollection<ParticularConditionsModuleVM> moduleList = new ObservableCollection<ParticularConditionsModuleVM>();
        public ObservableCollection<CertificateCoverVM> coverList = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList2 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList3 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList4 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList5 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList6 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList7 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList8 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<ParticularConditionsCoverCoVM> coverComplementList = new ObservableCollection<ParticularConditionsCoverCoVM>();
        public ObservableCollection<ParticularConditionsCoverAdVM> coverAdditionalList = new ObservableCollection<ParticularConditionsCoverAdVM>();
        public ObservableCollection<ParticularConditionsPremiumRateCoVM> premiumListCo = new ObservableCollection<ParticularConditionsPremiumRateCoVM>();
        public ObservableCollection<ParticularConditionsPremiumRateAdVM> premiumListAd = new ObservableCollection<ParticularConditionsPremiumRateAdVM>();
        public ObservableCollection<ParticularConditionsGlossProtectaVM> glossProtectaList = new ObservableCollection<ParticularConditionsGlossProtectaVM>();
        public ObservableCollection<ParticularConditionsGlossProtectaVM> glossProtectaList1 = new ObservableCollection<ParticularConditionsGlossProtectaVM>();
        public ObservableCollection<ParticularConditionsClaimGlossProtectaVM> claimGlossProtectaList = new ObservableCollection<ParticularConditionsClaimGlossProtectaVM>();
        public ObservableCollection<ParticularConditionsPremiumRateCoVM> premiumListCoMod = new ObservableCollection<ParticularConditionsPremiumRateCoVM>();
        public ObservableCollection<InfoInsuredVM> infoInsuredList = new ObservableCollection<InfoInsuredVM>();/*CHANGES COVID MARC*/
        public ObservableCollection<ParticularConditionsBenefits> benefitList = new ObservableCollection<ParticularConditionsBenefits>(); //AP
        public ObservableCollection<ParticularConditionsAssists> assistList = new ObservableCollection<ParticularConditionsAssists>();
        public ObservableCollection<CertificateVM> infoCertificate = new ObservableCollection<CertificateVM>();
        public ObservableCollection<ParticularConditionsBenefits> beneficiaryList = new ObservableCollection<ParticularConditionsBenefits>();  // Cambios R.P.
        public ObservableCollection<ParticularConditionsCoverVM> coverRequiredList = new ObservableCollection<ParticularConditionsCoverVM>();  // Cambios R.P.
        public ObservableCollection<ParticularConditionsCoverVM> coverOptionalList = new ObservableCollection<ParticularConditionsCoverVM>();  // Cambios R.P.
    }
}
