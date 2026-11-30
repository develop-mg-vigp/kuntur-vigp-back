using System.Collections.Generic;

namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class PaymentVM
    {
        public bool flagvoucher { get; set; }
        public bool flagcredito { get; set; } //AVS PRY NC
        public bool flagdirecto { get; set; }
        public bool flagcredDirect { get; set; } //AVS PRY NC
        public bool flagvisa { get; set; }
        public bool flagpagoefectivo { get; set; }

        public bool flagpagoefectivocredito { get; set; } //AVS PRY NC

        public bool flagOmitir { get; set; }
        public string urlContinuar { get; set; }
        public string urlVolver { get; set; }
        public TokenVM ObjVisa { get; set; }
        public TokenNiubizVM objNiubiz { get; set; }
        public int cod_error { get; set; }
        public string mensaje { get; set; }

        public List<TipoPagoKushki> tiposPagoKushki { get; set; } = new List<TipoPagoKushki>();
    }

    public class ComercioVM
    {
        public string CodigoComercio { get; set; }
        public string IdMoneda { get; set; }
        public string TipoCanal { get; set; }
        public string IdCategoria { get; set; }
    }

    public class TipoPagoKushki
    {
        public string idTipoPago { get; set; }
        public string tipoPago { get; set; }
    }
    public class PagoDirecto
    {
        public int Flag_Deuda { get; set; } = 0;
        public bool Flag_Directo { get; set; } = false;
    }
}