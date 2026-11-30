using System.Collections.ObjectModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.General_conditions;

namespace WSPlataforma.Entities.DocQuotationModel.ViewModel.Dto
{
    public class InfoGeneralQuotationVM
    {
        public dynamic NID_COTIZACION { get; set; }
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
        public dynamic NCANT_EMP { get; set; }
        public dynamic NCANT_WORKER { get; set; }
        public dynamic NCANTRISK_WORKER { get; set; }
        /*public dynamic NTOT_PAYMONT1 { get; set; }
        public dynamic NTOT_PAYMONT2 { get; set; }
        public dynamic NTOT_PAY { get; set; }*/
        //public dynamic NRATE_EMP { get; set; }
        public dynamic DINI_VIG { get; set; }
        public dynamic DFIN_VIG { get; set; }
        public dynamic FECHA_FIRMA { get; set; }
        public dynamic COMMENT_FINAL { get; set; }
        public dynamic SVALIDITY { get; set; } // JDD
        public dynamic SCURRENCY { get; set; } // JDD
        public dynamic NAGE_MAX_PAYROLL { get; set; } // JDD
        public dynamic NAGE_AVG_PAYROLL { get; set; } // JDD
        public dynamic SCOMISSION_BR { get; set; } // JDD
        public dynamic SWAY_PAY { get; set; } // JDD
        public dynamic SDAY_PAY { get; set; } // JDD
        public dynamic SDATE_FINAL { get; set; } // JDD
        public dynamic NAGE_MAX_CO_CO { get; set; }
        public dynamic NAGE_MAX_CO_AD { get; set; }
        public dynamic SPREMIUM_MIN { get; set; }
        public dynamic NDIA_IND_HOSP { get; set; }
        public dynamic NAGE_MIN_TIT { get; set; }
        public dynamic NAGE_MAX_TIT { get; set; }
        public dynamic NAGE_LIM_TIT { get; set; }
        public dynamic NAGE_MIN_HIJO { get; set; }
        public dynamic NAGE_MAX_HIJO { get; set; }
        public dynamic NAGE_LIM_HIJO { get; set; }
        //INI RQ-IMPL-SLIP-SCTR MARC
        public dynamic ACTECO_TIT { get; set; }
        public dynamic SCOMMERCIAL_PREMIUM_TOT { get; set; }
        public dynamic SADVISORY_BR { get; set; }
        public dynamic SFREQUENCY_PAY { get; set; }
        public dynamic SSITE_PAY { get; set; }
        //INI RQ-IMPL-SLIP-SCTR MARC
        //public dynamic SNRO_ACC { get; set; }
        public dynamic STYPE_POLICY { get; set; }
        public dynamic STYPE_FACT { get; set; }
        public dynamic STYPE_MOD { get; set; }
        public dynamic SDESCRIPT_FRECUENCIA { get; set; }
        public dynamic SDESCRIPT_RENOVACION { get; set; }
        public dynamic NCOMISION_CORR { get; set; }
        public dynamic NCOMISION_COM { get; set; }
        public dynamic STEXT_ASG { get; set; }
        public dynamic STEXT_COVER { get; set; }
        public dynamic FLAG_VIAJE { get; set; }
        public dynamic FLAG_COVER { get; set; }
        public dynamic FLAG_INDIVIDUAL { get; set; }
        public dynamic HAS_FLAG_COVER { get; set; }
        public dynamic has_benefit { get; set; }
        public dynamic has_assistence { get; set; }
        public dynamic STEXT_ASSISTENCES { get; set; }
        public dynamic SMONEDA { get; set; }
        public dynamic STEXT_CONDSPECIAL { get; set; }
        public dynamic SLIMITE_AGREG { get; set; }
        public dynamic STEXT_BENEFITS { get; set; }
        public dynamic SDESCRIPTPRODMASTER { get; set; }

        /*public ObservableCollection<PrintRequestInsuredVM> insuredList = new ObservableCollection<PrintRequestInsuredVM>();
        public ObservableCollection<PrintRequestPaymentVM> paymentList = new ObservableCollection<PrintRequestPaymentVM>();*/
        public ObservableCollection<InfoInsuredQuotationVM> insuredList = new ObservableCollection<InfoInsuredQuotationVM>();
        public ObservableCollection<InfoRateQuotationVM> rateList = new ObservableCollection<InfoRateQuotationVM>();
        public ObservableCollection<InfoAccountQuotationVM> accountList = new ObservableCollection<InfoAccountQuotationVM>();
        public ObservableCollection<CertificateCoverVM> coverList = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList2 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList3 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList4 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList5 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList6 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList7 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<CertificateCoverVM> coverList8 = new ObservableCollection<CertificateCoverVM>();
        public ObservableCollection<InfoCoverCoQuotationVM> coverComplementList = new ObservableCollection<InfoCoverCoQuotationVM>();
        public ObservableCollection<InfoGlossExclusiveCoQuotationVM> glossExclusiveCoList = new ObservableCollection<InfoGlossExclusiveCoQuotationVM>();
        public ObservableCollection<InfoGlossExclusiveAdQuotationVM> glossExclusiveAdList = new ObservableCollection<InfoGlossExclusiveAdQuotationVM>();
        public ObservableCollection<InfoGlossProtectaQuotationVM> glossProtectaList = new ObservableCollection<InfoGlossProtectaQuotationVM>();
        public ObservableCollection<InfoRateDetVM> ratePremiumList = new ObservableCollection<InfoRateDetVM>(); // JDD
        public ObservableCollection<InfoRateDetVM> ratePremiumExList = new ObservableCollection<InfoRateDetVM>(); // JDD
        public ObservableCollection<InfoOverPayVM> coverOverPayList = new ObservableCollection<InfoOverPayVM>();
        public ObservableCollection<InfoRateDetVM> ratePremiumRemExList = new ObservableCollection<InfoRateDetVM>();
        public ObservableCollection<InfoBenefitQuotationVM> benefitList = new ObservableCollection<InfoBenefitQuotationVM>();
        public ObservableCollection<InfoAssistanceQuotationVM> assistanceList = new ObservableCollection<InfoAssistanceQuotationVM>();
        public ObservableCollection<InfoServicesQuotationVM> adicionalServicesList = new ObservableCollection<InfoServicesQuotationVM>();
        public ObservableCollection<ExclusionVM> exclusionList = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<ExclusionVM> exclusionList1 = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<ExclusionVM> exclusionList2 = new ObservableCollection<ExclusionVM>();
        public ObservableCollection<ExclusionVM> exclusionList3 = new ObservableCollection<ExclusionVM>();
    }

    public class InfoBenefitQuotationVM
    {
        public dynamic SDESCRIPT_BENEF { get; set; }
        public dynamic SDESCRIPT_BENEF_PORC { get; set; }
        public dynamic BENEF_PORCAMOUNT { get; set; }
    }

    public class InfoAssistanceQuotationVM
    {
        public dynamic SDESCRIPT_ASSIT { get; set; }
        public dynamic DEDUC_ASSIT { get; set; }
        public dynamic PORCEN_COVER_ASSIT { get; set; }
        public dynamic EVENTS_ASSIT { get; set; }
        public dynamic COD_URL { get; set; }
    }

    public class InfoServicesQuotationVM
    {
        public dynamic SDESC_SURCHARGE { get; set; }

    }
}
