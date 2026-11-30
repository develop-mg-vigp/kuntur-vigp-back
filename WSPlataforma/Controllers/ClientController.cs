using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Core;
using WSPlataforma.Entities.HistoryCreditServiceModel.BindingModel;
using WSPlataforma.Entities.HistoryCreditServiceModel.ViewModel;
using WSPlataforma.Util;
using WSPlataforma.Util.PrintPolicyUtility;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/ClientManager")]
    //[EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ClientController : ControllerBase
    {
        /// <summary>
        /// Servicio encargado de traer la puntuación crediticia (score) del contratante.
        /// </summary>
        /// <remarks>
        /// Valida si es necesario consumir el servicio de Experian (vía integración SOAP o interna) para obtener el historial crediticio del cliente. Luego, evalúa el score obtenido con las reglas de negocio de interconexión (SABSA) y aplica validaciones de omisión de riesgo específicas según el ramo (ej. Vida Ley).
        /// </remarks>
        /// <param name="request">Objeto que contiene los parámetros de consulta del cliente (documento, nombres, código de cliente, ramo y usuario).</param>
        /// <returns>Retorna un objeto con el score crediticio, el tipo de riesgo evaluado y las banderas (flags) de autorización resultantes.</returns>
        [Route("InvokeServiceExperia")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public async Task<CreditHistoryVM> InvokeServiceExperia([FromBody] ConsultBM request)
        {
            var response = new CreditHistoryVM();

            try
            {
                // Validar si es necesario ir a Experian
                bool sendExperian = new SharedCORE().ValExperiaScore(request);

                if (sendExperian)
                {
                    request.papellido = !string.IsNullOrEmpty(request.papellido) ? request.papellido.Replace("'", "''", StringComparison.Ordinal) : request.papellido;

                    var valExperian = new QuotationCORE().GetParamConfig("SERVICE_EXPERIAN");

                    if (valExperian == "1")
                    {
                        var requestEnvio = new RequestExperian()
                        {
                            TipDoc = !string.IsNullOrEmpty(request.id) && request.id.Length == 11 ? "1" : request.tipoid,
                            NroDoc = request.id,
                            Sclient = request.sclient,
                            CodSistema = ELog.obtainConfig("systemCode")
                        };

                        await new DA.SharedDA().GetHistoryExperian(requestEnvio);
                    }
                    else
                    {
                        // Se consume servicio SOAP de Experian
                        PrintGenerateUtil.executeWSExperia(request);
                    }
                }

                double score = new SharedCORE().GetExperiaScore(request.sclient);

                /*AVS - INTERCONEXION SABSA*/
                var consult = new ConsultVM()
                {
                    sclient = request.sclient,
                    usercode = request.usercode,
                    score = score.ToString(),
                    nbranch = request.nbranch
                };

                response = new QuotationCORE().GetConfigCreditHistory(consult);
                response.score = consult.score;

                if (new int[] { 61, 72 }.Contains(request.nbranch))
                {
                    response.nflag_bk = response.nflag;
                    int flagOmitirRiesgo = new QuotationCORE().GetOmitirRiesgo(request);
                    if (flagOmitirRiesgo == 1)
                    {
                        response.nflag = 1;
                        response.nriskType = 3;
                    }
                }
            }
            catch (Exception ex)
            {
                response.nflag = -2;
                response.serror = ex.Message;
            }

            return response;
        }
    }
}