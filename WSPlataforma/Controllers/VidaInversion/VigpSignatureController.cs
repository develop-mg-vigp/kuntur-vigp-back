using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Firma electrónica de la cotización VIGP (proveedor externo TOC / davicloud).
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs (InsFirmaElectronicaVIGP).
    /// Comparte la ruta Api/QuotationManager; los logs de inicio/fin que el legado hacía aquí pasan a VigpSignatureCORE.
    /// </summary>
    [ApiController]
    [Route("Api/QuotationManager")]
    public class VigpSignatureController : ControllerBase
    {
        private readonly VigpSignatureCORE _signatureCORE;

        public VigpSignatureController(VigpSignatureCORE signatureCORE)
        {
            _signatureCORE = signatureCORE;
        }

        /// <summary>
        /// Envía la cotización a firma electrónica: registra firmantes y el file del cliente en el proveedor e inicia el
        /// proceso (el proveedor envía los correos de firma). P_NCODE 0 = enviada; 1 = error con el detalle en P_SMESSAGE.
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS, SP_SEL_INTERMED_VIGP, SP_UPD_DOCUMENTO_TOC_VIGP,
        /// SP_VALIDAR_LISTO_PARA_EMITIR (y MONITORPKG.INSERT_LOG_SP para el log de pasos).
        /// </remarks>
        [Route("InsFirmaElectronicaVIGP")]
        [HttpPost]
        [EncryptApi]
        [SecurityValidationAttribute]
        public async Task<FirmaElectronicaVIGPVM> InsFirmaElectronicaVIGP([FromBody] FirmaElectronicaVIGPBM data)
        {
            return await _signatureCORE.InsFirmaElectronicaVIGP(data);
        }
    }
}
