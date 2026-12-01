using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Comentarios (derivaciones) de la cotización VIGP: historial de comentarios y alta de un comentario al derivar.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs
    /// Comparte la ruta Api/QuotationManager con el QuotationController compartido para no tocar el front.
    /// </summary>
    /// <remarks>Ambas acciones tenían [EncryptApi] en el legado.</remarks>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpCommentController : ControllerBase
    {
        private readonly VigpCommentCORE _commentCORE;

        public VigpCommentController(VigpCommentCORE commentCORE)
        {
            _commentCORE = commentCORE;
        }

        /// <summary>
        /// Graba el comentario de una derivación (P_NID_COTIZACION, P_NID_STATE_DER, P_SCOMMENT, P_NUSERCODE,
        /// P_NFLAG_COTIZACION, P_FLAG_FILE_CLIENTE). P_NCODE 0 = OK.
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_COMMENT_COTI_VIGP. Si P_NID_STATE_DER = 14 además ejecuta
        /// PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDAR_LISTO_PARA_EMITIR; si es 15 o 17 notifica la evaluación PEP
        /// (clave SendPepEvaluationNotificationVIGP).
        /// </remarks>
        [Route("InsCommentsCotiVIGP")]
        [HttpPost]
        [EncryptApi]
        public Task<ResponseVIGPVM> InsCommentsCotiVIGP([FromBody] QuotationAddStateVIGPBM data)
        {
            return _commentCORE.InsCommentsCotiVIGP(data);
        }

        /// <summary>Comentarios de la cotización (body: P_NID_COTIZACION, P_NID_PROC).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_SEL_COMMENT_COTI_VIGP</remarks>
        [Route("GetCommentsCotiVIGP")]
        [HttpPost]
        [EncryptApi]
        public QuotationStateVIGPVM GetCommentsCotiVIGP([FromBody] QuotationStateVIGPBM data)
        {
            return _commentCORE.GetCommentsCotiVIGP(data);
        }
    }
}
