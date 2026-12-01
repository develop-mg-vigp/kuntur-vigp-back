using System;
using System.Threading.Tasks;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Servicios de cliente que usa VIGP (homologación del cliente; en la fase 8, validación de mayoría de edad).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs.
    /// </summary>
    /// <remarks>
    /// QuotationDA.SourceXClient ya existe en este repo, pero lee la URL con un GetParamConfig que usa
    /// cnxStringOracleTIMEP (aquí = DBNCVL). Esta versión lee los parámetros del esquema de VIGP.
    /// </remarks>
    public class VigpClientDA : VidaInversionDABase
    {
        private readonly WebServiceUtil _webServiceUtil = new WebServiceUtil();

        /// <summary>
        /// Estado de homologación del cliente en el servicio de clientes (p_NCODE 0 = homologado).
        /// URL: {CLIENTE_CM_SERVICE}/{SOURCEXCLIENT_ENDPOINT}{Sclient}, ambos de SP_REA_PARAM_CONFIG.
        /// </summary>
        public async Task<SourceXClientVM> SourceXClient(SourceXClientBM data)
        {
            var response = new SourceXClientVM();

            try
            {
                string urlBase = GetParamConfig("CLIENTE_CM_SERVICE");
                string urlSourceClient = GetParamConfig("SOURCEXCLIENT_ENDPOINT");
                string urlServicio = urlBase + "/" + urlSourceClient + data.Sclient;

                var json = await _webServiceUtil.invocarServicio(JsonHelper.Serialize(data), urlServicio);
                // Paridad: el legado devuelve null si el servicio responde vacío.
                response = JsonHelper.Deserialize<SourceXClientVM>(json);
            }
            catch (Exception ex)
            {
                LogControl.save("SourceXClient", ex.ToString(), "3");
            }

            return response;
        }
    }
}
