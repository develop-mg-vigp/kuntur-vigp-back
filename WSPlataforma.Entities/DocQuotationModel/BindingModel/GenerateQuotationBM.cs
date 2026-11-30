using System.Collections.Generic;
using WSPlataforma.Entities.DocQuotationModel.ViewModel;

namespace WSPlataforma.Entities.DocQuotationModel.BindingModel
{
    public class GenerateQuotationBM
    {
        public dynamic NCOD_CONDICIONADO { get; set; }
        public List<ProcedureQuotationVM> PROCEDURE_LIST { get; set; }
        public dynamic SCONDICIONADO { get; set; }
        public dynamic NORDER { get; set; }
        public dynamic NID_COTIZACION { get; set; }
        public dynamic NMONTO_PLANILLA { get; set; }
        public dynamic SPLANTYPE { get; set; }
        public dynamic NBRANCH { get; set; }
        public dynamic NPRODUCT { get; set; }
        public dynamic SLOGERROR { get; set; }
        public dynamic NSTATE_DOC { get; set; }
    }
}
