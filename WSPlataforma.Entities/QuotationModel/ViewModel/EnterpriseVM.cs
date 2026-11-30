using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class EnterpriseVM
    {
        public string size { get; set; }
        public decimal minimumPremium { get; set; }
        public decimal minimumPremiumEndoso { get; set; }
        public List<NetRateVM> netRate { get; set; }
        public List<RiskPremiumVM> riskRate { get; set; }
        // Variables Mapfre
        public decimal impPneta { get; set; }
        public decimal impInteres { get; set; }
        public decimal impRecargos { get; set; }
        public decimal impPnetaBoni { get; set; }
        public decimal impPrimaTotal { get; set; }
        public decimal impImptos { get; set; }
        public decimal impBoni { get; set; }
        public decimal impImptosInteres { get; set; }
    }
}