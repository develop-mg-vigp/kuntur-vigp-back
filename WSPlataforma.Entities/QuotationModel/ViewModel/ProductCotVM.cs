using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class ProductCotVM
    {
        public string id { get; set; }
        public string tariff { get; set; }
        public string field { get; set; }
        public string fieldEquivalenceCore { get; set; }
        public string branch { get; set; }
        public string areaGroup { get; set; }
        public string activityGroup { get; set; }
        public List<EnterpriseVM> enterprise { get; set; }
        public List<ChannelVM> channels { get; set; }
        public List<ChannelDistributionVM> channelDistributions { get; set; }
        public string discount { get; set; }
        public string cotizacion { get; set; }
        public double activityVariation { get; set; }
        public string commission { get; set; }
    }
}
