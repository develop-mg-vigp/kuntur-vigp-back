using Microsoft.AspNetCore.Mvc;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Cumplimiento de Vida Inversión (VIGP): guarda y consulta los resultados de Idecon, Registro Negativo
    /// y World Check por cliente, y el origen PEP por cotización.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/ProspectController.cs
    /// Comparte la ruta Api/ProspectsManager con ProspectController para no tocar el front.
    /// </summary>
    /// <remarks>
    /// UpdateIdecon (SP_UPDATE_IDECON) no se migra: el front lo declara en su servicio pero ninguna vista lo llama.
    /// </remarks>
    [ApiController]
    [Route("Api/ProspectsManager")]
    [SecurityValidationAttribute]
    public class ComplianceController : ControllerBase
    {
        private readonly ComplianceCORE _complianceCORE;

        public ComplianceController(ComplianceCORE complianceCORE)
        {
            _complianceCORE = complianceCORE;
        }

        // ---------------------------------------------------------------- Idecon

        /// <summary>Último resultado de Idecon guardado para el cliente.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VIGP_CONS_IDECON</remarks>
        [Route("ConsultaIdecon")]
        [HttpPost]
        public ConsultaIdeconVM ConsultaIdecon([FromBody] ConsultaIdeconBM data)
        {
            return _complianceCORE.ConsultaIdecon(data);
        }

        /// <summary>Guarda el resultado de Idecon del cliente.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VIGP_INSUPD_IDECON</remarks>
        [Route("InsUpdIdecon")]
        [HttpPost]
        public ResponseVM InsUpdIdecon([FromBody] InsUpdIdeconBM data)
        {
            return _complianceCORE.InsUpdIdecon(data);
        }

        // ---------------------------------------------------------------- World Check

        /// <summary>Último resultado de World Check guardado para el cliente.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VIGP_CONS_WORLDCHECK</remarks>
        [Route("ConsultaWorldCheck")]
        [HttpPost]
        public ConsultaWorldCheckVM ConsultaWorldCheck([FromBody] ConsultaWorldCheckBM data)
        {
            return _complianceCORE.ConsultaWorldCheck(data);
        }

        /// <summary>Guarda el resultado de World Check del cliente.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VIGP_INSUPD_WORLDCHECK</remarks>
        [Route("InsUpdWorldCheck")]
        [HttpPost]
        public ResponseVM InsUpdWorldCheck([FromBody] InsUpdWorldCheckBM data)
        {
            return _complianceCORE.InsUpdWorldCheck(data);
        }

        // ---------------------------------------------------------------- Registro Negativo

        /// <summary>Último resultado de Registro Negativo guardado para el cliente.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VIGP_CONS_RN</remarks>
        [Route("ConsultaRegistroNegativo")]
        [HttpPost]
        public ConsultaRNVM ConsultaRegistroNegativo([FromBody] ConsultaRegistroNegativoBM data)
        {
            return _complianceCORE.ConsultaRegistroNegativo(data);
        }

        /// <summary>Guarda el resultado de Registro Negativo del cliente.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VIGP_INSUPD_RN</remarks>
        [Route("InsUpdRegistroNegativo")]
        [HttpPost]
        public ResponseVM InsUpdRegistroNegativo([FromBody] InsUpdRegistroNegativoBM data)
        {
            return _complianceCORE.InsUpdRegistroNegativo(data);
        }

        // ---------------------------------------------------------------- Origen PEP

        /// <summary>Origen PEP guardado para el cliente en la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VIGP_CONS_ORIGIN_PEP</remarks>
        [Route("ConsultaOriginPep")]
        [HttpPost]
        public ConsultaOriginPepVM ConsultaOriginPep([FromBody] ConsultaOriginPepBM data)
        {
            return _complianceCORE.ConsultaOriginPep(data);
        }

        /// <summary>Guarda el origen PEP del cliente en la cotización.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.INS_DATA_COTIZACION_ORIGEN_PEP</remarks>
        [Route("InsUpdQOPep")]
        [HttpPost]
        public ResponseVM InsUpdQOPep([FromBody] InsUpdQOPep data)
        {
            return _complianceCORE.InsUpdQOPep(data);
        }
    }
}
