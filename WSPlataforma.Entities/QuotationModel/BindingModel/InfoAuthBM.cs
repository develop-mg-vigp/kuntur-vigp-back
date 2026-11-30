using System.Collections.Generic;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class InfoAuthBM
    {
        public int QuotationNumber { get; set; }
        public double RateAuthorizedEmp { get; set; }
        public double RateAuthorizedObr { get; set; }
        public double RateAuthorizedOar { get; set; }//cotizacion
        public double AuthorizedCommission { get; set; }
        public double RateProposedEmp { get; set; }
        public double RateProposedObr { get; set; }
        public double RateProposedOar { get; set; }//cotizacion
        public double ProposedCommission { get; set; }
        public List<ProposalQuotationVM> ProposalList { get; set; } = new List<ProposalQuotationVM>();
        public List<AuthorizedQuotationVM> AuthorizedList { get; set; } = new List<AuthorizedQuotationVM>();
    }
}