using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.OriginDetailModel;
using WSPlataforma.Entities.ProviderModel.BindingModel;
using WSPlataforma.Entities.ProviderModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Detalle de origen de fondos de la cotización VIGP (modal "origen de fondos" del front).
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs
    /// Comparte la ruta Api/QuotationManager con el QuotationController compartido para no tocar el front.
    /// </summary>
    /// <remarks>
    /// Todas las acciones tenían [EncryptApi] en el legado, salvo DeleteOriginDetail (que va sin cifrar, igual que allí).
    /// </remarks>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpOriginDetailController : ControllerBase
    {
        private readonly VigpOriginDetailCORE _originDetailCORE;

        public VigpOriginDetailController(VigpOriginDetailCORE originDetailCORE)
        {
            _originDetailCORE = originDetailCORE;
        }

        /// <summary>Graba la cabecera: sistema privado de pensiones y hasta 4 cuentas de ahorro.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.INS_TBL_PD_ORIGIN_DETAIL_CAB</remarks>
        [Route("InsUpdOriginDetailCab")]
        [HttpPost]
        [EncryptApi]
        public GenericResponseVM InsUpdOriginDetailCab([FromBody] OriginDetailBM data)
        {
            return _originDetailCORE.InsUpdOriginDetailCab(data);
        }

        /// <summary>Cabecera del origen de fondos (body: P_NID_COTIZACION).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_TBL_PD_ORIGIN_DETAIL_CAB</remarks>
        [Route("GetOriginDetailCab")]
        [HttpPost]
        [EncryptApi]
        public List<OriginDetailBM> GetOriginDetailCab([FromBody] OriginDetailBM data)
        {
            return _originDetailCORE.GetOriginDetailCab(data);
        }

        /// <summary>Graba el detalle: porcentaje por cada origen de fondos.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.INS_TBL_PD_ORIGIN_DETAIL_DET</remarks>
        [Route("InsUpdOriginDetailDet")]
        [HttpPost]
        [EncryptApi]
        public GenericResponseVM InsUpdOriginDetailDet([FromBody] OriginDetailBM data)
        {
            return _originDetailCORE.InsUpdOriginDetailDet(data);
        }

        /// <summary>Detalle del origen de fondos (body: P_NID_COTIZACION).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_TBL_PD_ORIGIN_DETAIL_DET</remarks>
        [Route("GetOriginDetailDet")]
        [HttpPost]
        [EncryptApi]
        public List<OriginDetailBM> GetOriginDetailDet([FromBody] OriginDetailBM data)
        {
            return _originDetailCORE.GetOriginDetailDet(data);
        }

        /// <summary>Borra el detalle de origen de fondos de la cotización (body: P_NID_COTIZACION). ErrorCode 0 = OK.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.DELETE_ORIGIN_DETAIL. Sin [EncryptApi], como en el legado.</remarks>
        [Route("DeleteOriginDetail")]
        [HttpPost]
        public GenericResponseVM DeleteOriginDetail([FromBody] OriginDetailBM data)
        {
            return _originDetailCORE.DeleteOriginDetail(data);
        }

        /// <summary>Instituciones financieras del ramo (body: { ramo }).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_INSTITUCIONES_FINANCIERAS</remarks>
        [Route("GetProviderListVIGP")]
        [HttpPost]
        [EncryptApi]
        public ResponseProvider GetProviderListVIGP([FromBody] ProviderBM request)
        {
            return _originDetailCORE.GetProviderListVIGP(request);
        }
    }
}
