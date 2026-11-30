using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class SuscriptionTariffVM
    {
        public string id { get; set; }
        public string version { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public List<ItemSuscription> items { get; set; }
    }

    public class ItemSuscription
    {
        public List<Agency> agency { get; set; }
        public List<Commission> commission { get; set; }
        public List<CorrectionDatum> correctionData { get; set; }
        public List<DeclarationType> declarationType { get; set; }
        public List<Delimitation> delimitation { get; set; }
        public List<Derivation> derivation { get; set; }
        public List<PolicyMovement> policyMovement { get; set; }
        public List<PremiumMinMov> premiumMinMov { get; set; }
        public List<Quotation> quotation { get; set; }
        public List<RetroactivityMovement> retroactivityMovement { get; set; }
    }

    public class Agency
    {
        public string agencyChange { get; set; }
        public string condition1 { get; set; }
        public string @operator { get; set; }
        public string condition2 { get; set; }
        public string conditionTimeType { get; set; }
        public string requirement { get; set; }
        public string client { get; set; }
        public bool status { get; set; }
    }
    public class CommercialRate
    {
        public string rateTariff { get; set; }
        public string approvalType { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }

    public class CommercialRateAdjustment
    {
        public string rateLastMov { get; set; }
        public string approvalType { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }

    public class Commission
    {
        public string commissionConfig { get; set; }
        public string @operator { get; set; }
        public string reference { get; set; }
        public string valueCommission { get; set; }
        public string valueCommissionType { get; set; }
        public string approval { get; set; }
        public string client { get; set; }
        public bool status { get; set; }
    }

    public class CorrectionDatum
    {
        public string correction { get; set; }
        public string @operator { get; set; }
        public string conditionData { get; set; }
        public string valueType { get; set; }
        public string approval { get; set; }
        public string client { get; set; }
        public bool status { get; set; }
    }
    public class DeclarationType
    {
        public string declarationTypeTrame { get; set; }
        public string @operator { get; set; }
        public string payrollAmount { get; set; }
        public string approvalTypeDecl { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }

    public class Delimitation
    {
        public string activity { get; set; }
        public string approval { get; set; }
        public string client { get; set; }
        public bool status { get; set; }
    }

    public class Derivation
    {
        public string condition { get; set; }
        public string @operator { get; set; }
        public string value { get; set; }
        public string valueType { get; set; }
        public string quotationType { get; set; }
        public string approvalType { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }
    public class NewCategory
    {
        public string lastApproval { get; set; }
        public string rateTypeLastAppr { get; set; }
        public string newCategory { get; set; }
        public string approvalType { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }

    public class PolicyMovement
    {
        public string movementPolType { get; set; }
        public string date { get; set; }
        public string rangeDays { get; set; }
        public string @operator { get; set; }
        public string payrollAmount { get; set; }
        public string requirementPolMov { get; set; }
        public string excluded { get; set; }
        public string approvalType { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }

    public class PremiumMinMov
    {
        public string movementTypePrem { get; set; }
        public string premiumMin { get; set; }
        public string premiumEnd { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }

    public class Quotation
    {
        public List<CommercialRate> commercialRate { get; set; }
        public List<NewCategory> newCategory { get; set; }
        public List<CommercialRateAdjustment> commercialRateAdjustment { get; set; }
    }

    public class RetroactivityMovement
    {
        public string movementTypeRetr { get; set; }
        public string date { get; set; }
        public string rangeDays { get; set; }
        public string @operator { get; set; }
        public string payrollAmount { get; set; }
        public string requirement { get; set; }
        public string excluded { get; set; }
        public string approvalTypeRetr { get; set; }
        public string clientType { get; set; }
        public bool status { get; set; }
    }

    public class RulesSctr
    {
        public string codProcess { get; set; }
        public string nid_cotizacion { get; set; }
        public string nbranch { get; set; }
        public string nproduct { get; set; }
        public string stype_transac { get; set; }
        public string nrule { get; set; }
        public string sidrule { get; set; }
        public string ncode { get; set; }
        public int norder { get; set; }
        public string stype { get; set; }
        public string sdescript { get; set; }
        public string nrangemin { get; set; }
        public string nrangemax { get; set; }
        public string srangetype { get; set; }
        public string scondition { get; set; }
        public string svalues { get; set; }
        public string ninclusion { get; set; }
        public string nvalidate { get; set; }
        public string dcompdate { get; set; }
        public string dnulldate { get; set; }
        public string soperator { get; set; }
        public string scondition2 { get; set; }
        public string sconditiontype { get; set; }
        public string srequirement { get; set; }
        public string sclienttype { get; set; }
        public string sapproval { get; set; }
        public string squotationtype { get; set; }
    }

    public class GetAllVersionEntity
    {
        public string id { get; set; }
        public string version { get; set; }
        public string updatedAt { get; set; }
        public string entity { get; set; }
        public bool lastVersion { get; set; }
    }
}
