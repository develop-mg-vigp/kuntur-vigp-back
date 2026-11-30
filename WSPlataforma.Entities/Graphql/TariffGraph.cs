using System.Collections.Generic;

namespace WSPlataforma.Entities.Graphql
{
    public class TariffGraph : TypeRenovGraph
    {
        public string nbranch { get; set; }
        public string channel { get; set; }
        public string currency { get; set; }
        public string policyType { get; set; }
        public string collocationType { get; set; }
        public string profile { get; set; }
        public string billingType { get; set; }
        public string trxCode { get; set; }
        public string renewalType { get; set; }
        public string creditType { get; set; }
        public string birthday_contractor { get; set; }
        public string idTariff { get; set; }
        public string versionTariff { get; set; }
        public string npensiones { get; set; }
        public string application { get; set; }
        public bool visualizar { get; set; }
    }

    public class TypeRenovGraph : FrequencyPayGraph
    {
        public int nproduct_channel { get; set; }
        public int neps { get; set; } = 1;
        public int nusercode { get; set; }
        public int ntype_transac { get; set; }
    }

    public class FrequencyPayGraph
    {
        public int renovationType { get; set; }
    }


    public class TariffIList
    {
        public List<TariffItem> aTariffs { get; set; }
    }

    public class TariffItem
    {
        public int Nidtariff { get; set; }
        public string Sdescript_tariff { get; set; }
    }


    public class TariffPlanItem
    {
        public int Nidtariffplan { get; set; }
        public string SdescriptTariffPlan { get; set; }

        public int Ncurrency { get; set; }
        public List<TariffPlanFunds> Ofunds { get; set; }
    }

    public class TariffPlanFunds
    {
        public int NidInvestmentFund { get; set; }
        public int NcoreFund { get; set; }
        public string Sdescript { get; set; }
        public bool Bstate { get; set; }
    }
    public class TariffAuthigpData
    {
        public string token { get; set; }
    }

    public class TariffAuthVigpVM
    {
        public TariffAuthigpData Data { get; set; }
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
        public List<string> Error { get; set; }
    }

    public class TariffPlanVigpData
    {
        public int nTariffPlanId { get; set; } // VIGP-KAFG 26/02/2025
        public int nTariffPlanVersionId { get; set; } // VIGP-KAFG 26/02/2025
        public bool BapprovedPremium { get; set; }
        public double NuniquePremium { get; set; }
        public double NmonthlyPremium { get; set; }
        public double NeffectRate { get; set; }
        public string Sdescription { get; set; }
        public int Ncurrency { get; set; }
        public int NtariffId { get; set; }
        public int Nmodulec { get; set; }
        public List<TariffPlanCoversVIGP> Acovers { get; set; }
        public TariffPlanCategoriesCostsVigp Ocosts { get; set; }
        public TariffPlanFoundVigp Ofound { get; set; }
        public TariffPlanComissionsVigp Ocomissions { get; set; }
        public TariffPlanBussinessRulesVigp ObussinessRules { get; set; }
    }

    public class TariffPlanBussinessRulesVigp
    {
        public List<TariffPlanBussinessRulesItemVigp> Acategories { get; set; }
    }

    public class TariffPlanBussinessRulesItemVigp
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public List<TariffPlanBussinessRulesItemDataVigp> Adata { get; set; }
    }

    public class TariffPlanBussinessRulesItemDataVigp
    {
        public int Nid { get; set; }
        public string Sdescription { get; set; }
        public dynamic NstartRange { get; set; }
        public dynamic NendRange { get; set; }
        public dynamic Nvalue { get; set; }
        public dynamic Nvalue2 { get; set; } // Este valor es numerico pero puede ser Nulo
        public string Sstate { get; set; }
        public int Ncategory { get; set; }
        public int Ntype { get; set; }
        public int Nkey { get; set; }

    }

    public class TariffPlanComissionsVigp
    {
        public List<TariffPlanComissionsItemVigp> Acategories { get; set; }
    }

    public class TariffPlanComissionsItemVigp
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public List<TariffPlanComissionsItemDataVigp> Adata { get; set; }
    }
    public class TariffPlanComissionsItemDataVigp
    {
        public int Nid { get; set; }
        public double NdistributionFactor { get; set; }
        public int Nyear { get; set; }
        public double NadvisorRate { get; set; }
        public double NsupervisorRate { get; set; }
        public double NbossRate { get; set; }
        public int Nmonth1 { get; set; }
        public int Nmonth2 { get; set; }
        public int Nmonth3 { get; set; }
        public int Nmonth4 { get; set; }
        public int Nmonth5 { get; set; }
        public int Nmonth6 { get; set; }
        public int Nmonth7 { get; set; }
        public int Nmonth8 { get; set; }
        public int Nmonth9 { get; set; }
        public int Nmonth10 { get; set; }
        public int Nmonth11 { get; set; }
        public int Nmonth12 { get; set; }
        public int Ntype { get; set; }

    }

    public class TariffPlanFoundVigp
    {
        public int Nidinvestmentfund { get; set; }
        public string Description { get; set; }
        public double Scenario1 { get; set; }
        public double Scenario2 { get; set; }
        public double Scenario3 { get; set; }
        public int Ncorefund { get; set; }
        public int State { get; set; }
    }

    public class TariffPlanCategoriesCostsVigp
    {
        public List<CategoriesCostsItemVigp> Acategories { get; set; }
    }

    public class CategoriesCostsItemVigp
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public List<CategoriesCostsItemDataVigp> Adata { get; set; }
    }

    public class CategoriesCostsItemDataVigp
    {
        public int Nid { get; set; }
        public double? Ncost { get; set; }
        public string Sdescription { get; set; }
        public int? Nfrecuency { get; set; }
        public int Ntype { get; set; }
        public int Ncategory { get; set; }
        public string Sstate { get; set; }
        public int Nkey { get; set; } // VIGP-KAFG 27/02/2025
    }

    public class TariffPlanCoversVIGP
    {

        public int nTariffCoverId { get; set; }
        public string sDescription { get; set; }
        public int nCover { get; set; }
        public CoverCapitalVigp OcoverCapital { get; set; }
        public OcoverPropertyVigp OcoverProperty { get; set; }
        public dynamic NcoverRate { get; set; }
        public dynamic NmortalityRate { get; set; }
    }

    public class CoverCapitalVigp
    {
        public double NinvestmenIni { get; set; }
        public double NinvestmenFin { get; set; }
        public double Ncapital { get; set; }
    }
    public class OcoverPropertyVigp
    {
        public int NageMin { get; set; }
        public int NageMax { get; set; }
        public int NagePerm { get; set; }
    }
}
