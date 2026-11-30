
using RestSharp;
using System.Net;
using WSPlataforma.Entities.CoberturaModel;

namespace WSPlataforma.Util
{
    public class WebApiDevmente
    {

        // INI GCAA 19012024
        public EntityCobertura ConsultarCobertura(string json)
        {
            EntityCobertura respuesta = new EntityCobertura();
            try
            {
                var options = new RestClientOptions("https://api.lwlt.prd.protectasecuritycloud.pe/risk-coverage-rate/query-coverage")
                {
                    RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
                };
                var client = new RestClient(options);

                var request = new RestRequest("", Method.Post);
                request.AddHeader("Content-Type", "application/json");
                //request.AddHeader("Authorization", "Token token=" + token);
                request.AddParameter("application/json", json, ParameterType.RequestBody);
                RestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    respuesta = JsonHelper.Deserialize<EntityCobertura>(response.Content);
                    respuesta.mensaje_ok = "exito";
                }
                else
                {
                    respuesta.mensaje_error = response.Content.ToString();
                }
                LogControl.save("ConsultarCobertura-Devmente-GCAA-3", JsonHelper.Serialize(respuesta), "2");
                return respuesta;


            }
            catch (WebException ex)
            {
                respuesta.mensaje_error = ex.Message.ToString();
                return respuesta;
            }
        }
    }
}
