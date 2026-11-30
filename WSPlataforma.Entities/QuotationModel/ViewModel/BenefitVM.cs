using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class BenefitVM
    {
        public int num { get; set; }
        public string codBenefit { get; set; }
        public string desBenefit { get; set; }
        public string sMark { get; set; }
        public string benefit_pri { get; set; }
        public bool exc_beneficio { get; set; }
        public string studentRentBenefit { get; set; } //AVS - RENTAS
    }

    public class SurchargeVM
    {
        public int order { get; set; }
        public string codSurcharge { get; set; }
        public string desSurcharge { get; set; }
        public double value { get; set; }
        public string comment { get; set; }
        public string print { get; set; }
        public string sMark { get; set; }
    }

    public class AdditionalServiceVM
    {
        public int order { get; set; }
        public string codServAdicionales { get; set; }
        public string desServAdicionales { get; set; }
        public double? amount { get; set; }
        public string sMark { get; set; }
    }

    public class ResponseBenefit
    {
        public string codError { get; set; }
        public string message { get; set; }
        public List<BenefitVM> ListBenefits { get; set; } = new List<BenefitVM>();
        public List<SurchargeVM> ListSurcharges { get; set; } = new List<SurchargeVM>();
        public List<AdditionalServiceVM> ListAdditionalService { get; set; } = new List<AdditionalServiceVM>();

    }
}
