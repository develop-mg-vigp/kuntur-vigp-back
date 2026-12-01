using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Autorización de promociones de la cotización VIGP (VIGP-485).
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en el DA).
    /// </summary>
    public class VigpPromotionCORE
    {
        private readonly VigpPromotionDA _promotionDA;

        public VigpPromotionCORE(VigpPromotionDA promotionDA)
        {
            _promotionDA = promotionDA;
        }

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_DOCUMENTO_DET_VIGP</remarks>
        public GenericResponseVIGPVM AcceptPromotions(ObtenerDocumentoDetVIGPBM request) => _promotionDA.AcceptPromotions(request);

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_CURRENT_PROMOTIONS_VALUE</remarks>
        public GetCurrentPromotionValueVM GetCurrentPromotionValue(string nidCotizacion) => _promotionDA.GetCurrentPromotionValue(nidCotizacion);
    }
}
