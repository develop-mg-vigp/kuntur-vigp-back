using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.ReportModel.BindingModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Envío por correo del PDF de la cotización VIGP al contratante y al asegurado.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/GeneratorPDFController.cs (SendDocument y SendDocumentList).
    /// </summary>
    /// <remarks>
    /// Este repo no tiene GeneratorPDFController; la ruta Api/PDFGenerator solo existe aquí. No se migran ManageGeneration
    /// ni GenerateQuotationDocument (otros productos). Sin [EncryptApi], igual que el legado.
    /// Respuestas HTTP como el legado: 200 con el resultado, 400 { Message } si el SP o la validación fallan y 500 si hay excepción.
    /// </remarks>
    [ApiController]
    [Route("Api/PDFGenerator")]
    [SecurityValidationAttribute]
    public class VigpDocumentSendController : ControllerBase
    {
        // Web API 2 serializaba BadRequest(string) e InternalServerError(ex) como HttpError { "Message": ... };
        // para clientes remotos el detalle de la excepción no se enviaba.
        private const string InternalErrorMessage = "An error has occurred.";

        private readonly VigpDocumentSendCORE _documentSendCORE;

        public VigpDocumentSendController(VigpDocumentSendCORE documentSendCORE)
        {
            _documentSendCORE = documentSendCORE;
        }

        /// <summary>
        /// Envía el PDF de una cotización (P_NTYPE_DOCUMENT_SEND: 1 = cotización, 2 = file del cliente).
        /// 200 si P_ERROR es 0 (enviado) o 3 (la cotización aún se está generando); 400 { Message = P_MESSAGE } en otro caso.
        /// </summary>
        /// <remarks>SP: PKG_PV_SEND_MAIL.SP_GET_QUOTATION_CLIENTS, PKG_PV_SEND_MAIL.SP_GET_ASESOR_SUPERVISOR; servicio EmailServiceUrl; NAS.</remarks>
        [Route("SendDocument")]
        [HttpPost]
        public async Task<IActionResult> SendDocument([FromBody] SendDocumentBM data)
        {
            try
            {
                if (data == null || string.IsNullOrEmpty(data.P_NID_COTIZACION) || !long.TryParse(data.P_NID_COTIZACION, out long quotationId) || quotationId <= 0)
                    return BadRequest(new { Message = "El número de cotización es inválido" });

                var result = await _documentSendCORE.SendDocument(data);
                return result.P_ERROR == 0 || result.P_ERROR == 3 ? Ok(result) : BadRequest(new { Message = result.P_MESSAGE });
            }
            catch (Exception ex)
            {
                LogControl.save("SendDocument", ex.ToString(), "3");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = InternalErrorMessage });
            }
        }

        /// <summary>
        /// Envía el PDF de varias cotizaciones (body { P_LIST_QUOTATION: [SendDocumentBM] }).
        /// Responde siempre 200 con P_ERROR 0 aunque algún envío falle (igual que el legado); 500 si hay excepción.
        /// </summary>
        /// <remarks>
        /// SP: los de SendDocument por cada cotización. El legado conecta a \\Prtsrvnasapp\PRD fijo en el código (se mantiene).
        /// </remarks>
        [Route("SendDocumentList")]
        [HttpPost]
        public async Task<IActionResult> SendDocumentList([FromBody] SendDocumentListBM request)
        {
            try
            {
                return Ok(await _documentSendCORE.SendDocumentList(request));
            }
            catch (Exception ex)
            {
                LogControl.save("SendDocumentList", ex.ToString(), "3");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = InternalErrorMessage });
            }
        }
    }
}
