using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class TrackingBM
    {
        public string QuotationNumber { get; set; } //Número de cotización
        public Int32 LimitPerPage { get; set; } //Limite de registros por página
        public Int32 PageNumber { get; set; }   // número de página actual
        public string BranchNumber { get; set; }
        public Int32 IndicadorReverse { get; set; }
        public string Profile { get; set; }
    }
}
