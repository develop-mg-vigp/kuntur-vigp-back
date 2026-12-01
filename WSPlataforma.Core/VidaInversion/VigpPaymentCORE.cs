using System.Collections.Generic;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Pago (voucher) de la cotización VIGP: bancos y estado del pago total.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en el DA).
    /// </summary>
    public class VigpPaymentCORE
    {
        private readonly VigpPaymentDA _paymentDA;

        public VigpPaymentCORE(VigpPaymentDA paymentDA)
        {
            _paymentDA = paymentDA;
        }

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_BANCOS_VIGP</remarks>
        public List<BancosVigpVM> GetBancosVigp() => _paymentDA.GetBancosVigp();

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_STATUS_PAYMENT_QUOTATION_VIGP</remarks>
        public StatusPaymentQuotationVigpVM GetStatusPaymentQuotationVigp(StatusPaymentQuotationVigpBM request) => _paymentDA.GetStatusPaymentQuotationVigp(request);

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPDATE_STATUS_TOTAL_PAYMENT</remarks>
        public UpdateStatusTotalPaymentVM UpdateStatusTotalPayment(UpdateStatusTotalPaymentBM request) => _paymentDA.UpdateStatusTotalPayment(request);
    }
}
