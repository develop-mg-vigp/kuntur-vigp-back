using System.Collections.Generic;

namespace WSPlataforma.Entities.MapfreIntegrationModel.BindingModel
{
    public class DeclararBM
    {
        public string nroMovimientoCarga { get; set; }
        public string tipoMovimiento { get; set; }
        public CabeceraBM cabecera { get; set; }
        public ProductoBM producto { get; set; }
        public PolizaBM poliza { get; set; }
        public ConstanciaBM constancia { get; set; }
        public List<RiesgoSCTRBM> riesgoSCTR { get; set; }
    }
}
