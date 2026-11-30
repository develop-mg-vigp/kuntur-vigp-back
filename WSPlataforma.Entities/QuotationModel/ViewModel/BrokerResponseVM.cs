using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class BrokerResponseVM
    {
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public List<BrokerItemVM> listBroker { get; set; }
    }
}
