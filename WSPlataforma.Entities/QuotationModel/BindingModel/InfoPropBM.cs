using System.Collections.Generic;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class InfoPropBM
    {
        public int QuotationNumber { get; set; }
        public double RateProposedEmp { get; set; }
        public double RateProposedObr { get; set; }
        public double RateProposedOar { get; set; } //rq cotizacion nuevo riesgo
        public double UserCode { get; set; }
        public string Message { get; set; }
        public string DateEfect { get; set; }
        public int Recotizar { get; set; }
        public int Retroactividad { get; set; }
        public int FlagCambioFecha { get; set; }
        public List<ProposalQuotationVM> ProposalList { get; set; } = new List<ProposalQuotationVM>();
    }
}
