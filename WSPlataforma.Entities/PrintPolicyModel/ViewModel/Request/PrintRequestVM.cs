using System.Collections.ObjectModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.General_conditions;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Particular_conditions;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Summary;

namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Request
{
    public class PrintRequestVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic SCLIENT_EMP { get; set; }
        public dynamic SIDDOC_EMP { get; set; }
        public dynamic SSTREET_EMP { get; set; }
        public dynamic SPHONE1_EMP { get; set; }
        public dynamic SPHONE2_EMP { get; set; }
        public dynamic SMAIL_EMP { get; set; }
        public dynamic SCLIENT_TIT { get; set; }
        public dynamic SIDDOC_TIT { get; set; }
        public dynamic SSTREET_TIT { get; set; }
        public dynamic SPHONE1_TIT { get; set; }
        public dynamic SCLIENT_BR { get; set; }
        public dynamic SIDDOC_BR { get; set; }
        public dynamic SSTREET_BR { get; set; }
        public dynamic SPHONE1_BR { get; set; }
        public dynamic COD_SBS { get; set; }
        public dynamic SMAIL_BR { get; set; }
        public dynamic NTIEMPO_ASE { get; set; }
        public dynamic DINI_VIG { get; set; }
        public dynamic DFIN_VIG { get; set; }
        public dynamic NRENOVACION { get; set; }
        public dynamic SDESCRIPT_RENOVACION { get; set; }
        public dynamic NPREMIUM { get; set; }
        public dynamic SGLOSA1_EXCLU { get; set; }
        public dynamic SGLOSA2_EXCLU { get; set; }
        public dynamic SGLOSA3_EXCLU { get; set; }
        public dynamic SGLOSA1_PROTECTA { get; set; }
        public dynamic SGLOSA2_PROTECTA { get; set; }
        public dynamic SGLOSA3_PROTECTA { get; set; }
        public dynamic SGLOSA4_PROTECTA { get; set; }

        public dynamic SMUNI_PROV_TIT { get; set; }
        public dynamic NAGEMININSM { get; set; }
        public dynamic DISSUEDAT { get; set; }
        public dynamic SWAY_PAY { get; set; }
        public dynamic NPREMIUM_COVID { get; set; }
        public dynamic NPREMIUM_TOTAL_COVID { get; set; }
        public dynamic SACTIVIDAD { get; set; }
        public dynamic SDEVOL { get; set; }
        public dynamic NAMOUNT { get; set; }
        public dynamic SCOMMENT { get; set; }
        public dynamic SDATE_FINAL { get; set; }
        public dynamic NBILLNUM { get; set; }
        public dynamic STEXT_MINA { get; set; }
        public dynamic NCONSTANCIA { get; set; }
        public dynamic NREM_EXC { get; set; }

        /*INI CHANGES COVID MARC*/
        public dynamic SCLIENAME_ASE { get; set; }
        public dynamic SSTREET_ASE { get; set; }
        public dynamic SIDDOC_ASE { get; set; }
        public dynamic DBIRTHDAT_ASE { get; set; }
        public dynamic SSEXO_ASE { get; set; }
        public dynamic SPHONE_ASE { get; set; }
        public dynamic SMAIL_ASE { get; set; }
        public dynamic NAGE_MIN_TIT { get; set; }
        public dynamic NAGE_MAX_TIT { get; set; }
        public dynamic NAGE_LIM_TIT { get; set; }
        public dynamic SCOD_SBS { get; set; }
        public dynamic NSOL_CERTIF { get; set; }
        /*FIN CHANGES COVID MARC*/

        public dynamic INI_VIG_POLICY { get; set; }
        public dynamic FIN_VIG_POLICY { get; set; }
        public dynamic L_FECHA { get; set; }

        /*INI RQ-IMPL-CUADRO-POLICY-SCTR MARC */
        public dynamic SCOD_SBS_EMP { get; set; }
        public dynamic SACTECO_TIT { get; set; }
        public dynamic SCODE_CIU_TIT { get; set; }
        public dynamic SCHARGE_CONTR_TIT { get; set; }
        public dynamic SMAIL_TIT { get; set; }
        public dynamic SPROVINCE_TIT { get; set; }
        public dynamic SDEPARTMENT_TIT { get; set; }
        public dynamic SRATEPAY { get; set; }
        public dynamic SSITE_PAY { get; set; }
        public dynamic SNAME_CONTR { get; set; }
        public dynamic SIDDOC_CONTR { get; set; }
        public dynamic SCURRENCY_DES { get; set; }
        /*FIN RQ-IMPL-CUADRO-POLICY-SCTR MARC */
        //ACCPER
        public dynamic NPREMIUM_N { get; set; }
        public dynamic NPREMIUM_T { get; set; }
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
        public dynamic SIDDOC { get; set; }
        public dynamic SPHONE_TIT { get; set; }
        public dynamic SNAME_ASE { get; set; }
        public dynamic SFECHANAC_ASE { get; set; }
        public dynamic SGENERO_ASE { get; set; }
        public dynamic SEMAIL_ASE { get; set; }
        public dynamic SCLIENAME_BEN1 { get; set; }
        public dynamic SSTREET_BEN1 { get; set; }
        public dynamic SCLIENAME_BEN2 { get; set; }
        public dynamic SSTREET_BEN2 { get; set; }
        public dynamic SRELACION_BEN1 { get; set; }
        public dynamic SRELACION_BEN2 { get; set; }
        public dynamic STEXT_ASSISTENCES { get; set; }
        public dynamic NTYPE_POLICY { get; set; } //
        public dynamic SRELACION_ASE { get; set; } //
        public dynamic NCOMMI_COMER { get; set; }
        public dynamic NCOMMI_BROKER { get; set; }
        public dynamic NCOMMI_PROMO { get; set; }
        public dynamic DINI_VIG_CERT { get; set; }
        public dynamic DFIN_VIG_CERT { get; set; }
        public dynamic NAGEMAXINSM { get; set; }
        public dynamic NAGEMAXPERM { get; set; }
        public dynamic WAYPAY { get; set; }
        public dynamic STEXT_BENEFITS { get; set; }
        public dynamic SIDDOC_BEN1 { get; set; }
        public dynamic NPARTICIP_BEN1 { get; set; }
        public dynamic TYPDOC_TIT { get; set; }
        public dynamic L_SCLIENT_BEN1 { get; set; }
        public dynamic L_SSTREET_BEN1 { get; set; }
        public dynamic L_SRELACION_BEN1 { get; set; }
        public dynamic L_NPARTICIP_BEN1 { get; set; }
        public dynamic L_SCLIENT_BEN2 { get; set; }
        public dynamic L_SSTREET_BEN2 { get; set; }
        public dynamic L_SRELACION_BEN2 { get; set; }
        public dynamic L_NPARTICIP_BEN2 { get; set; }
        public dynamic PCONDITIONS { get; set; }
        public dynamic SREGISTERNUM { get; set; }
        public dynamic SPLANILLA_TOTAL { get; set; }
        //
        //Cambios Solicitud Seguro Degravamen
        public dynamic SCLIENT_TIT_AP { get; set; }
        public dynamic SCLIENT_TIT_AM { get; set; }
        public dynamic SCLIENT_TIT_N { get; set; }
        public dynamic DBIRTHD_TIT { get; set; }
        public dynamic SPROFESSION_TIT { get; set; }
        public dynamic SSEX_TIT { get; set; }
        public dynamic SNATIONALITY_TIT { get; set; }
        public dynamic SPHONEFIJ_TIT { get; set; }
        public dynamic SPHONEMOV_TIT { get; set; }
        public dynamic SCIVILSTAT_TIT { get; set; }
        public dynamic SDISTRICT_TIT { get; set; }
        public dynamic SNOMDOC_TIT { get; set; }
        public dynamic NRNPDP { get; set; }
        public dynamic SDATABANK { get; set; }
        public dynamic NT_CREDIT { get; set; }

        public ObservableCollection<PrintRequestInsuredVM> insuredList = new ObservableCollection<PrintRequestInsuredVM>();
        public ObservableCollection<PrintRequestPaymentVM> paymentList = new ObservableCollection<PrintRequestPaymentVM>();
        public ObservableCollection<CertificateCoverVM> coverList = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList2 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList3 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList4 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList5 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList6 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList7 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList8 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<PrintRequestCoverComplement> coverComplementList = new ObservableCollection<PrintRequestCoverComplement>();
        public ObservableCollection<PrintRequestCoverAdditional> coverAdditionalList = new ObservableCollection<PrintRequestCoverAdditional>();
        public ObservableCollection<PrintRequestGlossExclusiveCoVM> glossExclusiveCoList = new ObservableCollection<PrintRequestGlossExclusiveCoVM>();
        public ObservableCollection<PrintRequestGlossExclusiveAdVM> glossExclusiveAdList = new ObservableCollection<PrintRequestGlossExclusiveAdVM>();
        public ObservableCollection<PrintRequestGlossProtectaVM> glossProtectaList = new ObservableCollection<PrintRequestGlossProtectaVM>();

        public ObservableCollection<PrintRequestInsuredVM> insuredListMod = new ObservableCollection<PrintRequestInsuredVM>();
        public ObservableCollection<PrintRequestInsuredVM> insuredList3 = new ObservableCollection<PrintRequestInsuredVM>();
        public ObservableCollection<InfoInsuredDetailVM> infoInsuredList = new ObservableCollection<InfoInsuredDetailVM>();
        public CertificateVM certificateVM = new CertificateVM();
        public ObservableCollection<CertificateGlossProtectaVM> glossProtectaList1 = new ObservableCollection<CertificateGlossProtectaVM>();
        public ObservableCollection<CertificateGlossProtectaVM> glossProtectaList2 = new ObservableCollection<CertificateGlossProtectaVM>();
        public ObservableCollection<CertificateCoverVM> coverList1 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<InfoGlosOtherVM> glossOthersList = new ObservableCollection<InfoGlosOtherVM>();
        public ObservableCollection<CertificateBenefits> benefitList = new ObservableCollection<CertificateBenefits>();
        public ObservableCollection<ParticularConditionsAssists> assistList = new ObservableCollection<ParticularConditionsAssists>();
        public ObservableCollection<CertificateBenefits> beneficiaryList = new ObservableCollection<CertificateBenefits>();
        public ObservableCollection<ExclusionVM> exclusionList = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<InfoGlossOtherVM> glossOthersComerList = new ObservableCollection<InfoGlossOtherVM>();
        public ObservableCollection<AnexoPDF> anexosList = new ObservableCollection<AnexoPDF>();
    }
}
