using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using WSPlataforma.Core;
using WSPlataforma.Entities.ProductModel.BindingModel;
using WSPlataforma.Entities.ProductModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/Product")]
    // config global Cors and Add Atrribute Security for PD
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    [SecurityValidationAttribute]
    // config global Cors and Security for PD
    public class ProductController : ControllerBase
    {
        /// <summary>
        /// Obtiene la lista de productos autorizados o configurados para un usuario específico.
        /// </summary>
        /// <param name="request">Objeto que contiene los datos del usuario para filtrar sus productos asignados.</param>
        /// <returns>Retorna una lista con los productos asociados y autorizados para el usuario.</returns>
        [Route("ProductsByUser")]
        [HttpPost]
        public IActionResult ProductsByUser([FromBody] ProductByUserBM request)
        {
            ProductCore ProductCore = new ProductCore();
            List<ProductUserVM> response = new List<ProductUserVM>();

            try
            {
                response = ProductCore.ProductByUser(request);
            }
            catch (Exception)
            {
                response = new List<ProductUserVM>();
            }

            return Ok(response);
        }

        /// <summary>
        /// Obtiene la información interna y catálogo de EPS (Entidades Prestadoras de Salud) vinculadas al flujo.
        /// </summary>
        /// <param name="request">Objeto que contiene los parámetros de búsqueda del usuario o entorno.</param>
        /// <returns>Retorna la lista de entidades EPS configuradas.</returns>
        [Route("EpsKuntur")]
        [HttpPost]
        public IActionResult EpsKuntur([FromBody] ProductByUserBM request)
        {
            ProductCore ProductCore = new ProductCore();
            List<EpsVM> response = new List<EpsVM>();

            try
            {
                response = ProductCore.EpsKuntur(request);
            }
            catch (Exception)
            {
                response = new List<EpsVM>();
            }

            return Ok(response);
        }

        /// <summary>
        /// Obtiene de forma consolidada la información inicial requerida para el flujo de SCTR según el perfil del usuario.
        /// </summary>
        /// <remarks>
        /// Este endpoint optimiza la carga inicial agrupando en una sola respuesta la lista de productos por usuario, el listado de EPS y el catálogo maestro de productos.
        /// </remarks>
        /// <param name="request">Objeto con los parámetros de usuario y perfil para realizar la consulta agrupada.</param>
        /// <returns>Retorna un objeto maestro (DataSctrVM) con las colecciones necesarias para inicializar las pantallas de SCTR.</returns>
        [Route("DataSctr")]
        [HttpPost]
        public IActionResult DataSctr([FromBody] ProductByUserBM request)
        {
            var response = new DataSctrVM();

            try
            {
                response.productUserList = new ProductCore().ProductByUser(request);
                response.epsList = new ProductCore().EpsKuntur(request);
                response.productList = new SharedCORE().GetProducts(String.Empty, String.Empty, String.Empty);
            }
            catch (Exception ex)
            {
                response.mensaje = ex.ToString();
            }

            return Ok(response);
        }
    }
}