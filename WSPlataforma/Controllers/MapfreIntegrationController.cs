using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using WSPlataforma.Core;
using WSPlataforma.Entities.MapfreIntegrationModel.BindingModel;
using WSPlataforma.Entities.MapfreIntegrationModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/MapfreIntegration")]
    // config global Cors and Add Atrribute Security for PD
    //[EnableCors("AllowAll")]
    [SecurityValidationAttribute]
    // config global Cors and Security for PD
    public class MapfreIntegrationController : ControllerBase
    {
        private MapfreIntegrationCORE mapfreCore = new MapfreIntegrationCORE();

        /// <summary>
        /// Obtiene la información de equivalencias de códigos o catálogos entre el sistema interno y Mapfre.
        /// </summary>
        /// <remarks>
        /// Valida que el código de origen (Protecta) proporcionado no sea nulo o vacío antes de realizar la consulta de equivalencia en la base de datos o servicio correspondiente.
        /// </remarks>
        /// <param name="data">Objeto que contiene los datos de la equivalencia a buscar, incluyendo el código interno a homologar.</param>
        /// <returns>Retorna un objeto con los valores equivalentes correspondientes mapeados para la integración con Mapfre.</returns>
        [Route("EquivalenciaMapfre")]
        [HttpPost]
        public async Task<EquivalenteVM> EquivalenciaMapfre([FromBody] EquivalenteBM data)
        {
            var response = new EquivalenteVM();

            if (!String.IsNullOrEmpty(data.codProtecta) && data.codProtecta != "null")
            {
                response = await mapfreCore.EquivalenciaMapfre(data);
            }

            return response;
        }
    }
}