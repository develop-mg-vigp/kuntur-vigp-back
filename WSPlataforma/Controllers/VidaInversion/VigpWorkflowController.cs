using Microsoft.AspNetCore.Mvc;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Flujo de estados de la cotización VIGP: acciones por perfil, cambios de estado, tipo y estado de firma y
    /// validación "listo para emitir".
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs. Comparte la ruta Api/QuotationManager.
    /// </summary>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpWorkflowController : ControllerBase
    {
        private readonly VigpWorkflowCORE _workflowCORE;

        public VigpWorkflowController(VigpWorkflowCORE workflowCORE)
        {
            _workflowCORE = workflowCORE;
        }

        /// <summary>Acciones que el perfil puede ejecutar sobre la cotización (botones de la pantalla).</summary>
        /// <remarks>SP: PKG_PD_FSM_VIGP.SP_PD_GET_ACTIONS_VIGP</remarks>
        [Route("GetQuotationActionsVigp")]
        [HttpPost]
        [EncryptApi]
        public QuotationGetActionsVIGPVM GetQuotationActionsVigp([FromBody] QuotationGetActionsVIGPBM data)
        {
            return _workflowCORE.GetQuotationActionsVigp(data);
        }

        /// <summary>Valida una acción para el perfil y devuelve el estado destino. El nombre conserva la errata del legado.</summary>
        /// <remarks>SP: PKG_PD_FSM_VIGP.SP_PD_VALIDATE_ACTION_VIGP</remarks>
        [Route("ValQuoatationActionVigp")]
        [HttpPost]
        [EncryptApi]
        public QuotationValidateActionVIGPVM ValQuoatationActionVigp([FromBody] QuotationValidateActionVIGPBM data)
        {
            return _workflowCORE.ValQuoatationActionVigp(data);
        }

        /// <summary>Cambia el estado de la cotización (al derivar a firmas por cambio de firma borra el file firmado).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_COTI_STATE_VIGP (+ SP_UPD_SIGNATURE_STATUS)</remarks>
        [Route("InsUpdCotiStatesVIGP")]
        [HttpPost]
        [EncryptApi]
        public ResponseVIGPVM InsUpdCotiStatesVIGP([FromBody] QuotationSaveStateVIGPBM data)
        {
            return _workflowCORE.InsUpdCotiStatesVIGP(data);
        }

        /// <summary>Pasa la cotización a definitiva y genera el file del cliente.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_COTI_VIGP_DOC</remarks>
        [Route("InsUpdCotiStatesVIGPDoc")]
        [HttpPost]
        [EncryptApi]
        public ResponseVIGPVM InsUpdCotiStatesVIGPDoc([FromBody] QuotationSaveStateVIGPDOC data)
        {
            return _workflowCORE.InsUpdCotiStatesVIGPDoc(data);
        }

        /// <summary>Valida si la cotización está lista para emitir; si lo está, el SP la marca (estado 34).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDAR_LISTO_PARA_EMITIR (no lleva [EncryptApi] en el legado)</remarks>
        [Route("ValidarListoParaEmitir")]
        [HttpPost]
        public ListoParaEmitirVM ValidarListoParaEmitir([FromBody] ListoParaEmitirBM request)
        {
            return _workflowCORE.ValidarListoParaEmitir(request);
        }

        /// <summary>Graba el tipo de firma de la cotización (1 = manuscrita, 2 = electrónica).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.UPDATE_SIGNATURE_TYPE</remarks>
        [Route("UpdateSignatureType")]
        [HttpPost]
        [EncryptApi]
        public UpdateSignatureTypeVM UpdateSignatureType([FromBody] UpdateSignatureTypeBM request)
        {
            return _workflowCORE.UpdateSignatureType(request);
        }

        /// <summary>Actualiza el estado de la firma manuscrita (en el legado la acción se llama UpdateSignatureStatus).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS</remarks>
        [Route("UpdateHandwrittenStatus")]
        [HttpPost]
        [EncryptApi]
        public SignatureStatusVM UpdateSignatureStatus([FromBody] SignatureStatusBM request)
        {
            return _workflowCORE.UpdateSignatureStatus(request);
        }
    }
}
