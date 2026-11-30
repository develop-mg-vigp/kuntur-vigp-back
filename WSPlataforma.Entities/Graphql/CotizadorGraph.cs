using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;


namespace WSPlataforma.Entities.Graphql
{
    public class ProposedCommision
    {
        public double value { get; set; }
        public string currency { get; set; }
        public string igvText { get; set; }
    }

    public class MaxRemunerationTop
    {
        public int value { get; set; }
        public string currency { get; set; }
    }

    public class DynamicContractResolver : DefaultJsonTypeInfoResolver
    {
        private readonly HashSet<string> _excludedProperties;

        public DynamicContractResolver(string[] equalToString)
        {
            _excludedProperties = new HashSet<string>(equalToString ?? [], StringComparer.OrdinalIgnoreCase);

            Modifiers.Add(typeInfo =>
            {
                if (typeInfo.Kind != JsonTypeInfoKind.Object) return;

                for (int i = typeInfo.Properties.Count - 1; i >= 0; i--)
                {
                    if (_excludedProperties.Contains(typeInfo.Properties[i].Name))
                    {
                        typeInfo.Properties.RemoveAt(i);
                    }
                }
            });
        }
    }

    public class QuotationTariffGraphql
    {
        public string id { get; set; }
        public int? version { get; set; }
        public string quotationNumber { get; set; }
        public string requestDate { get; set; }
        public string requestId { get; set; }
        public string currency { get; set; }
        public string processType { get; set; }
        public string type { get; set; }
        public string queryChannel { get; set; }
        public Contractor contractor { get; set; }
        public string channel { get; set; }
        public string policyInitDate { get; set; }
        public string policyEndDate { get; set; }
        public int? paymentFrecuency { get; set; }
        public string billingType { get; set; }
        public string policyType { get; set; }
        public string colocationType { get; set; }
        public string renewalType { get; set; } //
        public string creditType { get; set; }  //
        public string capital { get; set; } //
        public string occupation { get; set; } // 
        public string profile { get; set; }
        public int? insuredQuantity { get; set; }
        public string activity { get; set; }
        public string location { get; set; }
        public string module { get; set; }
        public int? hours { get; set; }
        public string scope { get; set; }
        public string workers { get; set; }
        public bool isMine { get; set; }
        public double igvRate { get; set; }
        public double pensionAmount { get; set; }
        public List<CoverageTariff> coverages { get; set; }
        public List<string> assistances { get; set; }
        public List<string> benefits { get; set; }
        public List<string> files { get; set; } = new List<string>();
        public List<string> surcharges { get; set; }
        public List<AdditionalServiceTariff> additionalServices { get; set; }
        public IssuanceTariffInput issuanceTariff { get; set; }
        public List<QuotationSurchargeInput> fixedSurcharges { get; set; }
    }

    public class QuotationSurchargeInput
    {
        public string id { get; set; }
        public double percentage { get; set; }
    }

    public class IssuanceTariffInput
    {
        public string id { get; set; }
        public int? version { get; set; }
        public string billingType { get; set; }
        public string policyType { get; set; }
        public string colocationType { get; set; }
        public string profile { get; set; }

        public string channel { get; set; }
        public string currency { get; set; }
        public string module { get; set; }
    }

    public class QuotationTariffGraphqlDes
    {
        public string quotationNumber { get; set; }
        public string requestDate { get; set; }
        public string requestId { get; set; }
        public string currency { get; set; }
        public string processType { get; set; }
        public string type { get; set; }
        public string queryChannel { get; set; }
        public Contractor contractor { get; set; }
        public string channel { get; set; }
        public string policyInitDate { get; set; }
        public string policyEndDate { get; set; }
        public int? paymentFrecuency { get; set; }
        public int? paymentFrequency { get; set; }
        public string billingType { get; set; }
        public string policyType { get; set; }
        public string colocationType { get; set; }
        public string renewalType { get; set; }
        public string creditType { get; set; }
        public string capital { get; set; }
        public string occupation { get; set; }
        public string profile { get; set; }
        public int? insuredQuantity { get; set; }
        public string activity { get; set; }
        public string location { get; set; }
        public string module { get; set; }
        public string detail { get; set; }
        public int? hours { get; set; }
        public string scope { get; set; }
        public string workers { get; set; }
        public string renewalFrequency { get; set; }
        public string economicActivity { get; set; }
        public List<CoverageTariff> coverages { get; set; } //CoverageTariff! Agregar si permite
        //public List<string> coverages { get; set; }
        public List<string> assistances { get; set; }
        public List<string> benefits { get; set; }
        public List<string> files { get; set; }
        public List<AnswerInput> answers { get; set; }

