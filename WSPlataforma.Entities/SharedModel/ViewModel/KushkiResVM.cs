using System.Collections.Generic;

namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class KushkiResVM
    {
        public int statusCode { get; set; }
        public string statusDescription { get; set; }
        public Data data { get; set; }
        public bool success { get; set; }
        public string message { get; set; }
    }

    public class Data
    {
        public List<TipoPago> tiposPago { get; set; }
    }

    public class TipoPago
    {
        public string idTipoPago { get; set; }
        public string tipoPago { get; set; }
    }
}
