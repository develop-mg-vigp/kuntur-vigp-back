using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class CIPGeneradoResponse
    {
        public CIPResponse cipResponse { get; set; }
        public bool valid { get; set; }
        public bool approve { get; set; }
        public int statusCode { get; set; }  //AVS - INTERCONEXION SABSA
        public string statusDescription { get; set; }  //AVS - INTERCONEXION SABSA
        public Data data { get; set; } //AVS - INTERCONEXION SABSA
        public int P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }


    }
    public class CIPResponse
    {
        public bool exito { get; set; }
        public string mensaje { get; set; }
        public string cipNumero { get; set; }
        public string uri { get; set; }
        public DateTime cipFechaExpiracion { get; set; }
        public Int64 idProcess { get; set; }
    }

    public class Data //AVS - INTERCONEXION SABSA 25/09/2023
    {
        public string id { get; set; }
        public string fechaExpiracion { get; set; }
        public List<Cupon_Multiple> cupones { get; set; }
        public bool success { get; set; }
        public object message { get; set; }
    }

    public class Cupon_Multiple //AVS - INTERCONEXION SABSA 25/09/2023
    {
        public string numero { get; set; }
        public string url { get; set; }
        public int idPayment { get; set; }
    }

    public class CIPGeneradoKushkiResponse
    {
        public bool valid { get; set; }
        public bool approve { get; set; }
        public int statusCode { get; set; }
        public string statusDescription { get; set; }
        public DataKushki data { get; set; }
        public int P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }
    }

    public class DataKushki
    {
        public Int64 id { get; set; }
        public string fechaExpiracion { get; set; }
        public List<Cupon_kushki> cupones { get; set; }
        public bool success { get; set; }
        public object message { get; set; }
    }

    public class Cupon_kushki
    {
        public string url { get; set; }
        public long? idPayment { get; set; }
    }
}