        public List<string> surcharges { get; set; }

    }

    public class Contractor
    {
        public string code { get; set; }
        public string description { get; set; }
    }

    public class CoverageTariff
    {
        public string id { get; set; }
        public double capital { get; set; }
    }

    public class AdditionalServiceTariff
    {
        public string code { get; set; }
        public int hours { get; set; }
    }

    public class genericTechnicalGraph
    {
        public QuotationGraphql dataCotizacion { get; set; } = new QuotationGraphql();
        public List<insuredGraph> aseguradosList { get; set; } = new List<insuredGraph>();
        public int nbranch { get; set; }
        public int flagMatriz { get; set; }
        public string stransac { get; set; }
        public string url { get; set; }
    }

    public class QuotationGraphql : QuotationTariffGraphql
    {
        public string userCode { get; set; }
        public string userName { get; set; }
        public string retroactivityDate { get; set; }
        public ProposedCommision proposedCommercialRate { get; set; }
        public ProposedCommision proposedCommission { get; set; }
        public ProposedCommision tariffCommercialRate { get; set; }
        public ProposedCommision proposedCommissionTrader { get; set; }
        public ProposedCommision proposedUnitCommercialPremium { get; set; }
        public ProposedCommision tariffUnitCommercialPremium { get; set; }
        public string comments { get; set; }
        public string tariffId { get; set; } // Cotizador VG AP
        public int tariffVersion { get; set; } // Cotizador VG AP
        public string detailId { get; set; } // Cotizador VG AP
        public bool dataFrame { get; set; } // Cotizador VG AP
        public string quotationType { get; set; } // Cotizador VG AP
        public string requestIdLastRenovation { get; set; } // Cotizador VG AP
        public List<FileName> filesNames { get; set; } = new List<FileName>();


    }

    public class FileName
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class CotizadorGraph
    {
        public QuotationGraphql quotation { get; set; }
    }

    public class Location
    {
        public int line { get; set; }
        public int column { get; set; }
        public string sourceName { get; set; }
    }

    public class Error
    {
        public List<string> path { get; set; }
        public string errorType { get; set; }
        public List<Location> locations { get; set; }
        public string code { get; set; }
        public string message { get; set; }
    }

    public class ResponseQuotation
    {
        public int id { get; set; }
        public string type { get; set; }
        public int transaction { get; set; }
    }

    public class ResponseReference
    {
        public string id { get; set; }
        public string url { get; set; }
    }

    public class SearchPremium
    {
        public string quotationNumber { get; set; }
        public string quotationCode { get; set; }
        public string quotationId { get; set; }
        public string responseDate { get; set; }
        public string channel { get; set; }
        public double accidentRate { get; set; }
        public Module module { get; set; }
        public List<CoverageTarif> coverages { get; set; }
        public List<Assistence> assistences { get; set; }
        public List<BenefitTariff> benefits { get; set; }
        public List<Surcharge> surcharges { get; set; }
        public List<AdditionalService> additionalService { get; set; }

        public List<ReadjustmentFactor> readjustmentFactors { get; set; }
        public BrokerCommission brokerCommission { get; set; }
        public CommercialCommission commercialCommission { get; set; }
        public decimal riskRate { get; set; }
        public double commercialRate { get; set; }
        public double reinsuranceRate { get; set; }
        public decimal netRate { get; set; }
        public decimal riskPremium { get; set; }
        public double commercialPremium { get; set; }
        public bool isMin { get; set; }
        public double totalValueWithIgv { get; set; }
        public double totalPremium { get; set; }
        public double unitCommercialPremium { get; set; }
        public double igvUnitValue { get; set; }
        public double unitCommercialPremiumWithIgv { get; set; }
        public double anualCommercialPremium { get; set; }
        public string studentCoverages { get; set; }
        public List<Faults> faults { get; set; }
    }

