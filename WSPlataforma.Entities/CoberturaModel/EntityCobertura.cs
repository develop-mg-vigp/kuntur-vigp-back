using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.CoberturaModel
{
    public class EntityCobertura
    {
        // INI GCAA 18012024
        public int code { get; set; }
        public string mensaje_ok { get; set; }
        public string mensaje_error { get; set; }
        public List<Datum> data { get; set; }

        public class Datum
        {
            public string coverageCode { get; set; }
            public double weight { get; set; }
            public bool isPrincipal { get; set; }
            public string description { get; set; }
        }

        public class ListaCobertura
        {
            public List<string> coverageCodeList { get; set; }
        }
        // FIN GCAA 18012024

        // INI GCAA 23012024
        public class listaDatosConsultaPesos
        {
            public int NBRANCH { get; set; }
            public int NPRODUCT { get; set; }
            public int NMODULEC { get; set; }
            public DateTime DEFFECDATE { get; set; }
            public string SDESCRIPT { get; set; }
        }
        // FIN GCAA 23012024

    }
}
