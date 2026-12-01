using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Comentarios (derivaciones) de la cotización VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en el DA).
    /// </summary>
    public class VigpCommentCORE
    {
        private readonly VigpCommentDA _commentDA;

        public VigpCommentCORE(VigpCommentDA commentDA)
        {
            _commentDA = commentDA;
        }

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_COMMENT_COTI_VIGP (+ SP_VALIDAR_LISTO_PARA_EMITIR si el estado es 14)</remarks>
        public Task<ResponseVIGPVM> InsCommentsCotiVIGP(QuotationAddStateVIGPBM data) => _commentDA.InsCommentsCotiVIGP(data);

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_SEL_COMMENT_COTI_VIGP</remarks>
        public QuotationStateVIGPVM GetCommentsCotiVIGP(QuotationStateVIGPBM data) => _commentDA.GetCommentsCotiVIGP(data);
    }
}
