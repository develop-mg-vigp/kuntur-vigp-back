using Microsoft.AspNetCore.Mvc;
using WSPlataforma.Core;
using WSPlataforma.Entities.CommissionModel.BindingModel;
using WSPlataforma.Entities.MaintenanceModel.BindingModel;
using WSPlataforma.Entities.MaintenanceModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/Maintenance")]
    // config global Cors and Add Atrribute Security for PD
    //[EnableCors("AllowAll")]
    [SecurityValidationAttribute]
    // config global Cors and Security for PD
    public class MaintenanceController : ControllerBase
    {
        private MaintenanceCORE maintenanceCORE = new MaintenanceCORE();

        /// <summary>
        /// Lista las transacciones disponibles asociadas a un producto específico.
        /// </summary>
        /// <param name="data">Objeto que contiene los filtros de búsqueda, incluyendo el ramo y el producto.</param>
        /// <returns>Retorna la lista de transacciones configuradas para el producto indicado.</returns>
        [Route("transactionsByProduct")]
        [HttpPost]
        public IActionResult GetTransactionsByProduct([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.GetTranscactionsByProduct(data.nBranch, data.nProduct));
        }

        /// <summary>
        /// Obtiene los parámetros requeridos para ejecutar una transacción específica.
        /// </summary>
        /// <param name="data">Objeto con los filtros necesarios (ramo, producto, tipo de transacción, perfil, etc.).</param>
        /// <returns>Retorna el listado de parámetros asociados a la transacción.</returns>
        [Route("parametersByTransaction")]
        [HttpPost]
        public IActionResult GetParametersByTransaction([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.GetParametersByTransaction(data.nBranch, data.nProduct, data.nTypeTransac, data.nPerfil, data.nParam, data.nGob));
        }

        /// <summary>
        /// Obtiene los datos maestros o listas de valores para llenar los combo box requeridos en las transacciones.
        /// </summary>
        /// <param name="data">Objeto con los filtros de búsqueda según la transacción y perfil del usuario.</param>
        /// <returns>Retorna los datos de los parámetros tipo combo (listas desplegables).</returns>
        [Route("comboParametersByTransaction")]
        [HttpPost]
        public IActionResult GetComboParametersByTransaction([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.GetComboParametersByTransaction(data.nBranch, data.nProduct, data.nTypeTransac, data.nPerfil));
        }

        /// <summary>
        /// Realiza la inserción o registro de una nueva Remuneración Máxima Asegurable (RMA).
        /// </summary>
        /// <param name="data">Objeto con los datos de la RMA a registrar en el sistema.</param>
        /// <returns>Retorna el estado y resultado de la operación de inserción.</returns>
        [Route("insertRma")]
        [HttpPost]
        public IActionResult InsertRma([FromBody] RmaBM data)
        {
            return Ok(maintenanceCORE.InsertRma(data));
        }

        /// <summary>
        /// Obtiene la configuración de la Remuneración Máxima Asegurable (RMA) activa o histórica.
        /// </summary>
        /// <param name="rma">Objeto con los filtros para la consulta de la RMA.</param>
        /// <returns>Retorna el detalle de la remuneración máxima asegurable encontrada.</returns>
        [Route("getRma")]
        [HttpPost]
        public IActionResult GetRma([FromBody] RmaVM rma)
        {
            return Ok(maintenanceCORE.GetRma(rma));
        }

        /// <summary>
        /// Lista las actividades económicas o laborales configuradas en el sistema.
        /// </summary>
        /// <param name="data">Objeto con los parámetros de búsqueda para filtrar las actividades.</param>
        /// <returns>Retorna el listado de actividades disponibles.</returns>
        [Route("getActivityList")]
        [HttpPost]
        public IActionResult GetActivityList([FromBody] ActivityBM data)
        {
            return Ok(maintenanceCORE.GetActivityList(data));
        }

        /// <summary>
        /// Lista las actividades asociadas específicamente a un movimiento o transacción en particular.
        /// </summary>
        /// <param name="data">Objeto con los parámetros del movimiento a consultar.</param>
        /// <returns>Retorna la lista de actividades ligadas al movimiento.</returns>
        [Route("GetActivityListMovement")]
        [HttpPost]
        public IActionResult GetActivityListMovement([FromBody] ActivityBM data)
        {
            return Ok(maintenanceCORE.GetActivityListMovement(data));
        }

        /// <summary>
        /// Realiza la inserción o registro de nuevas actividades en el sistema.
        /// </summary>
        /// <param name="data">Objeto con los detalles y configuraciones de las actividades a insertar.</param>
        /// <returns>Retorna una respuesta genérica indicando el éxito o fracaso de la operación.</returns>
        [Route("insertActivities")]
        [HttpPost]
        public GenericResponse InsertActivities([FromBody] ActivityParamsBM data)
        {
            return maintenanceCORE.InsertActivities(data);
        }

        /// <summary>
        /// Obtiene la lista de actividades formateada para ser utilizada en controles de tipo combo box.
        /// </summary>
        /// <param name="data">Parámetros de filtrado para listar las actividades.</param>
        /// <returns>Retorna el listado de actividades optimizado para selección en interfaz.</returns>
        [Route("getCombActivities")]
        [HttpPost]
        public IActionResult GetCombActivities([FromBody] ActivityParamsBM data)
        {
            return Ok(maintenanceCORE.GetCombActivities(data));
        }

        /// <summary>
        /// Realiza la inserción o actualización de los detalles específicos de una actividad (asociada a un combo).
        /// </summary>
        /// <param name="data">Objeto con la información detallada de la actividad.</param>
        /// <returns>Retorna un código de estado confirmando la ejecución de la operación.</returns>
        [Route("insertCombActivDet")]
        [HttpPost]
        public IActionResult InsertCombActivityDet([FromBody] ActivityParamsBM data)
        {
            maintenanceCORE.InsertCombActivityDet(data);
            return Ok();
        }

        /// <summary>
        /// Configura e inserta nuevas reglas de retroactividad permitidas para las pólizas o movimientos.
        /// </summary>
        /// <param name="data">Objeto con las configuraciones de días y condiciones de retroactividad.</param>
        /// <returns>Retorna el resultado de la creación de la regla de retroactividad.</returns>
        [Route("insertRetroactivity")]
        [HttpPost]
        public IActionResult InsertRetroactivity([FromBody] RetroactivityBM data)
        {
            return Ok(maintenanceCORE.InsertRetroactivity(data));
        }

        /// <summary>
        /// Obtiene la lista de productos autorizados o asociados a un perfil de usuario determinado.
        /// </summary>
        /// <param name="data">Objeto filtro que contiene el ID o código del perfil a evaluar.</param>
        /// <returns>Retorna los productos vinculados a dicho perfil.</returns>
        [Route("getProfileProduct")]
        [HttpPost]
        public IActionResult getProfileProduct([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.getProfileProduct(data));
        }

        /// <summary>
        /// Obtiene el catálogo de perfiles de usuario configurados en el sistema.
        /// </summary>
        /// <param name="data">Objeto con filtros opcionales para la búsqueda de perfiles.</param>
        /// <returns>Retorna la lista de perfiles disponibles.</returns>
        [Route("getProfiles")]
        [HttpPost]
        public IActionResult GetProfiles([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.GetProfiles(data));
        }

        /// <summary>
        /// Obtiene la configuración interna de días permitidos (ej. límites de vigencia, días retrospectivos, etc.).
        /// </summary>
        /// <returns>Retorna el listado o valores de días configurados globalmente en el sistema.</returns>
        [Route("getConfigDays")]
        [HttpPost]
        public IActionResult GetConfigDays()
        {
            return Ok(maintenanceCORE.GetConfigDays());
        }

        /// <summary>
        /// Obtiene el listado de reglas de retroactividad que se encuentran actualmente configuradas y activas.
        /// </summary>
        /// <param name="data">Objeto con los parámetros de búsqueda para acotar la lista de reglas.</param>
        /// <returns>Retorna la lista paramétrica de reglas de retroactividad.</returns>
        [Route("getRetroactivityList")]
        [HttpPost]
        public IActionResult GetRetroactivityList([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.GetRetroactivityList(data));
        }

        /// <summary>
        /// Obtiene el mensaje o alerta descriptiva asociada a una regla de retroactividad específica.
        /// </summary>
        /// <param name="data">Objeto con el identificador o condiciones de la regla a consultar.</param>
        /// <returns>Retorna el texto o mensaje informativo de la retroactividad para la interfaz.</returns>
        [Route("GetRetroactivityMessage")]
        [HttpPost]
        public IActionResult GetRetroactivityMessage([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.GetRetroactivityMessage(data));
        }

        /// <summary>
        /// Obtiene y valida los niveles de acceso o permisos de un usuario específico para el módulo de mantenimiento.
        /// </summary>
        /// <param name="data">Objeto con los datos del usuario a consultar.</param>
        /// <returns>Retorna la información de los permisos y accesos autorizados para el usuario.</returns>
        [Route("GetUserAccess")]
        [HttpPost]
        public IActionResult GetUserAccess([FromBody] FiltersBM data)
        {
            return Ok(maintenanceCORE.getUserAccess(data));
        }

        /// <summary>
        /// Obtiene el porcentaje configurado aplicable sobre la Remuneración Mínima Vital (RMV).
        /// </summary>
        /// <param name="rmv">Objeto de consulta para el porcentaje de RMV.</param>
        /// <returns>Retorna el valor porcentual vigente aplicado a la RMV.</returns>
        [Route("getRmvPorcentaje")]
        [HttpPost]
        public IActionResult GetRmvPorcentaje([FromBody] PorcentajeRMV rmv)
        {
            return Ok(maintenanceCORE.GetPorcentajeRmv(rmv));
        }

        /// <summary>
        /// Obtiene el catálogo de los diferentes tipos de riesgo configurados (alturas, minería, oficinas, etc.).
        /// </summary>
        /// <param name="riesgo">Objeto de filtro para la búsqueda de tipos de riesgo.</param>
        /// <returns>Retorna el listado de tipos de riesgo disponibles para catalogación.</returns>
        [Route("getTiposRiesgo")]
        [HttpPost]
        public IActionResult GetTiposRiesgo([FromBody] TypeRiskVM riesgo)
        {
            return Ok(maintenanceCORE.GetTypeRiskVM(riesgo));
        }

        /// <summary>
        /// Actualiza la configuración y el valor del porcentaje de la Remuneración Mínima Vital (RMV).
        /// </summary>
        /// <param name="riesgo">Objeto con los nuevos valores y detalles de la RMV a actualizar.</param>
        /// <returns>Retorna el estado y resultado de la modificación en base de datos.</returns>
        [Route("updatePorcentajeRMV")]
        [HttpPost]
        public IActionResult UpdatePorcentajeRMV([FromBody] PorcentajeRMV riesgo)
        {
            return Ok(maintenanceCORE.UpdatePorcentajeRMV(riesgo));
        }

        /// <summary>
        /// Obtiene el historial (log) de todas las modificaciones y cambios realizados al porcentaje de la Remuneración Mínima Vital.
        /// </summary>
        /// <param name="riesgo">Parámetros de búsqueda para filtrar el historial de auditoría.</param>
        /// <returns>Retorna la traza de cambios históricos de la configuración de la RMV.</returns>
        [Route("getHistorialPorcentajeRMV")]
        [HttpPost]
        public IActionResult GetHistorialPorcentajeRMV([FromBody] PorcentajeRMV riesgo)
        {
            return Ok(maintenanceCORE.GetHistorialPorcentajeRMV(riesgo));
        }
    }
}