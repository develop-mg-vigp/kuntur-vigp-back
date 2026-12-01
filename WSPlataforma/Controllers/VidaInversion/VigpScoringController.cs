using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.PerfilamientoModel.BindingModel;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.SharedModel.ViewModel;
using WSPlataforma.Entities.WorksModel.BindingModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Scoring, perfilamiento y datos PEP de la cotización VIGP (declaración por secciones, familiares, parientes y trabajos).
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs
    /// Comparte la ruta Api/QuotationManager con el QuotationController compartido para no tocar el front.
    /// </summary>
    /// <remarks>
    /// [EncryptApi] se mantiene donde el legado lo tenía (GetRelationsPep y GetScoringQualification no lo tenían).
    /// GetScoringOptions ya está en VigpQuotationController.
    /// </remarks>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpScoringController : ControllerBase
    {
        private readonly VigpScoringCORE _scoringCORE;

        public VigpScoringController(VigpScoringCORE scoringCORE)
        {
            _scoringCORE = scoringCORE;
        }

        // ---------------------------------------------------------------- Scoring y perfilamiento

        /// <summary>
        /// Calcula el score de la cotización con el servicio externo (clave CalculateScoreVIGP) y lo graba.
        /// Query: quoteId, typeClient (1 contratante, 2 asegurado).
        /// </summary>
        /// <remarks>SP: SCORINGPKG.SP_UPDATE_QUOTE_SCORE. Ojo: es GET pero escribe en BD (acción InsertQuoteScoring del legado).</remarks>
        [Route("Scoring")]
        [HttpGet]
        [EncryptApi]
        public Task<InsertScoringVm> InsertQuoteScoring([FromQuery] int quoteId, [FromQuery] int typeClient)
        {
            return _scoringCORE.InsertQuoteScoring(quoteId, typeClient);
        }

        /// <summary>Calificación del score (body: P_NID_COTIZACION, P_NTYPE_CLIENT, P_NSCORE).</summary>
        /// <remarks>SP: SCORINGPKG.SP_GET_QUALIFICATION_SCORING</remarks>
        [Route("GetScoringQualification")]
        [HttpPost]
        public GetScoringQualificationVm GetScoringQualification([FromBody] GetScoringQualificationBM data)
        {
            return _scoringCORE.GetScoringQualification(data);
        }

        /// <summary>
        /// Resultado del perfilamiento: respuestas guardadas de la cotización (P_NID_COTIZACION) o descripción del
        /// puntaje P_SCORING (con P_NID_COTIZACION = 0).
        /// </summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_SCORING_PERFILAMIENTO_RESPONSE</remarks>
        [Route("RequestScoring")]
        [HttpPost]
        [EncryptApi]
        public PerfilamientoVM RequestScoring([FromBody] PerfilamientoBM data)
        {
            return _scoringCORE.RequestScoring(data);
        }

        /// <summary>
        /// Graba las respuestas del perfilamiento y recalcula el scoring. multipart/form-data con el campo
        /// "respuestas_perfilamiento" (PerfilamientoBM en JSON). P_COD_ERR 0 = OK.
        /// </summary>
        /// <remarks>
        /// SPs (PKG_PD_PROCCES_QUOTATION_VIGP): DELETE_PERFILAMIENTO_ANSWERS (si P_UPDATE_PERFILAMIENTO),
        /// INS_PERFILAMIENTO_ANSWER, UPD_SCORING_PERFILAMIENTO. En el legado el campo se leía con
        /// HttpContext.Current.Request.Params; aquí del form (si no es un form, llega null y se responde P_COD_ERR 1).
        /// </remarks>
        [Route("InsPerfilamiento")]
        [HttpPost]
        [EncryptApi]
        public async Task<PerfilamientoVM> InsPerfilamiento()
        {
            IFormCollection form = Request.HasFormContentType ? await Request.ReadFormAsync() : null;
            string respuestas = form != null && form.TryGetValue("respuestas_perfilamiento", out var value) ? value.ToString() : null;

            return _scoringCORE.InsPerfilamiento(respuestas);
        }

        // ---------------------------------------------------------------- Declaración PEP

        /// <summary>Graba una sección de la declaración PEP (P_NSECCION).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_DATOS_PEP_DET</remarks>
        [Route("InsUpdDatosPEPVIGP")]
        [HttpPost]
        [EncryptApi]
        public ResponseVIGPVM InsUpdDatosPEPVIGP([FromBody] DatosPEPVIGPBM data)
        {
            return _scoringCORE.InsUpdDatosPEPVIGP(data);
        }

        /// <summary>Declaración PEP guardada y estado de las 6 secciones (P_NID_COTIZACION, P_SCLIENT).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_SEL_DATOS_PEP_STATUS</remarks>
        [Route("SelDatosPEPVIGP")]
        [HttpPost]
        [EncryptApi]
        public SelDatosPepVM SelDatosPEPVIGP([FromBody] SelDatosPepBM data)
        {
            return _scoringCORE.SelDatosPEPVIGP(data);
        }

        /// <summary>Combo de relaciones PEP (body: Nbranch, Nproduct).</summary>
        /// <remarks>
        /// SP: PKG_PD_PROSPECTS.SP_GET_RELATION_PEP. Ruta igual al legado ("GetRelationsPep"); el front llama a
        /// "getRelationsPep" y funciona porque el enrutamiento de ASP.NET Core no distingue mayúsculas.
        /// </remarks>
        [Route("GetRelationsPep")]
        [HttpPost]
        public List<RelationPepVM> GetRelationsPep([FromBody] RelationPepBM request)
        {
            return _scoringCORE.GetRelationsPep(request);
        }

        // ---------------------------------------------------------------- Familiares, parientes y trabajos del PEP

        /// <summary>Familiares PEP del cliente en la cotización (P_NID_COTIZACION, P_SCLIENT).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_DATOS_PEP_FAM</remarks>
        [Route("GetDatosPepFam")]
        [HttpPost]
        [EncryptApi]
        public List<FamOfPepVM> GetDatosPepFam([FromBody] SelDatosPepFamBM data)
        {
            return _scoringCORE.GetDatosPepFam(data);
        }

        /// <summary>Graba la lista de familiares PEP (body: arreglo; el id de cotización se toma del primero).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.POST_FAMILY_PEP</remarks>
        [Route("PostFamily")]
        [HttpPost]
        [EncryptApi]
        public ErrorCodeWorks PostFamily([FromBody] List<FamilyPep> dataArray)
        {
            return _scoringCORE.PostFamily(dataArray);
        }

        /// <summary>Parientes del PEP (P_NID_COTIZACION, P_SCLIENT).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_DATOS_PEP_RELATIVES</remarks>
        [Route("GetDatosPepRelatives")]
        [HttpPost]
        [EncryptApi]
        public List<RelativesOfPepVM> GetDatosPepRelatives([FromBody] SelDatosPepRelativesBM data)
        {
            return _scoringCORE.GetDatosPepRelatives(data);
        }

        /// <summary>Graba la lista de parientes del PEP (body: arreglo).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.POST_RELATIVE_PEP</remarks>
        [Route("PostRelative")]
        [HttpPost]
        [EncryptApi]
        public ErrorCodeWorks PostRelative([FromBody] List<RelativePep> dataArray)
        {
            return _scoringCORE.PostRelative(dataArray);
        }

        /// <summary>Trabajos del PEP (P_NID_COTIZACION, P_SCLIENT).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_DATOS_WORK</remarks>
        [Route("GetDatosWork")]
        [HttpPost]
        [EncryptApi]
        public List<WorkVM> GetDatosWork([FromBody] SelDatosPepBM data)
        {
            return _scoringCORE.GetDatosWork(data);
        }

        /// <summary>Graba la lista de trabajos del PEP (body: arreglo).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.POST_WORKS</remarks>
        [Route("PostWorks")]
        [HttpPost]
        [EncryptApi]
        public ErrorCodeWorks PostWorks([FromBody] List<Work> dataArray)
        {
            return _scoringCORE.PostWorks(dataArray);
        }
    }
}
