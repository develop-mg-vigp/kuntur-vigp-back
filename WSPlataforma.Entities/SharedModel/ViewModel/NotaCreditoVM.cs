using System;

namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class NotaCreditoVM //AVS PRY NC
    {
        public string NC { get; set; }
        public Int64 DOCUMENTO { get; set; }
        public Int64 DOCUMENTO_NC { get; set; }
        public string CONTRATANTE { get; set; }
        public DateTime INI_VIGENCIA { get; set; }
        public DateTime FIN_VIGENCIA { get; set; }
        public string MONEDA { get; set; }
        public double MONTO { get; set; }
        public Int64 NRECEIPT { get; set; }
        public DateTime DISSUEDAT { get; set; }
        public Int64 SEL_AUTOMATICA { get; set; }
        public Int64 TIPO { get; set; }
        public string FORMA_PAGO { get; set; }
        public Int64 MARCADO { get; set; }
        public string DES_PROD { get; set; }
        public string DES_RAMO { get; set; }

    }
}