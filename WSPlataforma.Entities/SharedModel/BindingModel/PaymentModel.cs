namespace WSPlataforma.Entities.SharedModel.BindingModel
{
    public class PaymentModel
    {
        public string Amount { get; set; }
        public string Canal { get; set; }
        public string CodigoComercio { get; set; }
        public string Email { get; set; }
        public string ExternalId { get; set; }
        public string Flujo { get; set; }
        public string Nombre { get; set; }
        public string NumeroDocumento { get; set; }
        public string Producto { get; set; }
        public string PuntoVenta { get; set; }
        public string Ramo { get; set; }
        public string TipoDocumento { get; set; }
        public string tipoSolicitud { get; set; }
        public string tipoRiesgo { get; set; }
        public string tipoCuenta { get; set; }
        public string emisionDirecta { get; set; }
        public string token { get; set; }
        public string tipoTransac { get; set; }
        public string clienteDeuda { get; set; }
        public string nroCotizacion { get; set; }
        public string codMoneda { get; set; }
        //valores para V.C.F (Niubiz)
        public string tipocanal { get; set; }
        public string montoCobro { get; set; }
        public string codigoCanal { get; set; }
        public string idUsuario { get; set; }
        public string idRamo { get; set; }
        public string idProducto { get; set; }
        public string idMoneda { get; set; }
        public string idTipoDocumento { get; set; }
        public bool generar { get; set; }
        public string idProceso { get; set; }
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string razonSocial { get; set; }
        public string telefono { get; set; }
        public string validacionNC { get; set; }
    }

    public class NotaCreditoModel
    {
        public double monto { get; set; }
        public string sclient { get; set; }
        public long nreceipt { get; set; }
        public long documento_nc { get; set; }
        public string forma_pago { get; set; }
        public string contratante { get; set; }
        public int moneda { get; set; }
        public int canal { get; set; }
        public int codTipoPago { get; set; }
        public int codUsuario { get; set; }
        public int estado { get; set; }
        public int codTransac { get; set; }
        public string desTransac { get; set; }
        public long ncotizacion { get; set; }
    }

    public class KushkiModel
    {
        public int aplicacion { get; set; }
        public int idRamo { get; set; }
        public int idProducto { get; set; }
        public string codigoCanal { get; set; }
    }
}
