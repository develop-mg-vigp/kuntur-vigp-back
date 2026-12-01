namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/BancosVigpVM.cs, StatusPaymentQuotationVigpVM.cs y
     * UpdateStatusTotalPaymentVM.cs). Bancos y estado del pago (voucher) de la cotización VIGP.
     * Es contrato del front: no renombrar propiedades.
     */

    /// <summary>Banco del combo de pago (PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_BANCOS_VIGP).</summary>
    public class BancosVigpVM
    {
        public int Id_entidad { get; set; }
        public string Entidad_descript { get; set; }
    }

    /// <summary>Estado de pago de la cotización (PKG_PD_PROCCES_QUOTATION_VIGP.SP_STATUS_PAYMENT_QUOTATION_VIGP).</summary>
    public class StatusPaymentQuotationVigpVM
    {
        /// <summary>
        /// Nulos solo si la consulta falla (el legado los enviaba como null; en NET10 se omiten del JSON y el front
        /// los lee como undefined, que trata igual).
        /// </summary>
        public int? Status_total_payment { get; set; }

        public int? Bank_payment_id { get; set; }
        public int Cod_error { get; set; }
        public string Message_error { get; set; }
    }

    /// <summary>Resultado de UpdateStatusTotalPayment (P_COD_ERR 0 = OK).</summary>
    public class UpdateStatusTotalPaymentVM
    {
        public int P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }
    }
}
