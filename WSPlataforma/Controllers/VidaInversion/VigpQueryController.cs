using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Consulta de cotizaciones VIGP: bandeja, combo de estados y cambio de tipo de firma.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs. Comparte la ruta Api/QuotationManager.
    /// </summary>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpQueryController : ControllerBase
    {
        private readonly VigpQueryCORE _queryCORE;

        public VigpQueryController(VigpQueryCORE queryCORE)
        {
            _queryCORE = queryCORE;
        }

        /// <summary>Bandeja de cotizaciones VIGP (filtros de la pantalla + jerarquía del usuario).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_CONSULTA_COTI</remarks>
        [Route("GetQuotationsVIGP")]
        [HttpPost]
        [EncryptApi]
        public GenericResponseVM GetQuotationsVIGP([FromBody] QuotationSearchBM data)
        {
            return _queryCORE.GetQuotationsVIGP(data);
        }

        /// <summary>Estados de cotización filtrados por la clave statusList{certype}{codProduct} (VIGP: 318 y 418).</summary>
        /// <remarks>SP: PKG_PV_COTIZACION.REA_EST_COTIZA. Movido desde el QuotationController compartido (consultaba DBNCVL).</remarks>
        [Route("GetStatusList")]
        [HttpGet]
        public List<StatusVM> GetStatusList([FromQuery] string certype, [FromQuery] string codProduct)
        {
            return _queryCORE.GetStatusList(certype, codProduct);
        }

        /// <summary>Estado actual, preliminar y definitivo de la cotización (query NID_COTIZACION).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_NID_STATE_AND_DEF_STATE</remarks>
        [Route("GetNidStateAndDefState")]
        [HttpGet]
        [EncryptApi]
        public NidStateAndDefStateVM GetNidStateAndDefState([FromQuery(Name = "NID_COTIZACION")] int nidCotizacion)
        {
            return _queryCORE.GetNidStateAndDefState(nidCotizacion);
        }

        /// <summary>Estado actual de la cotización (query NID_COTIZACION).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_NID_STATE_COTIZAC</remarks>
        [Route("GetNidStateCotizac")]
        [HttpGet]
        [EncryptApi]
        public NidStateCotizacVM GetNidStateCotizac([FromQuery(Name = "NID_COTIZACION")] int nidCotizacion)
        {
            return _queryCORE.GetNidStateCotizac(nidCotizacion);
        }

        /// <summary>Registra el cambio de tipo de firma de la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_UPDATE_CAMBIO_FIRMA</remarks>
        [Route("UpdateCambioFirma")]
        [HttpPost]
        public QuotationResponseVM UpdateCambioFirma([FromBody] QuotationCambioFirmaBM request)
        {
            return _queryCORE.UpdateCambioFirma(request);
        }

        /// <summary>Bandeja "Solicitudes de cotización" (cotizaciones definitivas).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_CONSULTA_COTI_DEF</remarks>
        [Route("GetQuotationDefinitiveConsult")]
        [HttpPost]
        [EncryptApi]
        public ResponseQuotationDefinitiveVM GetQuotationDefinitiveConsult([FromBody] QuotationDefinitiveConsultBM data)
        {
            return _queryCORE.GetQuotationDefinitiveConsult(data);
        }

        /// <summary>Estados del file del cliente (combo de "Solicitudes de cotización").</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_STATUS_FILE_CLIENT</remarks>
        [Route("GetFileClientStates")]
        [HttpGet]
        [EncryptApi]
        public List<StatusFileClientVM> GetFileClientStates()
        {
            return _queryCORE.GetFileClientStates();
        }

        /// <summary>Rescate, rescate parcial, DPS y coberturas de la cotización (body: Nid_cotizacion, Nid_proc).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_ADDITIONAL_INFORMATION_POLICY</remarks>
        [Route("GetAdditionalInformationPolicy")]
        [HttpPost]
        [EncryptApi]
        public AdditionalInformationPolicyVM GetAdditionalInformationPolicy([FromBody] AdditionalInformationPolicyBM request)
        {
            return _queryCORE.GetAdditionalInformationPolicy(request);
        }

        /// <summary>Historial de evaluaciones de la cotización (body: NumeroCotizacion).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_HISTORIAL_EVALUACIONES</remarks>
        [Route("GetHistorialEvaluaciones")]
        [HttpPost]
        [EncryptApi]
        public HistorialEvaluacionesVM GetHistorialEvaluaciones([FromBody] HistorialEvaluacionesBM request)
        {
            return _queryCORE.GetHistorialEvaluaciones(request);
        }
    }
}
