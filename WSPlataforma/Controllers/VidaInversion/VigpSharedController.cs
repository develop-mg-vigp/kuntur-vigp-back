using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Descarga de documentos de la cotización VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/SharedController.cs (DownloadQuotationDocuments).
    /// Comparte la ruta Api/SharedManager con el SharedController compartido (catálogos) para no tocar el front.
    /// </summary>
    [ApiController]
    [Route("Api/SharedManager")]
    public class VigpSharedController : ControllerBase
    {
        private readonly VigpSharedCORE _sharedCORE;

        public VigpSharedController(VigpSharedCORE sharedCORE)
        {
            _sharedCORE = sharedCORE;
        }

        /// <summary>
        /// Devuelve el PDF {FilePath}.pdf de la carpeta {FilePath} de la cotización (application/pdf, attachment).
        /// El nombre de descarga es Cotizacion_{QuotationNumber}.pdf para Cotizacion_vigp_template y {FilePath}.pdf para el resto.
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.VALIDATE_USER_X_PRODUCT_CHANNEL. Sin [EncryptApi], igual que el legado.
        /// Errores como el legado: 400/404 con el mensaje como string JSON, 500 { Message = "Error interno" }.
        /// </remarks>
        [Route("DownloadQuotationDocuments")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult DownloadQuotationDocuments([FromBody] FileDownloadBM request)
        {
            try
            {
                var result = _sharedCORE.DownloadQuotationDocuments(request);

                if (result.StatusCode != StatusCodes.Status200OK)
                {
                    // Request.CreateResponse(status, string) del legado serializaba el mensaje como string JSON.
                    return new JsonResult(result.Message) { StatusCode = result.StatusCode };
                }

                // El legado agregaba este header a mano para que el front lea el nombre del archivo
                // (la política CORS de este repo no expone headers).
                Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");
                return File(result.Content, "application/pdf", result.FileName);
            }
            catch (Exception ex)
            {
                LogControl.save("DownloadQuotationDocuments", ex.ToString(), "3");
                return new JsonResult(new { Message = "Error interno" }) { StatusCode = StatusCodes.Status500InternalServerError };
            }
        }
    }
}
