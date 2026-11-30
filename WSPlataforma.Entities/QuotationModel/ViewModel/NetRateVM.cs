namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class NetRateVM : otherRateVM
    {
        public string id { get; set; }
        public string nmodulec { get; set; }
        public string description { get; set; }
        public decimal rate { get; set; }
        public decimal premiumMonth { get; set; }
        public decimal premiumMonthAut { get; set; }
    }

    public class PremiumFixVM
    {
        public int codError { get; set; }
        public string desError { get; set; }
        public decimal premium { get; set; }
    }

    public class otherRateVM
    {
        public decimal planilla { get; set; }
        public decimal planProp { get; set; }
        public decimal rateAut { get; set; }
        public decimal rateRisk { get; set; }
        public decimal totalWorkes { get; set; }
        public bool sactive { get; set; }
        public bool valItem { get; set; }
        public int status { get; set; }
        public bool disabled { get; set; }
        public decimal rateDet { get; set; }
        public decimal rateBk { get; set; }
        public int prima_min { get; set; }
    }
}
