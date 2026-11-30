using Microsoft.AspNetCore.Mvc;
using WSPlataforma.Core;
using WSPlataforma.Entities.CobranzasModel;
using WSPlataforma.Others.FiltersAttribute;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/Cobranzas")]
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    public class CobranzasController : ControllerBase
    {
        /// <summary>
        /// Inserta políticas de crédito en las tablas internas.
        /// </summary>
        /// <param name="entitie">Estructura con los datos de la política de crédito a insertar.</param>
        /// <returns>Retorna el resultado de la operación de inserción.</returns>
        [Route("InsertCreditPolicies")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult InsertCreditPolicies(EntityPolicyCreditBM entitie)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.InsertCreditPolicies(entitie);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene y lista los tipos de riesgos (Riesgo Alto, Bajo, Medio).
        /// </summary>
        /// <returns>Retorna una lista con los tipos de riesgos disponibles.</returns>
        [Route("GetTypeRisk")]
        [HttpGet]
        [SecurityValidationAttribute]
        public IActionResult GetTypeRisk()
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.GetTypeRisk();
            return Ok(response);
        }

        /// <summary>
        /// Obtiene y lista los tipos de restricciones (Restricción de Pago, Restricción de Cobro).
        /// </summary>
        /// <returns>Retorna una lista con los tipos de restricciones disponibles.</returns>
        [Route("GetTypeRestric")]
        [HttpGet]
        [SecurityValidationAttribute]
        public IActionResult GetTypeRestric()
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.GetTypeRestric();
            return Ok(response);
        }

        /// <summary>
        /// Obtiene y lista los tipos de políticas crediticias (Política de Cobro, Política de Pago).
        /// </summary>
        /// <param name="param">Parámetros de filtro para la búsqueda de políticas crediticias.</param>
        /// <returns>Retorna una lista con las políticas crediticias encontradas.</returns>
        [Route("GetCreditPoliciesList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult GetCreditPoliciesList(ParamsCreditPoliciesBM param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.getCreditPoliciesList(param);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene el estado actual del cliente.
        /// </summary>
        /// <param name="param">Parámetros de búsqueda para identificar al cliente y su estado.</param>
        /// <returns>Retorna la información del estado del cliente.</returns>
        [Route("getStatusClientList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult GetStatusClientList(ParamsPaymentClientStatus param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.getStatusClientList(param);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la información general del cliente.
        /// </summary>
        /// <param name="param">Parámetros de búsqueda para identificar al cliente.</param>
        /// <returns>Retorna los datos generales del cliente consultado.</returns>
        [Route("getClientInfoList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult GetClientInfoList(ParamsPaymentClientInfo param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.getClientInfoList(param);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la información de los privilegios asignados al cliente.
        /// </summary>
        /// <param name="param">Parámetros de búsqueda para consultar los privilegios del cliente.</param>
        /// <returns>Retorna una lista con los privilegios del cliente.</returns>
        [Route("GetClientPrivilegiosList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult GetClientPrivilegiosList(ParamsPaymentClientStatus param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.getClientPrivilegiosList(param);
            return Ok(response);
        }

        /// <summary>
        /// Inserta la información de las restricciones aplicadas a un cliente.
        /// </summary>
        /// <param name="entitie">Estructura con los datos de la restricción a insertar.</param>
        /// <returns>Retorna el resultado de la operación de inserción.</returns>
        [Route("InsertClientRestric")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult InsertClientRestric(ParamsPaymentClientStatus entitie)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.InsertClientRestric(entitie);
            return Ok(response);
        }

        /// <summary>
        /// Valida si el cliente tiene algún tipo de bloqueo o restricción activa.
        /// </summary>
        /// <param name="param">Parámetros del cliente a evaluar.</param>
        /// <returns>Retorna un indicador sobre el estado de bloqueo del cliente.</returns>
        [Route("ValidateLock")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult ValidateLock(ParamsValidateLock param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.ValidateLock(param);
            return Ok(response);
        }

        /// <summary>
        /// Valida si el cliente mantiene alguna deuda pendiente.
        /// </summary>
        /// <param name="param">Parámetros de búsqueda para consultar la deuda del cliente.</param>
        /// <returns>Retorna la información de validación de deudas pendientes.</returns>
        [Route("ValidateDebt")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult ValidateDebt(ParamsValidateDebt param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.ValidateDebt(param);
            return Ok(response);
        }

        /// <summary>
        /// Genera el estado de cuenta general del cliente.
        /// </summary>
        /// <param name="param">Parámetros requeridos para la generación del estado de cuenta.</param>
        /// <returns>Retorna el estado de cuenta generado.</returns>
        [Route("GenerateAccountStatus")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult generateAccountStatus(ParamsGenerateAccountStatus param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.generateAccountStatus(param);
            return Ok(response);
        }

        /// <summary>
        /// Genera el comprobante o slip CCE asociado a la deuda del cliente.
        /// </summary>
        /// <param name="param">Parámetros del cliente y/o deuda para generar el slip.</param>
        /// <returns>Retorna el resultado de la generación del slip CCE.</returns>
        [Route("GeneratesSlipCCE")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult GeneratesSlipCCE(ParamsValidateDebt param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.GeneratesSlipCCE(param);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene y genera la trama de información correspondiente a un movimiento.
        /// </summary>
        /// <param name="param">Parámetros específicos del movimiento consultado.</param>
        /// <returns>Retorna la trama estructurada del movimiento.</returns>
        [Route("GetTramaMovimiento")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public IActionResult GetTramaMovimiento(ParamsMovimientoVL param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.GetTramaMovimiento(param);
            return Ok(response);
        }

        /// <summary>
        /// Valida específicamente la deuda asociada a una póliza.
        /// </summary>
        /// <param name="param">Parámetros con la información de la póliza a validar.</param>
        /// <returns>Retorna el estado de la deuda de la póliza indicada.</returns>
        [Route("ValidateDebtPolicy")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult ValidateDebtPolicy(ParamsValidateDebt param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.ValidateDebtPolicy(param);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la lista de recibos generados de la póliza.
        /// </summary>
        /// <param name="param">Parámetros de búsqueda para obtener los recibos.</param>
        /// <returns>Retorna el listado de recibos de la póliza consultada.</returns>
        [Route("GetReceiptBill")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult GetBill(ParamsBill param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.getReceiptBill(param);
            return Ok(response);
        }

        /// <summary>
        /// Inserta nuevos recibos en el sistema.
        /// </summary>
        /// <param name="entitie">Estructura con los datos del recibo a insertar.</param>
        /// <returns>Retorna el resultado de la operación de registro del recibo.</returns>
        [Route("InsertRebill")]
        [HttpPost]
        [SecurityValidationAttribute]
        public IActionResult InsertRebill(ParamsRebill entitie)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.InsertRebill(entitie);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene la trama de información correspondiente a un endoso.
        /// </summary>
        /// <param name="param">Parámetros de búsqueda del movimiento/endoso.</param>
        /// <returns>Retorna la trama estructurada del endoso.</returns>
        [Route("GetTramaEndoso")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public IActionResult GetTramaEndoso(ParamsMovimientoVL param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.GetTramaEndoso(param);
            return Ok(response);
        }

        /// <summary>
        /// Obtiene el detalle de las coberturas asociadas a la póliza.
        /// </summary>
        /// <param name="param">Parámetros de búsqueda de la póliza y movimiento.</param>
        /// <returns>Retorna el detalle de coberturas configuradas.</returns>
        [Route("GetCoverDetail")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public IActionResult GetCoverDetail(ParamsMovimientoVL param)
        {
            CobranzasCORE CobranzasCORE = new CobranzasCORE();
            var response = CobranzasCORE.GetTramaCover(param);
            return Ok(response);
        }
    }
}