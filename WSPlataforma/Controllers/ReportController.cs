using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WSPlataforma.Core;
using WSPlataforma.Entities.ReportModel.BindingModel;
using WSPlataforma.Entities.ReportModel.ViewModel;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/ReportKuntur")]
    public class ReportController : ControllerBase
    {
        ReportCORE reportCORE = new ReportCORE();

        /// <summary>
        /// Obtiene la lista de los canales disponibles.
        /// </summary>
        /// <returns>Retorna una lista con los canales configurados para el uso de reportes.</returns>
        [Route("GetChannelTypeAllList")]
        [HttpGet]
        public List<ChannelTypeVM> GetChannelTypeAllList()
        {
            return reportCORE.GetChannelTypeAllList();
        }

        /// <summary>
        /// Obtiene la lista de los tipos de documentos disponibles para el reporte de cotizaciones.
        /// </summary>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) que contiene la lista de tipos de documentos.</returns>
        [Route("documentTypeQuotationReport")]
        [HttpGet]
        public IActionResult DocumentTypeQuotationReport()
        {
            return Ok(reportCORE.DocumentTypeQuotationReport());
        }

        /// <summary>
        /// Obtiene la lista completa de solicitudes o tipos de solicitudes disponibles.
        /// </summary>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con la lista de solicitudes.</returns>
        [Route("GetRequestAllList")]
        [HttpGet]
        public IActionResult GetRequestAllList()
        {
            return Ok(reportCORE.GetRequestAllList());
        }

        /// <summary>
        /// Obtiene la lista de usuarios asociados, filtrada por producto y ramo.
        /// </summary>
        /// <param name="productId">Identificador del producto.</param>
        /// <param name="branch">Identificador del ramo.</param>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con la lista de usuarios encontrados.</returns>
        [Route("getUsersList")]
        [HttpGet]
        public IActionResult ObtenerUsersList(string productId, string branch)
        {
            return Ok(reportCORE.ObtenerUsersList(productId, branch));
        }

        /// <summary>
        /// Obtiene la lista de los estados posibles para los trámites.
        /// </summary>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con los estados de los trámites disponibles.</returns>
        [Route("GetProcedureStatusList")]
        [HttpGet]
        public IActionResult GetProcedureStatusList()
        {
            return Ok(reportCORE.GetProcedureStatusList());
        }

        /// <summary>
        /// Realiza la consulta para obtener los datos del reporte de trámites.
        /// </summary>
        /// <param name="data">Objeto que contiene los filtros de búsqueda ingresados por el usuario para el reporte.</param>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con la lista de trámites que coinciden con los filtros.</returns>
        [Route("listProcedureReport")]
        [HttpPost]
        public IActionResult ObtenerReporteDeTramites(ProcedureReportFiltersBM data)
        {
            return Ok(reportCORE.ObtenerReporteDeTramites(data));
        }

        /// <summary>
        /// Genera y obtiene el archivo Excel correspondiente al reporte de trámites.
        /// </summary>
        /// <param name="data">Objeto que contiene los filtros de búsqueda para generar el reporte.</param>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) que contiene la plantilla Excel generada (usualmente en formato Base64).</returns>
        [Route("procedureReportTemplate")]
        [HttpPost]
        public IActionResult ObtenerPlantillaReporteTramite(ProcedureReportFiltersBM data)
        {
            return Ok(reportCORE.ObtenerPlantillaReporteTramite(data));
        }

        /// <summary>
        /// Obtiene la lista de los estados de pago disponibles.
        /// </summary>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con los estados de pago.</returns>
        [Route("listPayState")]
        [HttpGet]
        public IActionResult ListPayState()
        {
            return Ok(reportCORE.ObtenerEstadosDePago());
        }

        /// <summary>
        /// Obtiene la lista de los estados de factura disponibles.
        /// </summary>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con los estados de factura.</returns>
        [Route("listBillState")]
        [HttpGet]
        public IActionResult ListBillState()
        {
            return Ok(reportCORE.ObtenerEstadosFactura());
        }

        /// <summary>
        /// Realiza la consulta para obtener los datos del reporte de facturas y recibos.
        /// </summary>
        /// <param name="data">Objeto que contiene los filtros de búsqueda ingresados por el usuario para el reporte de facturación.</param>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con la lista de facturas que coinciden con los filtros.</returns>
        [Route("listBillsReceipts")]
        [HttpPost]
        public IActionResult ObtenerReporteDeFecturas(BillReportFiltersBM data)
        {
            return Ok(reportCORE.ObtenerReporteDeFecturas(data));
        }

        /// <summary>
        /// Genera y obtiene el archivo Excel correspondiente al reporte de facturas y recibos.
        /// </summary>
        /// <param name="data">Objeto que contiene los filtros de búsqueda para generar el reporte de facturación.</param>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) que contiene la plantilla Excel generada (usualmente en formato Base64).</returns>
        [Route("billReportTemplate")]
        [HttpPost]
        public IActionResult ObtenerPlantillaReporteFactura(BillReportFiltersBM data)
        {
            return Ok(reportCORE.ObtenerPlantillaReporteFactura(data));
        }

        /// <summary>
        /// Obtiene la lista de cotizaciones para la vista del reporte.
        /// </summary>
        /// <param name="data">Objeto que contiene los filtros de búsqueda ingresados por el usuario.</param>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) con la lista de cotizaciones encontradas.</returns>
        [Route("listQuotationReport")]
        [HttpPost]
        public IActionResult ObtenerReporteDeCotizaciones(QuotationReportFiltersBM data)
        {
            return Ok(reportCORE.ObtenerReporteDeCotizaciones(data));
        }

        /// <summary>
        /// Genera y obtiene el archivo Excel del reporte de cotizaciones.
        /// </summary>
        /// <param name="data">Objeto que contiene los filtros de búsqueda para generar el reporte.</param>
        /// <returns>Retorna un objeto de respuesta HTTP (200 OK) que contiene la plantilla Excel generada (usualmente en formato Base64).</returns>
        [Route("quotationReportTemplate")]
        [HttpPost]
        public IActionResult ObtenerPlantillaReporteCotizacion(QuotationReportFiltersBM data)
        {
            return Ok(reportCORE.ObtenerPlantillaReporteCotizacion(data));
        }
    }
}