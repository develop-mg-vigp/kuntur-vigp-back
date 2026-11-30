using System.Collections.Generic;

namespace WSPlataforma.Entities.MapfreIntegrationModel.BindingModel
{
    public class CotizarBM
    {
        public CabeceraBM cabecera { get; set; } // WS Cotizar / WS ValidarCliente / WS Ajustar Tasa / WS Consultar
        public PolizaBM poliza { get; set; } // WS Cotizar
        public MonedaBM moneda { get; set; } // WS Cotizar
        public ProductoBM producto { get; set; } // WS Cotizar
        public ClienteBM contratante { get; set; } // WS Cotizar
        public ClienteBM cliente { get; set; } // WS ValidarCliente
        public List<RiesgoSCTRBM> riesgoSCTR { get; set; }  // WS Cotizar
        public CotizacionBM cotizacion { get; set; } // WS Ajustar / WS Consultar
        public List<string> listaValidacion { get; set; } // WS ValidarCliente
        public string mcaGuardado { get; set; } // WS Cotizar
    }
}
