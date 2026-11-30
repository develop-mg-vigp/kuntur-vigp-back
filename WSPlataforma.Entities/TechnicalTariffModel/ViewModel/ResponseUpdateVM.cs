using System.Collections.Generic;

namespace WSPlataforma.Entities.TechnicalTariffModel.ViewModel
{
    public class ResponseUpdateVM
    {
        public bool state { get; set; }
        public string nroCotizacion { get; set; }
        public string codError { get; set; }
        public string id { get; set; }
        public string branch { get; set; }
        public string stateRequest { get; set; }
        public List<string> errors { get; set; }
    }
}
