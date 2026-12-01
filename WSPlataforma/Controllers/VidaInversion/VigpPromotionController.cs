using Microsoft.AspNetCore.Mvc;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Autorización de promociones de la cotización VIGP (VIGP-485; vigp-front: componente add-file).
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs
    /// Comparte la ruta Api/QuotationManager con el QuotationController compartido para no tocar el front.
    /// </summary>
    /// <remarks>Ninguna de las dos acciones tenía [EncryptApi] en el legado.</remarks>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpPromotionController : ControllerBase
    {
        private readonly VigpPromotionCORE _promotionCORE;

        public VigpPromotionController(VigpPromotionCORE promotionCORE)
        {
            _promotionCORE = promotionCORE;
        }

        /// <summary>
        /// Graba la respuesta de autorización de promociones (body: cotizacion, iddocumento, cliente, autoriza, origen).
        /// P_NCODE 0 = OK.
        /// </summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_DOCUMENTO_DET_VIGP</remarks>
        [Route("AcceptPromotions")]
        [HttpPost]
        public GenericResponseVIGPVM AcceptPromotions([FromBody] ObtenerDocumentoDetVIGPBM request)
        {
            return _promotionCORE.AcceptPromotions(request);
        }

        /// <summary>Autorización de promociones vigente y si la cotización ya tiene póliza (query: NidCotizacion).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_CURRENT_PROMOTIONS_VALUE</remarks>
        [Route("GetCurrentPromotionValue")]
        [HttpGet]
        public GetCurrentPromotionValueVM GetCurrentPromotionValue([FromQuery] string NidCotizacion)
        {
            return _promotionCORE.GetCurrentPromotionValue(NidCotizacion);
        }
    }
}
