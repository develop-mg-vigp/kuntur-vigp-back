using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class DpsToken
    {
        public string key { get; set; }
        public string id { get; set; }
        public bool success { get; set; }
        public string message { get; set; }
        public string idEstado { get; set; }
        public string estado { get; set; }
        public string dps { get; set; } //DatosDPS
        public string numeroDocumento { get; set; }
        public string nombreCliente { get; set; }
        public string algoritmo { get; set; }
        public string porcentajeSimilitud { get; set; }
        public string urlImagen { get; set; }
        public string fechaEvaluacion { get; set; }
        public string tipoValidacion { get; set; }
        public string codigoVerificacion { get; set; }

    }

    public class AnswerDPS
    {
        public List<DatosDPS> answers { get; set; } = new List<DatosDPS>(); // AGF 14042023
        public int privacidad { get; set; }
        public int terminos { get; set; }
    }

    public class DatosDPS
    {
        public string question { get; set; }
        public string type { get; set; }
        public string value { get; set; }
        public string questionFather { get; set; }
        public AnswerDetailInput detail { get; set; }
        public List<DatosDPS> items { get; set; }
    }

    public class AnswerDetailInput
    {
        public string type { get; set; }
        public string value { get; set; }
    }


}
