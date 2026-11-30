using System;

namespace WSPlataforma.Entities.MapfreIntegrationModel.BindingModel
{
    public class PolizaBM
    {
        public string numPoliza { get; set; }
        public string numPolizaEnlace { get; set; }
        public string fecEfecSpto { get; set; }
        public string fecVctoSpto { get; set; }
        public Nullable<int> codAgt { get; set; } // WS Cotizar
        public string mcaPolizaMesAdelantado { get; set; } // WS Emitir
        public int codFormaDeclaracion { get; set; }  // WS Cotizar
        public int codActRiesgo { get; set; } // WS Cotizar
        public string tipoPeriodo { get; set; } // WS Cotizar
        public MonedaBM moneda { get; set; } // WS Cotizar
    }
}
