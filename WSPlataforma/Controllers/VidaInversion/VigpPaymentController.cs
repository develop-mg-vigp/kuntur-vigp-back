using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Pago (voucher) de la cotización VIGP: bancos y estado del pago total.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs. Comparte la ruta Api/QuotationManager.
    /// Ninguna de estas acciones tenía [EncryptApi] en el legado.
    /// </summary>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpPaymentController : ControllerBase
    {
        private readonly VigpPaymentCORE _paymentCORE;

        public VigpPaymentController(VigpPaymentCORE paymentCORE)
        {
            _paymentCORE = paymentCORE;
        }

        /// <summary>Bancos para registrar el pago de la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_BANCOS_VIGP</remarks>
        [Route("GetBancosVigp")]
        [HttpGet]
        public List<BancosVigpVM> GetBancosVigp()
        {
            return _paymentCORE.GetBancosVigp();
        }

        /// <summary>Estado del pago total y banco registrados para la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_STATUS_PAYMENT_QUOTATION_VIGP</remarks>
        [Route("GetStatusPaymentQuotationVigp")]
        [HttpPost]
        public StatusPaymentQuotationVigpVM GetStatusPaymentQuotationVigp([FromBody] StatusPaymentQuotationVigpBM request)
        {
            return _paymentCORE.GetStatusPaymentQuotationVigp(request);
        }

        /// <summary>Registra el estado del pago total y el banco de la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPDATE_STATUS_TOTAL_PAYMENT</remarks>
        [Route("UpdateStatusTotalPayment")]
        [HttpPost]
        public UpdateStatusTotalPaymentVM UpdateStatusTotalPayment([FromBody] UpdateStatusTotalPaymentBM request)
        {
            return _paymentCORE.UpdateStatusTotalPayment(request);
        }
    }
}
