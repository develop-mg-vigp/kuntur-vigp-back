namespace WSPlataforma.Entities.CobranzasModel
{
    public class GenerateAccountStatusVM
    {
        public dynamic POLIZA { get; set; }

        public dynamic FECHA_INICIO_COMPROBANTE { get; set; }

        public dynamic FECHA_FIN_COMPROBANTE { get; set; }

        public dynamic COMPROBANTE { get; set; }

        public dynamic FECHA_EMISION_COMPROBANTE { get; set; }

        public dynamic FECHA_VENCIMIENTO_COMPROBANTE { get; set; }

        public dynamic MONEDA { get; set; }

        public dynamic MONTO_NETO { get; set; }

        public dynamic MONTO_IGV { get; set; }

        public dynamic MONTO_TOTAL { get; set; }

    }
}
