using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class PremiumFixBM
    {
        public Int64 quotation { get; set; }
        public Int32 codBranch { get; set; }
        public double premium { get; set; }
        public int? codUsuario { get; set; }
        public string codProceso { get; set; } //SCTR-1199
    }
}
