using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers.VidaInversion
{
    /// <summary>
    /// Servicios de cliente que usa VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/ClientController.cs
    /// Comparte la ruta Api/ClientManager con el ClientController compartido para no tocar el front
    /// (InvokeServiceExperia sigue en ese controlador).
    /// </summary>
    /// <remarks>
    /// [SecurityValidationAttribute] va por acción, como en el legado: SourceXClient lo tiene y ValidateLegalAge no.
    /// </remarks>
    [ApiController]
    [Route("Api/ClientManager")]
    public class VigpClientController : ControllerBase
    {
        private readonly VigpClientCORE _clientCORE;

        public VigpClientController(VigpClientCORE clientCORE)
        {
            _clientCORE = clientCORE;
        }

        /// <summary>Estado de homologación del cliente (p_NCODE 0 = homologado).</summary>
        /// <remarks>
        /// Llama a {CLIENTE_CM_SERVICE}/{SOURCEXCLIENT_ENDPOINT}{Sclient}; ambas claves salen de SP_REA_PARAM_CONFIG.
        /// </remarks>
        [Route("SourceXClient")]
        [HttpPost]
        [SecurityValidationAttribute]
        public Task<SourceXClientVM> SourceXClient([FromBody] SourceXClientBM data)
        {
            return _clientCORE.SourceXClient(data);
        }

        /// <summary>
        /// Valida si la fecha de nacimiento (query ?birthday=dd/MM/yyyy) corresponde a un mayor de edad.
        /// Siempre 200; los errores van en cod_error = 1 con mensaje.
        /// </summary>
        /// <remarks>Sin SP (cálculo en memoria). Sin [EncryptApi] ni [SecurityValidationAttribute], igual que el legado.</remarks>
        [Route("ValidateLegalAge")]
        [HttpGet]
        public IActionResult ValidateLegalAge([FromQuery] string birthday)
        {
            return Ok(_clientCORE.ValidateLegalAge(birthday));
        }
    }
}
