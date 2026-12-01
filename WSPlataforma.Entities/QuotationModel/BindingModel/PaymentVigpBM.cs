using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/BindingModel/StatusPaymentQuotationVigpBM.cs y UpdateStatusTotalPaymentBM.cs).
     * Estado del pago (voucher) de la cotización VIGP. Es contrato del front: no renombrar propiedades.
     */

    /// <summary>Consulta del estado de pago de la cotización (GetStatusPaymentQuotationVigp).</summary>
    public class StatusPaymentQuotationVigpBM
    {
        public Int64 P_NID_COTIZACION { get; set; }
        public string P_NIDPROD { get; set; }
    }

    /// <summary>Actualización del estado de pago total y banco de la cotización (UpdateStatusTotalPayment).</summary>
    public class UpdateStatusTotalPaymentBM
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_NIDPROD { get; set; }
        public int? P_STATUS_TOTAL_PAYMENT { get; set; }
        public int? P_BANK_PAYMENT { get; set; }
    }
}
