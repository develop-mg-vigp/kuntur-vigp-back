using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.ProspectModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util.Attributes;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Núcleo de cotización VIGP: fondos, planes, fechas, cotizaciones vigentes/no vigentes y anulación.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/QuotationController.cs
    /// Comparte la ruta Api/QuotationManager con el QuotationController compartido para no tocar el front.
    /// </summary>
    /// <remarks>
    /// [EncryptApi] se mantiene donde el legado lo tenía. Solo cifra si Environment != "DEV" (appsettings.json);
    /// vigp-front aún no tiene el interceptor que descifra, así que en QA/PROD hay que agregarlo antes de usar estos endpoints.
    /// No se migran SavingTime (comentado en el legado) ni GetQuotationFunds (ninguna vista lo llama).
    /// GenerateQuotation y ChangeInsuredPd (fase 3b) usan VigpGenerateQuotationCORE.
    /// </remarks>
    [ApiController]
    [Route("Api/QuotationManager")]
    [SecurityValidationAttribute]
    public class VigpQuotationController : ControllerBase
    {
        private readonly VigpQuotationCORE _quotationCORE;
        private readonly VigpGenerateQuotationCORE _generateQuotationCORE;

        public VigpQuotationController(VigpQuotationCORE quotationCORE, VigpGenerateQuotationCORE generateQuotationCORE)
        {
            _quotationCORE = quotationCORE;
            _generateQuotationCORE = generateQuotationCORE;
        }

        // ---------------------------------------------------------------- Generación de cotización

        /// <summary>
        /// Genera la cotización VIGP. multipart/form-data con los campos "objeto", "objDes", "objFund", "origenPepContractor",
        /// "origenPepInsured", "searchScoring", "perfilamientoData" (JSON en texto) y adjuntos opcionales.
        /// </summary>
        /// <remarks>
        /// Origen: QuotationController.GenerateQuotation del legado (sin [EncryptApi], igual que allí). El form se lee aquí y
        /// se pasa al CORE como valores simples. Un campo ausente llega como null (como Request.Params.Get en el legado).
        /// </remarks>
        [Route("GenerateQuotation")]
        [HttpPost]
        public async Task<QuotationResponseVM> GenerateQuotation()
        {
            // Si no es un form, en el legado los campos llegaban null; aquí igual (sin lanzar por el content-type).
            IFormCollection form = Request.HasFormContentType ? await Request.ReadFormAsync() : null;

            var request = new VigpGenerateQuotationRequest
            {
                Objeto = GetFormValue(form, "objeto"),
                ObjDes = GetFormValue(form, "objDes"),
                ObjFund = GetFormValue(form, "objFund"),
                OrigenPepContractor = GetFormValue(form, "origenPepContractor"),
                OrigenPepInsured = GetFormValue(form, "origenPepInsured"),
                SearchScoring = GetFormValue(form, "searchScoring"),
                PerfilamientoData = GetFormValue(form, "perfilamientoData"),
                Files = form?.Files.ToList() ?? new List<IFormFile>()
            };

            return await _generateQuotationCORE.GenerateQuotation(request);
        }

        /// <summary>Cambia el asegurado de la trama de la cotización (body JSON validaTramaVM).</summary>
        /// <remarks>SPs: PKG_PD_VALIDACION_GEN.SP_DELETE_INSURED, SP_INSERT_TBL_PD_CARGA_MAS_SCTR_TRAMA, PKG_PD_VALIDACION_GEN.SP_INS_CARGA_MAS_SCTR_ESPECIAL</remarks>
        [Route("ChangeInsuredPd")]
        [HttpPost]
        [EncryptApi]
        public SalidaErrorBaseVM ChangeInsuredPd([FromBody] validaTramaVM request)
        {
            return _generateQuotationCORE.ChangeInsuredPd(request);
        }

        private static string GetFormValue(IFormCollection form, string key)
        {
            return form != null && form.TryGetValue(key, out var value) ? value.ToString() : null;
        }

        // ---------------------------------------------------------------- Catálogos y tarifario

        /// <summary>Fondos de inversión.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_LIST_INVESTMENT_FUNDS</remarks>
        [Route("InvestmentFunds")]
        [HttpGet]
        public List<InvestmentFundsVM> InvestmentFunds()
        {
            return _quotationCORE.InvestmentFunds();
        }

        /// <summary>Planes del tarifario VIGP (servicio externo, clave planesTarifarioVIGP).</summary>
        [Route("GetListaPlanes")]
        [HttpPost]
        [EncryptApi]
        public Task<TariffPlanListVM> GetListaPlanes([FromBody] TariffPlanListBM data)
        {
            return _quotationCORE.GetListaPlanes(data);
        }

        // ---------------------------------------------------------------- Cotizaciones del cliente

        /// <summary>Cotizaciones vigentes del cliente (P_SCLIENT).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_CURRENT_QUOTATIONS_VIGP</remarks>
        [Route("GetCotizacionesVigentesVIGP")]
        [HttpPost]
        [EncryptApi]
        public List<QuotationVM> GetCotizacionesVigentesVIGP([FromBody] ProspectClientBM data)
        {
            return _quotationCORE.GetCotizacionesVigentesVIGP(data);
        }

        /// <summary>Cotizaciones no vigentes (anuladas) del cliente (P_SCLIENT).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_CANCEL_QUOTATIONS_VIGP</remarks>
        [Route("GetCotizacionesNoVigentesVIGP")]
        [HttpPost]
        [EncryptApi]
        public List<QuotationVM> GetCotizacionesNoVigentesVIGP([FromBody] ProspectClientBM data)
        {
            return _quotationCORE.GetCotizacionesNoVigentesVIGP(data);
        }

        /// <summary>Anula la cotización (QuotationNumber).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_CANCEL_QUOTATIO_VIGP</remarks>
        [Route("CancelQuote")]
        [HttpPost]
        public QuotationResponseVM CancelQuote([FromBody] QuotationVM data)
        {
            return _quotationCORE.CancelQuote(data);
        }

        /// <summary>Datos de la cotización preliminar (P_QUOTATIONNUMBER), con beneficiarios.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_INFO_COTIZACION_PRE. Antes en el QuotationController compartido.</remarks>
        [Route("GetCotizacionPre")]
        [HttpPost]
        [EncryptApi]
        public QuotationVM GetCotizacionPre([FromBody] QuotationCabBM data)
        {
            return _quotationCORE.GetCotizacionPre(data);
        }

        /// <summary>Relaciones del beneficiario con el asegurado (combo).</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_GET_RELATION_BENEFECIARIES</remarks>
        [Route("GetRelationBenefeciaries")]
        [HttpGet]
        [EncryptApi]
        public List<RelationBenefeciariesVM> GetRelationBenefeciaries()
        {
            return _quotationCORE.GetRelationBenefeciaries();
        }

        /// <summary>Opciones del cuestionario de perfilamiento (scoring).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_SCORING_OPTIONS</remarks>
        [Route("GetScoringOptions")]
        [HttpGet]
        [EncryptApi]
        public List<PefilamietoItemVM> GetScoringOptions()
        {
            return _quotationCORE.GetScoringOptions();
        }

        /// <summary>1 si la validación de calidad de datos está activa para el ramo (body: NBRANCH).</summary>
        /// <remarks>SP: PKG_PD_TRAMA_CTL_PD.VAL_DATA_QUALITY</remarks>
        [Route("GetIsActiveDataQuality")]
        [HttpPost]
        public int GetIsActiveDataQuality([FromBody] DataQualityBM data)
        {
            return _quotationCORE.GetIsActiveDataQuality(data);
        }

        // ---------------------------------------------------------------- Fechas

        /// <summary>Fin de vigencia de la póliza vigente del cliente (P_SCLIENT). Devuelve texto.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_OBTENER_FECHA_FIN_VIGENCIA_POLIZA</remarks>
        [Route("GetFechaFinVigenciaPoliza")]
        [HttpPost]
        [EncryptApi]
        public string GetFechaFinVigenciaPoliza([FromBody] QuotationCabBM data)
        {
            return _quotationCORE.GetFechaFinVigenciaPoliza(data);
        }

        /// <summary>Indica si la fecha (dd/MM/yyyy) cae en los últimos días del mes.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDATE_LASTS_DAYS_MONTHS</remarks>
        [Route("ValidateLastsDaysMonths")]
        [HttpGet]
        public ValidateLastsDaysMonthsVM ValidateLastsDaysMonths([FromQuery(Name = "val_date")] string valDate)
        {
            return _quotationCORE.ValidateLastsDaysMonths(valDate);
        }

        /// <summary>Fin de vigencia calculado para la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.GET_EXPIR_DATE_POL</remarks>
        [Route("GetExpirDate")]
        [HttpPost]
        [EncryptApi]
        public ExpirDateVM GetExpirDate([FromBody] ExpirDateBM data)
        {
            return _quotationCORE.GetExpirDate(data);
        }

        /// <summary>Valida la fecha de abono del fondo.</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDAR_FECHA_ABONO</remarks>
        [Route("ValidateFundDate")]
        [HttpPost]
        [EncryptApi]
        public ValidateFundDateVM ValidateFundDate([FromBody] ValidateFundDateBM data)
        {
            return _quotationCORE.ValidateFundDate(data);
        }

        /// <summary>Valida y graba la fecha de abono de la cotización (NumeroCotizacion, P_DDATE_FUND dd/MM/yyyy).</summary>
        /// <remarks>SPs: SP_VALIDAR_FECHA_ABONO + UPD_DATE_FUND_QUOTATION (PKG_PD_PROCCES_QUOTATION_VIGP)</remarks>
        [Route("UpdDateFundQuotation")]
        [HttpPost]
        public QuotationResponseVM UpdDateFundQuotation([FromBody] QuotationCabBM data)
        {
            return _quotationCORE.UpdDateFundQuotation(data);
        }
    }
}