    public class ReadjustmentFactor
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public double rate { get; set; }
        public double value { get; set; }
    }

    public class Segment
    {
        public string policyType { get; set; }
        public string colocationType { get; set; }
        public string profile { get; set; }
    }

    public class Surcharge
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public double rate { get; set; }
        public double value { get; set; }
        public bool? optional { get; set; }
        public string comment { get; set; }
        public string print { get; set; }
    }

    public class AdditionalService
    {
        public string id { get; set; }
        public bool igv { get; set; }
        public string description { get; set; }
        public bool state { get; set; }
        public double value { get; set; }
    }

    public class SurchargeDes
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public bool? optional { get; set; }
        public Value value { get; set; }
    }

    public class SurchargeTariff
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public bool? optional { get; set; }
        public Value value { get; set; }
        public string status { get; set; }
        public bool igv { get; set; }
        public string comment { get; set; }
        public string print { get; set; }
    }

    public class BenefitTariff
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public ValueGeneric capitalCovered { get; set; }
        public ValueGeneric surcharge { get; set; }
        public List<Coverage> coverages { get; set; }
        public double rate { get; set; }
        public double value { get; set; }
    }

    public class Benefit
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public ValueGeneric capitalCovered { get; set; }
        public List<Coverage> coverages { get; set; }
        public ValueGeneric value { get; set; }
        public string status { get; set; }
        public bool exclusiveStudentRent { get; set; }
        public string studentRentBenefit { get; set; }

    }
    public class BenefitDes
    {
        public string id { get; set; }
        public string code { get; set; }
        public bool? optional { get; set; }
        public string status { get; set; }
        public string description { get; set; }
        public double capitalCovered { get; set; }
        public ValueGeneric surcharge { get; set; }
        public List<Coverage> coverages { get; set; }
        public double rate { get; set; }
        public ValueGeneric value { get; set; }
        public Provider provider { get; set; }
    }
    public class Assistence
    {
        public string id { get; set; }
        public string code { get; set; }
        public Provider provider { get; set; }
        public string description { get; set; }
        public string document { get; set; }
        public int capital { get; set; }
        public double rate { get; set; }
        public double value { get; set; }
    }
    public class ValueGeneric
    {
        public string type { get; set; }
        public double amount { get; set; }
    }
    public class Provider
    {
        public string code { get; set; }
        public string description { get; set; }
    }
    public class Risk
    {
        public string code { get; set; }
        public int status { get; set; }
        public string description { get; set; }
        public string shortDescription { get; set; }
    }
    public class CoverageTarif
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public double capital { get; set; }
        public double rate { get; set; }
        public double value { get; set; }
    }

    public class Coverage
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public double limit { get; set; }
        public int hours { get; set; }
        public bool? required { get; set; }
        public CoverageValue capital { get; set; }
        public double capitalCovered { get; set; }
        public CoverageValue stayAge { get; set; }
        public CoverageValue entryAge { get; set; }
        public List<ItemGeneric> items { get; set; }
        public int lackPeriod { get; set; }
        public double deductible { get; set; }
        public double copayment { get; set; }
        public double maxAccumulation { get; set; }
        public string comment { set; get; }
        public int selectedC { get; set; }
    }
    public class CoverageDes
    {
        public string id { get; set; }
        public string code { get; set; }
        public string type { get; set; }
        public string status { get; set; }
        public string description { get; set; }
        public double limit { get; set; }
        public int hours { get; set; }
        public double capitalCovered { get; set; }
        public bool? required { get; set; }
        public bool? optional { get; set; }
        public CoverageValue capital { get; set; }
        public CoverageValue entryAge { get; set; }
        public CoverageValue stayAge { get; set; }
        public string subject { get; set; }
        public string state { get; set; }
        public CoverageRisk riskRate { get; set; }
        public List<ReinsuranceRate> reinsuranceRates { get; set; }
        public double rate { get; set; }
        public double value { get; set; }
        public List<ItemGeneric> items { get; set; }
        /* INI VIGP */
        public dynamic nCoverRate { get; set; }
        public dynamic nMortalityRate { get; set; }
        /* FIN VIGP */
    }
    public class ReinsuranceRate
    {
        public Reinsurancer reinsurancer { get; set; }
        public double value { get; set; }
        public bool useTable { get; set; }
        public FrequencyTable table { get; set; }
    }

    public class Reinsurancer
    {
        public string Id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
    }

    public class CoverageRisk
    {
        public double value { get; set; }
        public bool useTable { get; set; }
        public FrequencyTable table { get; set; }
    }

    public class FrequencyTable
    {
        public string description { get; set; }
        public List<FrequencyRecord> frequencies { get; set; }
        public List<AgeReadjustmentRecord> readjustments { get; set; }
    }

    public class AgeReadjustmentRecord
    {
        public int start { get; set; }
        public int end { get; set; }
        public double factor { get; set; }
    }

    public class FrequencyRecord
    {
        public int age { get; set; }
        public double maleRate { get; set; }
        public double femaleRate { get; set; }
    }

    public class CoverageValue
    {
        public double min { get; set; }
        public double max { get; set; }
        public double @base { get; set; }
        public string type { get; set; }
        public double perm { get; set; } // VIGP
        public double @base_percent { get; set; }
    }

    public class Deductible
    {
        public string type { get; set; }
        public double value { get; set; }
    }

    public class BrokerCommission
    {
        public double percent { get; set; }
        public Value value { get; set; }
    }

    public class CommercialCommission
    {
        public double percent { get; set; }
        public Value value { get; set; }
    }

    public class Value
    {
        public string type { get; set; }
        public string currency { get; set; }
        public double value { get; set; }
        public double amount { get; set; }
    }

    public class Departments
    {
        public List<ItemGeneric> items { get; set; }
    }

    public class ItemGeneric
    {
        public string id { get; set; }
        public string description { get; set; }
        public double capitalCovered { get; set; }
        public string codeCover { get; set; }
        public string code { get; set; }
    }

    public class Item
    {
        public string _id { get; set; }
        public ItemGeneric policyType { get; set; }
        public ItemGeneric collocationType { get; set; }
        public ItemGeneric profile { get; set; }
        public ItemGeneric billingType { get; set; }
    }

    public class Entities
    {
        public List<Item> items { get; set; }
        public object nextToken { get; set; }
    }

    public class Assistance
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public ValueGeneric value { get; set; }
        public Provider provider { get; set; }
        public string document { get; set; }
        public object status { get; set; }
        public bool igv { get; set; }
    }
    public class AssistanceDes
    {
        public string id { get; set; }
        public string code { get; set; }
        public string status { get; set; }
        public bool? optional { get; set; }
        public string description { get; set; }
        public ValueGeneric value { get; set; }
        public Provider provider { get; set; }
        public string document { get; set; }
    }
    public class Module
    {
        public string id { get; set; }
        public string description { get; set; }
        public string planType { get; set; }
        public List<Benefit> benefits { get; set; }
        public List<Coverage> coverages { get; set; }
        public List<Assistance> assistances { get; set; }
        public List<AdditionalService> additionalServices { get; set; }
    }
    public class ModuleDes
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public List<BenefitDes> benefits { get; set; }
        public List<CoverageDes> coverages { get; set; }
        public List<AssistanceDes> assistances { get; set; }
    }
    public class Definition
    {
        public string _id { get; set; }
        public string code { get; set; }
        public int order { get; set; }
        public string type { get; set; }
        public string description { get; set; }
    }

    public class Range
    {
        public double min { get; set; }
        public double max { get; set; }
        public string type { get; set; }
    }

    public class Rule
    {
        public string id { get; set; }
        public string status { get; set; }
        public Definition definition { get; set; }
        public bool active { get; set; }
        public Range range { get; set; }
        public List<string> values { get; set; }
        public bool? inclusion { get; set; }
        public string condition { get; set; }
        public string value { get; set; }
        public RuleContent content { get; set; }
    }

    public class RuleContent
    {
        public LogicConditionRuleContent logicCondition { get; set; }
        public NumericIntervalRuleContent numericInterval { get; set; }
        public IntervalTableRuleContent intervalTable { get; set; }
        public ConditionalValueRuleContent conditionalValue { get; set; }
        public ConditionalOptionsRuleContent conditionalOptions { get; set; }
        public RestrictedOptionsRuleContent restrictedOptions { get; set; }
        public BlockingAnswerRuleContent blockingAnswer { get; set; }

    }

    public class LogicConditionRuleContent
    {
        public bool active { get; set; }
    }

    public class NumericIntervalRuleContent
    {
        public Range interval { get; set; }
    }

    public class IntervalTableRuleContent
    {
        public Range row { get; set; }
        public Range column { get; set; }
    }

    public class ConditionalValueRuleContent
    {
        public string condition { get; set; }
        public string value { get; set; }
    }

    public class ConditionalOptionsRuleContent
    {
        public string condition { get; set; }
        public List<string> options { get; set; }
    }

    public class RestrictedOptionsRuleContent
    {
        public bool allowed { get; set; }
        public string options { get; set; }
    }

    public class BlockingAnswerRuleContent
    {
        public string id { get; set; }
        public string value { get; set; }
        public string options { get; set; }
        public Range interval { get; set; }

    }

    public class BlockingAnswerDetailRuleContent
    {
        public string value { get; set; }
        public string options { get; set; }
        public Range interval { get; set; }
    }

    public class Entity
    {
        public string _id { get; set; }
        public List<Module> modules { get; set; }
        public List<Rule> rules { get; set; }
    }

    public class Currency
    {
        public string id { get; set; }
        public string code { get; set; }
        public string symbol { get; set; }
        public string description { get; set; }
    }

    public class SegmentTariff
    {
        public List<Module> modules { get; set; }
        public List<Rule> rules { get; set; }
        public List<SurchargeTariff> surcharges { get; set; }
        public List<ExclusionTariff> exclusionLinks { get; set; }
        public Segment_Tariff_Renov policyType { get; set; }
        public Segment_Tariff_Renov collocationType { get; set; }
        public Segment_Tariff_Renov profile { get; set; }
        public Segment_Tariff_Renov billingType { get; set; }

    }
    public class SegmentTariffDes
    {
        public List<ModuleDes> modules { get; set; }
        public List<Rule> rules { get; set; }
        public List<SurchargeTariff> surcharges { get; set; }
        public List<ExclusionTariff> exclusionLinks { get; set; }
        public object questions { get; set; }
        public Quest quests { get; set; }
    }

    public class Segment_Tariff_Renov
    {
        public string id { get; set; }
        public string description { get; set; }
    }

    public class ExclusionTariff
    {
        public string status { get; set; }
        public Exclusion exclusion { get; set; }
    }

    public class Exclusion
    {
        public string _id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public string type { get; set; }
    }

    public class MiniTariffMatrix
    {
        public string id { get; set; }
        public int version { get; set; }
        public string description { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public Currency currency { get; set; }
        public string type { get; set; }
        public string sector { get; set; }
        public string quotationType { get; set; }
        public bool dataFrame { get; set; }
        public SegmentTariff segment { get; set; }
        public bool flagIgv { get; set; } //AVS - COMISION PRIMA PROPUESTAS

        public RenewalConfiguration RenewalConfiguration { get; set; } // Renovacion AP

    }
    public class MiniTariffMatrixDes
    {
        public string id { get; set; }
        public int version { get; set; }
        public string description { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public Currency currency { get; set; }
        public string type { get; set; }
        public string sector { get; set; }
        public SegmentTariffDes segment { get; set; }
    }
    public class GenericResponse
    {
        public string createQuotationRequest { get; set; }
        public ResponseReference newReference { get; set; }
        public SearchPremium searchPremium { get; set; }
        public SearchPremium searchPremiumV2 { get; set; }
        public Departments departments { get; set; }
        public List<ItemGeneric> coverageScopes { get; set; }
        public Entities entities { get; set; }
        public Entity entity { get; set; } // comentar
        public MiniTariffMatrix miniTariffMatrix { get; set; }
        public List<TariffQuery> tariffQuery { get; set; }
        public List<TariffVM> getRate { get; set; } // sctr
        public SuscriptionTariffVM getSuscription { get; set; } // sctr
        public List<GetAllVersionEntity> getAllVersionEntity { get; set; } // sctr
        public string referenceURL { get; set; }
        public string confirmQuote { get; set; }
    }

    public class TariffQuery
    {
        public string id { get; set; }
        public int version { get; set; }
        public string description { get; set; }
        public bool dataFrame { get; set; }
        public string quotationType { get; set; }
    }

    #region JSON RenevalConfiguration
    public class RenewalConfiguration
    {
        public coverages_RenevalConfiguration coverages { get; set; }
        public generic_object_R assistances { get; set; }
        public generic_object_R benefits { get; set; }
        public generic_object_R additionalServices { get; set; }
        public generic_object_R exclusions { get; set; }
        public generic_object_R adjustmentFactors { get; set; }
        public rules_RenevalConfiguration rules { get; set; }
        public surcharges_RenevalConfiguration surcharges { get; set; }
    }

    public class coverages_RenevalConfiguration
    {
        public string global { get; set; }
        public coverages_variables_R variables { get; set; }

    }

    public class coverages_variables_R
    {
        public string Capital { get; set; }
        public string EntryAge { get; set; }
        public string StayAge { get; set; }
        public string coverageType { get; set; }
        public string entryAgeMin { get; set; }
        public string entryAgeMax { get; set; }
        public string entryAgeBase { get; set; }
        public string stayAgeMin { get; set; }
        public string stayAgeMax { get; set; }
        public string stayAgeBase { get; set; }
        public string aggregateLimit { get; set; }
        public string lackPeriod { get; set; }
        public string deductible { get; set; }
        public string copayment { get; set; }
        public string maxAccumulation { get; set; }
        public string activationHours { get; set; }
        public string capitalCoveredPercentage { get; set; }
        public string appliedTo { get; set; }
        public string required { get; set; }
        public string comment { get; set; }
        public string subCoverageHealingExpenses { get; set; }
        public string rate { get; set; }
    }

    public class generic_object_R
    {
        public string global { get; set; }
        public generic_variable_R variables { get; set; }
    }

    public class generic_variable_R
    {
        public string description { get; set; }
        public string value { get; set; }
        public string surcharge { get; set; }
        public string hourCost { get; set; }
        public string document { get; set; }
    }

    public class rules_RenevalConfiguration
    {
        public string global { get; set; }
        public rules_variables_R variables { get; set; }
    }
    public class rules_variables_R
    {
        public string minInsured { get; set; }
        public string maxInsured { get; set; }
        public string minCertificateVariation { get; set; }
        public string maxCertificateVariation { get; set; }
        public string minPremiumPaymentFrequency { get; set; }
        public string minPremiumMovement { get; set; }
        public string riskyActivities { get; set; }
        public string diseases { get; set; }
        public string Insured { get; set; }
        public string CertificateVariation { get; set; }
        public string PensionVariation { get; set; }
    }

    public class surcharges_RenevalConfiguration
    {
        public string global { get; set; }
        public surcharges_variables_R variables { get; set; }
    }

    public class surcharges_variables_R
    {
        public string administrativeExpenses { get; set; }
        public string brokerCommission { get; set; }
        public string marketerCommission { get; set; }
        public string utilities { get; set; }
        public string marketingFund { get; set; }
        public string freeInsurance { get; set; }
        public string topic { get; set; }
        public string keyRight { get; set; }
        public string profitSharing { get; set; }

    }
    #endregion

    public class GenericResponseDes
    {
        public string createQuotationRequest { get; set; }
        public ResponseReference newReference { get; set; }
        public SearchPremium searchPremium { get; set; }
        public Departments departments { get; set; }
        public List<ItemGeneric> coverageScopes { get; set; }
        public Entities entities { get; set; }
        public Entity entity { get; set; } // comentar
        public MiniTariffMatrixDes miniTariffMatrix { get; set; }
        public string referenceURL { get; set; }
    }
    public class ResponseGraph
    {
        public int codError { get; set; }
        public string message { get; set; }
        public GenericResponse data { get; set; }
        public List<Error> errors { get; set; }
    }
    public class ResponseGraphDes
    {
        public int codError { get; set; }
        public string message { get; set; }
        public GenericResponseDes data { get; set; }
        public List<Error> errors { get; set; }
    }

    public class insuredGraph
    {
        public string name { get; set; }
        public string surname1 { get; set; }
        public string surname2 { get; set; }
        public string documentType { get; set; }
        public string documentNumber { get; set; }
        public string birthDate { get; set; }
        public string gender { get; set; }
        public double salary { get; set; }
        public WorkerType workerType { get; set; }
        public string status { get; set; }
        public string countryOfBirth { get; set; }
        //[JsonIgnore]
        public string role { get; set; }
        public string documentType2 { get; set; }
        public string documentNumber2 { get; set; }
        public string relation { get; set; }
        public string entryGrade { get; set; }
    }

    public class WorkerType
    {
        public string code_core { get; set; }
        public string description { get; set; }
    }

    public class SegmentGraph
    {
        public string id { get; set; }
    }

    public class Quest
    {
        public string id { get; set; }
        public string type { get; set; }
        public Question questions { get; set; }
    }

    public class Question
    {
        public string id { get; set; }
        public string order { get; set; }
        public string description { get; set; }
        public string type { get; set; }
        public AnswerBox box { get; set; }
        public Question items { get; set; }
    }

    public class AnswerBox
    {
        public string type { get; set; }
        public string suffix { get; set; }
        public string prefix { get; set; }
        public string header { get; set; }
        public AnswerOption options { get; set; }
        public AnswerBoxDetail detailbox { get; set; }
    }

    public class AnswerOption
    {
        public string id { get; set; }
        public string description { get; set; }
    }

    public class AnswerBoxDetail
    {
        public string type { get; set; }
        public string suffix { get; set; }
        public string prefix { get; set; }
        public string header { get; set; }
        public AnswerOption options { get; set; }
    }

    public class AnswerInput
    {
        public string question { get; set; }
        public string type { get; set; }
        public string value { get; set; }
        public AnswerDetailInput detail { get; set; }
        public List<AnswerInput> items { get; set; }

    }

    public class AnswerDetailInput
    {
        public string type { get; set; }
        public string value { get; set; }
    }

    public class Faults
    {
        public string code { get; set; }
        public string name { get; set; }
        public string description { get; set; }
    }

    public class confirmQuote
    {
        public string status { get; set; }
        public string quoteId { get; set; }
        public List<string> errors { get; set; }
    }

    public class InfoCover
    {
        public string id { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public double capital { get; set; }
        public double rate { get; set; }
        public double value { get; set; }
    }

    public class studentCoverages
    {
        public string documentType { get; set; }
        public string documentNumber { get; set; }
        public List<InfoCover> coverages { get; set; }
    }

    public enum PayFreqTariff
    {
        UNICO = 0,
        MENSUAL = 1,
        TRIMESTRAL = 2,
        SEMESTRAL = 3,
        ANUAL = 4,
    }

    public enum PayFreqPD
    {
        ANUAL = 1,
        SEMESTRAL = 2,
        TRIMESTRAL = 3,
        BIMESTRAL = 4,
        MENSUAL = 5,
        UNICO = 6,
        CUOTAS = 8
    }
    public class requestRateSCTR
    {
        public string activity { get; set; }
        public List<ChannelBM> channel { get; set; }
        public string currency { get; set; }
        public string queryDate { get; set; }
        public int workers { get; set; }
        public string zipCode { get; set; }
        public string riskType { get; set; }
    }

    public class RateResponseGraph
    {
        public int codError { get; set; }
        public string message { get; set; }
        public RateGenericResponse data { get; set; }
        public List<Error> errors { get; set; }
    }

    public class RateGenericResponse
    {
        public List<GetTariffAndCommissionResponseDTO> getRate { get; set; }
    }

    public class GetTariffAndCommissionResponseDTO
    {
        public List<FieldDTO> fields { get; set; }
        public Error errors { get; set; }
    }

    public class FieldDTO
    {
        public string tariffId { get; set; }
        public string tariffVersion { get; set; }
        public string tariffDescription { get; set; }
        public string field { get; set; }
        public string fieldEquivalenceCore { get; set; }
        public string areaGroup { get; set; }
        public string activityGroup { get; set; }
        public List<EnterpriseSizeDTO> enterprise { get; set; }
        public List<ChannelDTO> channels { get; set; }
        public List<DistributionDTO> channelDistributions { get; set; }
        public string discount { get; set; }
        public double activityVariation { get; set; }
        public string commission { get; set; }
    }

    public class EnterpriseSizeDTO
    {
        public string size { get; set; }
        public decimal minimumPremium { get; set; }
        public decimal minimumPremiumEndoso { get; set; }
        public List<ParametersDTO> netRate { get; set; }
        public List<ParametersDTO> riskRate { get; set; }
    }

    public class ParametersDTO
    {
        public string id { get; set; }
        public string description { get; set; }
        public decimal rate { get; set; }
    }

    public class ChannelDTO
    {
        public string roleId { get; set; }
        public string roleDescription { get; set; }
        public string roleType { get; set; }
    }

    public class DistributionDTO
    {
        public string roleId { get; set; }
        public string distribution { get; set; }
    }
}
