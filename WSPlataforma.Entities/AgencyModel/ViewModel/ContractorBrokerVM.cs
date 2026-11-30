using System;

namespace WSPlataforma.Entities.AgencyModel.ViewModel
{
    public class ContractorBrokerVM
    {
        public string BrokerDocumentTypeId { get; set; }
        public string BrokerDocumentTypeName { get; set; }
        public string BrokerDocumentNumber { get; set; }
        public string BrokerFullName { get; set; }
        public string ProductName { get; set; }
        public string ProductId { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
