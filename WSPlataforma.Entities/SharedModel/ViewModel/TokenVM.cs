namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class TokenVM
    {
        public int id { get; set; }
        public bool exito { get; set; }
        public int idProcess { get; set; }
        public int canal { get; set; }
        public int puntoVenta { get; set; }
        public double amount { get; set; }
        public string sessionToken { get; set; }
        public string flujoId { get; set; }
        public string sessionKey { get; set; }
        public string expirationTime { get; set; }
        public string purchaseNumber { get; set; }
        public int flujo { get; set; }
        public int codigoCanal { get; set; }
        public string codigoComercio { get; set; }
        public string ramo { get; set; }
        public string producto { get; set; }
        public object mensaje { get; set; }
        public string externalId { get; set; }
        public int tipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string email { get; set; }
        public string tipoSolicitud { get; set; }
        public bool esCliente { get; set; }

        // campos que se añaden manualmente al response
        public string action { get; set; }
        public string timeoutUrl { get; set; }
        public string merchantid { get; set; }
        public string flow { get; set; }
        public string quotationNumber { get; set; }
    }
}
