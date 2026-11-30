using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class SalidaInfoAuthBaseVM
    {
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
        public List<CategoryQuotationVM> CategoryList { get; set; } = new List<CategoryQuotationVM>();
        public List<CommisionQuotationVM> CommissionList { get; set; } = new List<CommisionQuotationVM>();
        public List<CalculateQuotationVM> CalculateList { get; set; } = new List<CalculateQuotationVM>();
        public List<CalculateDetaillQuotationVM> CalculateDetailList { get; set; } = new List<CalculateDetaillQuotationVM>();
        public List<ProposalQuotationVM> ProposalList { get; set; } = new List<ProposalQuotationVM>();
        public List<ProposalDetailQuotationVM> ProposalDetailList { get; set; } = new List<ProposalDetailQuotationVM>();
        public List<AuthorizedQuotationVM> AuthorizedList { get; set; } = new List<AuthorizedQuotationVM>();
        public List<AuthorizedDetailQuotationVM> AuthorizedDetailList { get; set; } = new List<AuthorizedDetailQuotationVM>();
    }
}
