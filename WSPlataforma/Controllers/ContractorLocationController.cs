using Microsoft.AspNetCore.Mvc;
using WSPlataforma.Core;
using WSPlataforma.Entities.BindingModel;
using WSPlataforma.Entities.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/ContractorLocationManager")]
    // config global Cors and Add Atrribute Security for PD
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [SecurityValidationAttribute]
    // config global Cors and Security for PD
    public class ContractorLocationController : ControllerBase
    {
        private ContractorLocationCORE contractorLocationCore = new ContractorLocationCORE();

        /// <summary>
        /// Obtiene la lista paginada de localidades (sucursales/direcciones) asociadas a un contratante.
        /// </summary>
        /// <param name="contractorId">Identificador único del contratante a consultar.</param>
        /// <param name="limitPerPage">Cantidad máxima de registros a mostrar por página.</param>
        /// <param name="pageNumber">Número de página actual para la paginación.</param>
        /// <returns>Retorna un objeto con la lista de localidades y metadatos de paginación.</returns>
        [Route("GetContractorLocationList")]
        [HttpGet]
        public ResponseVM GetContractorLocationList([FromQuery] string contractorId, [FromQuery] int limitPerPage, [FromQuery] int pageNumber)
        {
            return contractorLocationCore.GetContractorLocationList(contractorId, limitPerPage, pageNumber);
        }

        /// <summary>
        /// Actualiza o registra la información de una localidad específica asociada al contratante.
        /// </summary>
        /// <param name="contractorLocation">Objeto que contiene los datos de la localidad (dirección, tipo de locación, ubigeo, etc.) a guardar.</param>
        /// <returns>Retorna el resultado y estado de la operación de actualización.</returns>
        [Route("UpdateContractorLocation")]
        [HttpPost]
        public ResponseVM UpdateContractorLocation([FromBody] ContractorLocationBM contractorLocation)
        {
            return contractorLocationCore.UpdateContractorLocation(contractorLocation);
        }

        /// <summary>
        /// Elimina de forma lógica un contacto asociado al contratante.
        /// </summary>
        /// <param name="contactId">Identificador único del contacto a eliminar.</param>
        /// <param name="userCode">Código del usuario que está ejecutando la acción de eliminación (para auditoría).</param>
        /// <returns>Retorna el estado de la operación de eliminación.</returns>
        [Route("DeleteContact")]
        [HttpGet]
        public ResponseVM DeleteContact([FromQuery] int contactId, [FromQuery] int userCode)
        {
            return contractorLocationCore.DeleteContact(contactId, userCode);
        }

        /// <summary>
        /// Obtiene una sugerencia sobre qué tipo de locación debe crearse a continuación para el contratante, evaluando sus locaciones actuales.
        /// </summary>
        /// <remarks>
        /// Resultados lógicos de la sugerencia: 1 (Error o estado no válido), 2 (Sugerir crear Sucursal), 3 (Sugerir crear Principal).
        /// </remarks>
        /// <param name="contractorId">Identificador único del contratante.</param>
        /// <param name="userCode">Código del usuario que realiza la consulta.</param>
        /// <returns>Retorna un objeto con el ID del tipo de locación sugerida.</returns>
        [Route("GetSuggestedLocationType")]
        [HttpGet]
        public ResponseVM GetSuggestedLocationType([FromQuery] string contractorId, [FromQuery] int userCode) // 1:error , 2: crear sucursal, 3: crear principal
        {
            return contractorLocationCore.GetSuggestedLocationType(contractorId, userCode);
        }
    }
}