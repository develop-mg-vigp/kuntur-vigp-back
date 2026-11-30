using System;

namespace WSPlataforma.Entities.AgencyModel.ViewModel
{
    public class BrokerAgencyVM
    {
        public string BrokerId { get; set; }
        public string ChannelTypeId { get; set; }
        public string BrokerDocumentTypeName { get; set; }
        public string BrokerDocumentTypeId { get; set; }
        public string BrokerDocumentNumber { get; set; }
        public string BrokerFullName { get; set; }

        public string ContractorDocumentTypeName { get; set; }
        public string ContractorDocumentTypeId { get; set; }
        public string ContractorDocumentNumber { get; set; }
        public string ContractorFullName { get; set; }

        public DateTime? AgencyStartDate { get; set; }
        public DateTime? AgencyEndDate { get; set; }

        public string ProductId { get; set; }
        public string ProductName { get; set; }

        public string FilePath { get; set; }
    }
}
