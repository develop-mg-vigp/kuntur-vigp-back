using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Documentos de la cotización VIGP en el NAS: lectura, carga, eliminación, regeneración y rutas de documentos PEP.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs
    /// Comparte la ruta Api/QuotationManager con el QuotationController compartido para no tocar el front.
    /// </summary>
    /// <remarks>
    /// [EncryptApi] se mantiene donde el legado lo tenía (ReadDocumentsVIGP, SaveDocumentsVIGP, GetRoutesDocsPep).
    /// No se migra DownloadDocumentsVIGP: está comentado en el legado (VIGP-885) y en el front; la descarga va por otra ruta.
    /// </remarks>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpDocumentController : ControllerBase
    {
        private readonly VigpDocumentCORE _documentCORE;

        public VigpDocumentController(VigpDocumentCORE documentCORE)
        {
            _documentCORE = documentCORE;
        }

        /// <summary>Lista los documentos de la cotización (body: P_NID_COTIZACION).</summary>
        /// <remarks>Sin SP: lee carpetas de {pathRutaDocumentosVIGP}{P_NID_COTIZACION}\ según documentsListVIGP/documentsNumbVIGP.</remarks>
        [Route("ReadDocumentsVIGP")]
        [HttpPost]
        [EncryptApi]
        public ResponseDocumentsVIGPVM ReadDocumentsVIGP([FromBody] DocumentsVIGPBM data)
        {
            return _documentCORE.ReadDocumentsVIGP(data);
        }

        /// <summary>
        /// Carga un documento. multipart/form-data con el campo "objeto" (DocumentsVIGPBM en JSON) y el archivo
        /// (el front lo envía en "dataFile"; se toman todos los archivos del form, como el legado).
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS (si P_FLAG != 2). Valida el adjunto con
        /// SaveDocumentsVIGPPolicy (SIZE_IMG / SIZE_DOC / UPLOAD_RATE_LIMIT_* del esquema VIGP).
        /// </remarks>
        [Route("SaveDocumentsVIGP")]
        [HttpPost]
        [EncryptApi]
        public async Task<ResponseVIGPVM> SaveDocumentsVIGP()
        {
            // Si no es un form, en el legado los campos llegaban null; aquí igual (sin lanzar por el content-type).
            IFormCollection form = Request.HasFormContentType ? await Request.ReadFormAsync() : null;

            var request = new VigpSaveDocumentsRequest
            {
                Objeto = form != null && form.TryGetValue("objeto", out var objeto) ? objeto.ToString() : null,
                // Paridad: el legado recorría las claves de Request.Files y tomaba Request.Files[clave] (el primer archivo con
                // ese nombre). Con un archivo por campo, como envía el front, es la lista de archivos tal cual.
                Files = form?.Files.Select(f => form.Files.GetFile(f.Name)).ToList() ?? new List<IFormFile>(),
                ClientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                AuthenticatedUser = User?.Identity != null && User.Identity.IsAuthenticated ? User.Identity.Name : null
            };

            return _documentCORE.SaveDocumentsVIGP(request);
        }

        /// <summary>Elimina un documento (body: P_NID_COTIZACION, P_DESCRI, P_NAME, P_FLAG, P_OPCION).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS (solo al borrar file_del_cliente_firmado con P_OPCION 1/2).</remarks>
        [Route("DeleteDocumentsVIGP")]
        [HttpPost]
        public ResponseVIGPVM DeleteDocumentsVIGP([FromBody] DocumentsVIGPBM data)
        {
            return _documentCORE.DeleteDocumentsVIGP(data);
        }

        /// <summary>Deja pendiente la regeneración de documentos y, con P_APPLY_DELETE 1, borra sus carpetas. Devuelve 0 OK / 1 error.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_REGEN_DOCUMENTOS_VIGP</remarks>
        [Route("ReGenDocumentsVIGP")]
        [HttpPost]
        public int ReGenDocumentsVIGP([FromBody] DatosReGenDocumentosVIGP data)
        {
            return _documentCORE.ReGenDocumentsVIGP(data);
        }

        /// <summary>Rutas de los documentos PEP de la cotización (query: Nid_Cotizacion).</summary>
        /// <remarks>Sin SP: conecta al NAS (\\Prtsrvnasapp\PRD) y lee {pathRutaDocumentosVIGP}{Nid_Cotizacion}\{documento}\.</remarks>
        [Route("GetRoutesDocsPep")]
        [HttpGet]
        [EncryptApi]
        public ResponseDocumentsVIGPVM GetRoutesDocsPep([FromQuery(Name = "Nid_Cotizacion")] string Nid_Cotizacion)
        {
            return _documentCORE.GetRoutesDocsPep(Nid_Cotizacion);
        }
    }
}
