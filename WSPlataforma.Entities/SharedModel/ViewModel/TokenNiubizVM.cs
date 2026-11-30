namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class TokenNiubizVM
    {
        public string statusCode { get; set; }
        public string statusDescription { get; set; }
        public DataNiubiz data { get; set; }
        // campos que se añaden manualmente al response
        public string action { get; set; }
        public string timeoutUrl { get; set; }
        public string merchantid { get; set; }
        public string flow { get; set; }
        public string quotationNumber { get; set; }
    }
    public class DataNiubiz
    {
        public Niubiz niubiz { get; set; }
        public string idPayment { get; set; }
        public string success { get; set; }
        public string message { get; set; }
    }
    public class Niubiz
    {
        public string codigoComercio { get; set; }
        public string sessionNiubiz { get; set; }
        public string fechaExpiracion { get; set; }
        public string ip { get; set; }
        public string numeroCompra { get; set; }
        public string clienteProtecta { get; set; }
        public string deviceFingerPrintId { get; set; }
    }

}
