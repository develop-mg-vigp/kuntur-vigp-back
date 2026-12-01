using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Datos complementarios del contratante/asegurado de la cotización VIGP y regrabación de beneficiarios.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs (UpdDataComplementaryVIGP, CleanBeneficiar).
    /// Comparte la ruta Api/QuotationManager con el QuotationController compartido para no tocar el front.
    /// </summary>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpDataComplementaryController : ControllerBase
    {
        private readonly VigpDataComplementaryCORE _dataComplementaryCORE;

        public VigpDataComplementaryController(VigpDataComplementaryCORE dataComplementaryCORE)
        {
            _dataComplementaryCORE = dataComplementaryCORE;
        }

        /// <summary>Actualiza ocupación, FATCA, sujeto obligado, calidad de socio, socios y centro de trabajo (P_NCODE 0 = OK).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_DATOS_COMPLEMENTARIOS_VIGP</remarks>
        [Route("UpdDataComplementaryVIGP")]
        [HttpPost]
        [EncryptApi]
        public ResponseVIGPVM UpdDataComplementaryVIGP([FromBody] DatosComplentariosVIGPBM data)
        {
            return _dataComplementaryCORE.UpdDataComplementaryVIGP(data);
        }

        /// <summary>
        /// Vuelve a grabar los beneficiarios de la cotización. multipart/form-data con el campo "objeto"
        /// (QuotationCabBM en JSON: CodigoProceso, P_NTYPE_PROFILE, P_NUSERCODE, NumeroCotizacion, List_beneficiary).
        /// codError 0 = OK (desError con el detalle).
        /// </summary>
        /// <remarks>
        /// SPs: PKG_PD_VALIDACION_GEN.SP_CLEAN_BENEFICIAR, SP_INSERT_TBL_PD_CARGA_MAS_SCTR,
        /// PKG_PD_VALIDACION_GEN.SP_GEN_BENEFICIARIO, PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_TBL_PD_CLIENT_AGE_STATUS.
        /// En el legado el campo se leía con HttpContext.Current.Request.Params; aquí del form (si no es un form llega
        /// null y, como en el legado, responde HTTP 500).
        /// </remarks>
        [Route("CleanBeneficiar")]
        [HttpPost]
        [EncryptApi]
        public async Task<validaTramaVM> CleanBeneficiar()
        {
            IFormCollection form = Request.HasFormContentType ? await Request.ReadFormAsync() : null;
            string objeto = form != null && form.TryGetValue("objeto", out var value) ? value.ToString() : null;

            return _dataComplementaryCORE.CleanBeneficiar(objeto);
        }
    }
}
