using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.Json;
using WSPlataforma.Core;
using WSPlataforma.Entities.AgencyModel.BindingModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util;
using GenericResponseVM = WSPlataforma.Entities.AgencyModel.ViewModel.GenericResponseVM;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/AgencyManager")]
    // config global Cors and Add Atrribute Security for PD
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [SecurityValidationAttribute]
    // config global Cors and Security for PD
    public class AgencyController : ControllerBase
    {
        AgencyCORE AgencyCORE = new AgencyCORE();

        /// <summary>
        /// Encargado de listar los broker agenciados.
        /// </summary>
        /// <param name="dataToSearch">Objeto con los criterios de búsqueda y filtros para la consulta de agenciamientos.</param>
        /// <returns>Retorna un objeto con la lista de brokers encontrados y el estado de la operación.</returns>
        [Route("GetBrokerAgencyList")]
        [HttpPost]
        public GenericResponseVM GetBrokerAgencyList(AgencySearchBM dataToSearch)
        {
            return AgencyCORE.GetBrokerAgencyList(dataToSearch);
        }

        /// <summary>
        /// Encargado de realizar el agenciamiento del contratante al broker.
        /// </summary>
        /// <returns>Retorna un objeto indicando el código de estado y el mensaje de confirmación o error de la operación.</returns>
        [Route("AddAgency")]
        [HttpPost]
        public GenericResponseVM AddAgency()
        {
            try
            {
                IFormFile file = null;

                if (Request.HasFormContentType && Request.Form.Files.Count > 0)
                {
                    file = Request.Form.Files.GetFile("agencyFile");
                }
                string agencyDataString = Request.Form["agencyData"];
                var agencyData = JsonHelper.Deserialize<AgencyBM>(agencyDataString);

                GenericResponseVM resp = AgencyCORE.AddAgency(agencyData, file);

                return resp;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Obtiene la lista actualizada de los brokers.
        /// </summary>
        /// <param name="clientId">Identificador único del cliente a consultar.</param>
        /// <param name="nbranch">Código del ramo asociado a la búsqueda.</param>
        /// <param name="nproduct">Código del producto asociado a la búsqueda.</param>
        /// <param name="limitPerpage">Cantidad máxima de registros a mostrar por página.</param>
        /// <param name="pageNumber">Número de página actual para la paginación.</param>
        /// <returns>Retorna un objeto con la lista paginada de brokers actualizados y el estado de la solicitud.</returns>
        [Route("GetLastBrokerList")]
        [HttpGet]
        public GenericResponseVM GetLastBrokerList(string clientId, string nbranch, string nproduct, int limitPerpage, int pageNumber)
        {
            return AgencyCORE.GetLastBrokerList(clientId, nbranch, nproduct, limitPerpage, pageNumber);
        }
    }
}