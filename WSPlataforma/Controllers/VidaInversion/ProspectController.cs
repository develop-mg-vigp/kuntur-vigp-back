using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.IntermediaryModel.ViewModel;
using WSPlataforma.Entities.ProspectModel.BindingModel;
using WSPlataforma.Entities.ProspectModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Prospectos de Vida Inversión (VIGP).
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/ProspectController.cs
    /// Las rutas se mantienen iguales al legado para no tocar el front.
    /// Los endpoints de cumplimiento (Idecon, World Check, Reg. Negativo, PEP) van en ComplianceController (fase 2).
    /// </summary>
    [ApiController]
    [Route("Api/ProspectsManager")]
    [SecurityValidationAttribute]
    public class ProspectController : ControllerBase
    {
        private readonly ProspectCORE _prospectCORE;

        public ProspectController(ProspectCORE prospectCORE)
        {
            _prospectCORE = prospectCORE;
        }

        // ---------------------------------------------------------------- Bandeja

        /// <summary>Lista los prospectos según filtros y perfil del usuario.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.REA_PROSPECTS</remarks>
        [Route("GetAllProspect")]
        [HttpPost]
        public List<ListProspectVM> GetAllProspect([FromBody] ProspectClientBM data)
        {
            return _prospectCORE.GetAllProspect(data);
        }

        /// <summary>Prospecto por id.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SEARCH_PROSPECT</remarks>
        [Route("GetProspectById")]
        [HttpPost]
        public ListProspectVM GetProspectById([FromBody] ProspectClientBM data)
        {
            return _prospectCORE.GetProspectById(data);
        }

        /// <summary>Prospecto asociado a una cotización.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SEARCH_PROSPECT_QUOTATION</remarks>
        [Route("SearchProspectQuotation")]
        [HttpPost]
        public ListProspectVM SearchProspectQuotation([FromBody] ProspectClientBM data)
        {
            return _prospectCORE.SearchProspectQuotation(data);
        }

        // ---------------------------------------------------------------- Jerarquía comercial

        /// <summary>Asesores (combo de la bandeja).</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_OBTENER_DATOS_ASESOR_COMERCIAL. Body: P_NFILTER, P_NIDUSERA.</remarks>
        [Route("GetAsesorVIGP")]
        [HttpPost]
        public List<IntermediaryVM> GetAsesorVIGP([FromBody] ProspectClientBM data)
        {
            return _prospectCORE.GetAsesorVIGP(data);
        }

        /// <summary>Supervisores (combo de la bandeja).</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_OBTENER_DATOS_SUPERVISOR. Body: P_NFILTER, P_NIDUSERA.</remarks>
        [Route("GetSupervisorVIGP")]
        [HttpPost]
        public List<IntermediaryVM> GetSupervisorVIGP([FromBody] ProspectClientBM data)
        {
            return _prospectCORE.GetSupervisorVIGP(data);
        }

        /// <summary>Jefes de ventas (combo de la bandeja).</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_OBTENER_DATOS_JEFE_VENTAS. Body: P_NFILTER, P_NIDUSERA.</remarks>
        [Route("GetJefe")]
        [HttpPost]
        public List<IntermediaryVM> GetJefeVIGP([FromBody] ProspectClientBM data)
        {
            return _prospectCORE.GetJefeVIGP(data);
        }

        // ---------------------------------------------------------------- Alta y consulta

        /// <summary>Registra el prospecto (1 fila: contratante; 2 filas: contratante + asegurado).</summary>
        /// <remarks>
        /// SP: PKG_PD_PROSPECTS.SP_INSERT_PROSPECT_VIGP. Si hay alertas, envía el correo de registro negativo
        /// (PKG_PV_SEND_MAIL.GET_DATA_NOTIFICACION_RN + API de correo).
        /// </remarks>
        [Route("InsertProspect")]
        [HttpPost]
        public Task<ResponseVM> InsertProspect([FromBody] List<ProspectClientBM> data)
        {
            return _prospectCORE.InsertProspect(data);
        }

        /// <summary>Busca el documento como prospecto existente y su estado de cumplimiento.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_CONSULT_PROSPECT_VIGP</remarks>
        [Route("ConsultProspect")]
        [HttpPost]
        public ConsultProspectVM ConsultProspect([FromBody] ConsultProspectBM data)
        {
            return _prospectCORE.ConsultProspect(data);
        }

        /// <summary>Datos complementarios del cliente.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_CONSULT_DATA_COMPLEMENTARY_VIGP</remarks>
        [Route("ConsultDataComplementary")]
        [HttpPost]
        public ConsultDataComplementaryVM ConsultDataComplementary([FromBody] ConsultDataComplementaryBM data)
        {
            return _prospectCORE.ConsultDataComplementary(data);
        }

        /// <summary>Valida si el documento ya pertenece a otro intermediario.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_VALIDATE_INTERMED_PROSPECT</remarks>
        [Route("ValidateClientProspect")]
        [HttpPost]
        public ResponseVM ValidateClientProspect([FromBody] ProspectClientBM data)
        {
            return _prospectCORE.ValidateClientProspect(data);
        }

        /// <summary>Aprueba o rechaza el registro negativo del prospecto.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_APPROVE_NEGATIVE_RECORD</remarks>
        [Route("ApproveNegativeRecord")]
        [HttpPost]
        public ResponseVM ApproveNegativeRecord([FromBody] ApproveRegNegBM data)
        {
            return _prospectCORE.ApproveNegativeRecord(data);
        }

        // ---------------------------------------------------------------- Dirección, feriados e intermediarios

        /// <summary>Graba la dirección del cliente.</summary>
        /// <remarks>SP: PKG_BDU_CLIENTE.SP_INS_DIRECCION (paquete compartido)</remarks>
        [Route("SaveDirection")]
        [HttpPost]
        public ResponseVM SaveDirection([FromBody] ProspectClientAddressBM data)
        {
            return _prospectCORE.SaveDirection(data);
        }

        /// <summary>Feriados del mes en curso.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_GET_HOLIDAYS_BETWEEN_CURRENT_MONTH</remarks>
        [Route("GetHolidaysBetweenCurrentMonth")]
        [HttpGet]
        public List<string> GetHolidaysBetweenCurrentMonth()
        {
            return _prospectCORE.GetHolidaysBetweenCurrentMonth();
        }

        /// <summary>Otros intermediarios para reasignar un prospecto.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_CONSULT_INTERMED_OTHERS</remarks>
        [Route("GetIntermeds")]
        [HttpPost]
        public IntermedsVM GetIntermeds([FromBody] IntermedsBM data)
        {
            return _prospectCORE.GetIntermeds(data);
        }

        /// <summary>Reasigna el prospecto a otro intermediario.</summary>
        /// <remarks>SP: PKG_PD_PROSPECTS.SP_REASIGN_INTERMED</remarks>
        [Route("ReasignarIntermediario")]
        [HttpPost]
        public ResponseVM ReasignarIntermediario([FromBody] ReasignBM data)
        {
            return _prospectCORE.ReasignarIntermediario(data);
        }
    }
}
