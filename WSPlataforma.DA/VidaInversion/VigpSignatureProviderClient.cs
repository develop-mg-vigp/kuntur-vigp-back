using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>Respuesta cruda de una llamada al proveedor de firma (el CORE la registra y la interpreta).</summary>
    public class VigpSignatureProviderResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public string Body { get; set; }
        /// <summary>Cabeceras de la respuesta en texto ("Clave: valor, ..."), para el log.</summary>
        public string Headers { get; set; }
        /// <summary>Valores de Set-Cookie, o null si no vino la cabecera.</summary>
        public List<string> SetCookies { get; set; }
    }

    /// <summary>
    /// Cliente REST del proveedor de firma electrónica de VIGP (TOC / davicloud): conectividad, token, registro de
    /// firmantes, registro de documento e inicio del proceso de firma.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (InsFirmaElectronicaVIGP: el HttpClient y los
    /// UriBuilder estaban dentro del método).
    /// </summary>
    /// <remarks>
    /// Claves de appConfig.xml: apiFirmaElectronicaVIGP (URL base) + apiVerfificarConectividadVIGP / apiSolicitarTokenVIGP /
    /// apiRegistroFirmanteVIGP / apiRegistroDocumentoVIGP / apiIniciarProcesoFirmaVIGP, usernameVIGP / passwordVIGP (Basic),
    /// idOrganizacionVIGP (cabecera Id-Organizacion) y subscriptionKeyVIGP (cabecera Jcdf-Apib-Subscription-Key).
    /// <para>
    /// Un HttpClient por instancia (registrada como Scoped = uno por request), igual que el "using (var httpClient = new
    /// HttpClient())" del legado: las cabeceras por defecto cambian de Basic a Bearer a mitad del flujo, por eso no se
    /// comparte. El módulo no usa IHttpClientFactory (llama a servicios externos con new HttpClient vía WebServiceUtil).
    /// </para>
    /// Se quita System.Net.ServicePointManager.SecurityProtocol (Tls/Tls11/Tls12): en .NET 10 no aplica a HttpClient, que usa
    /// los protocolos del sistema operativo (TLS 1.2/1.3).
    /// </remarks>
    public sealed class VigpSignatureProviderClient : IDisposable
    {
        /// <summary>
        /// JSON hacia el proveedor: nombres tal cual (minúsculas), nulos incluidos ("x": null) como Newtonsoft en el legado
        /// (JsonHelper los omite) y sin escapar tildes/ñ (UnsafeRelaxedJsonEscaping de JsonHelper).
        /// </summary>
        private static readonly JsonSerializerOptions OutboundJsonOptions = new JsonSerializerOptions(JsonHelper.DefaultOptions)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.Never
        };

        private HttpClient _httpClient;

        public Uri ConnectivityUri { get; private set; }
        public Uri TokenUri { get; private set; }
        public Uri RegisterSignerUri { get; private set; }
        public Uri RegisterDocumentUri { get; private set; }
        public Uri StartSigningProcessUri { get; private set; }

        /// <summary>
        /// Arma las URL y el HttpClient con Basic + Id-Organizacion + Jcdf-Apib-Subscription-Key (en el legado, dentro del try
        /// del flujo: si una URL no es válida lanza y el flujo marca el documento TOC en error).
        /// </summary>
        public void Initialize()
        {
            string baseUrl = ELog.obtainConfig("apiFirmaElectronicaVIGP");
            ConnectivityUri = new UriBuilder(baseUrl + ELog.obtainConfig("apiVerfificarConectividadVIGP")).Uri;
            TokenUri = new UriBuilder(baseUrl + ELog.obtainConfig("apiSolicitarTokenVIGP")).Uri;
            RegisterSignerUri = new UriBuilder(baseUrl + ELog.obtainConfig("apiRegistroFirmanteVIGP")).Uri;
            RegisterDocumentUri = new UriBuilder(baseUrl + ELog.obtainConfig("apiRegistroDocumentoVIGP")).Uri;
            StartSigningProcessUri = new UriBuilder(baseUrl + ELog.obtainConfig("apiIniciarProcesoFirmaVIGP")).Uri;

            string username = ELog.obtainConfig("usernameVIGP");
            string password = ELog.obtainConfig("passwordVIGP");
            string base64Auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));

            _httpClient?.Dispose();
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Auth);
            _httpClient.DefaultRequestHeaders.Add("Id-Organizacion", ELog.obtainConfig("idOrganizacionVIGP"));
            _httpClient.DefaultRequestHeaders.Add("Jcdf-Apib-Subscription-Key", ELog.obtainConfig("subscriptionKeyVIGP"));
        }

        /// <summary>A partir de aquí las llamadas van con el token del proveedor (Authorization: Bearer).</summary>
        public void UseBearerToken(string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        /// <summary>GET servicio: verifica que el proveedor responda.</summary>
        public Task<VigpSignatureProviderResponse> CheckConnectivityAsync() =>
            SendAsync(() => _httpClient.GetAsync(ConnectivityUri));

        /// <summary>POST access_token sin body (credenciales Basic en la cabecera).</summary>
        public Task<VigpSignatureProviderResponse> RequestTokenAsync() =>
            SendAsync(() => _httpClient.PostAsync(TokenUri, null));

        /// <summary>POST registra_firmante.</summary>
        public Task<VigpSignatureProviderResponse> RegisterSignerAsync<T>(T payload) =>
            SendAsync(() => _httpClient.PostAsync(RegisterSignerUri, JsonContent(payload)));

        /// <summary>POST registra_documento_comercializacion (incluye el PDF en base64).</summary>
        public Task<VigpSignatureProviderResponse> RegisterDocumentAsync<T>(T payload) =>
            SendAsync(() => _httpClient.PostAsync(RegisterDocumentUri, JsonContent(payload)));

        /// <summary>POST proceso_firma_comercializacion: el proveedor envía los correos de firma a los firmantes.</summary>
        public Task<VigpSignatureProviderResponse> StartSigningProcessAsync<T>(T payload) =>
            SendAsync(() => _httpClient.PostAsync(StartSigningProcessUri, JsonContent(payload)));

        /// <summary>JSON tal como se envía al proveedor (para el log de payloads).</summary>
        public static string ToJson<T>(T payload) => JsonSerializer.Serialize(payload, OutboundJsonOptions);

        /// <summary>
        /// Lee la respuesta del proveedor (sin distinguir mayúsculas, como Newtonsoft). Texto vacío → null (en el legado
        /// JsonConvert también devolvía null y el acceso a .error lanzaba); texto que no es JSON → lanza.
        /// </summary>
        public static T Deserialize<T>(string body) => JsonHelper.Deserialize<T>(body);

        /// <summary>Cabeceras por defecto del cliente para el log, con credenciales y llave de suscripción enmascaradas.</summary>
        public string DescribeRequestHeaders() =>
            _httpClient == null
                ? string.Empty
                : string.Join(", ", _httpClient.DefaultRequestHeaders.Select(h => $"{h.Key}: {MaskHeader(h.Key, string.Join(", ", h.Value))}"));

        /// <summary>
        /// Configuración del proveedor para el log "01-CONFIGURACION DE LOG VIGP" (mismas claves que el legado).
        /// Diferencia: subscriptionKeyVIGP va enmascarada (el legado la registraba completa en MONITORPKG).
        /// </summary>
        public static string DescribeConfig()
        {
            var config = new Dictionary<string, string>
            {
                { "apiFirmaElectronicaVIGP", ELog.obtainConfig("apiFirmaElectronicaVIGP") },
                { "apiVerfificarConectividadVIGP", ELog.obtainConfig("apiVerfificarConectividadVIGP") },
                { "apiSolicitarTokenVIGP", ELog.obtainConfig("apiSolicitarTokenVIGP") },
                { "apiRegistroFirmanteVIGP", ELog.obtainConfig("apiRegistroFirmanteVIGP") },
                { "apiRegistroDocumentoVIGP", ELog.obtainConfig("apiRegistroDocumentoVIGP") },
                { "apiIniciarProcesoFirmaVIGP", ELog.obtainConfig("apiIniciarProcesoFirmaVIGP") },
                { "usernameVIGP", ELog.obtainConfig("usernameVIGP") },
                { "idOrganizacionVIGP", ELog.obtainConfig("idOrganizacionVIGP") },
                { "subscriptionKeyVIGP", Mask(ELog.obtainConfig("subscriptionKeyVIGP")) }
            };
            return JsonHelper.Serialize(config);
        }

        /// <summary>Deja ver solo los primeros caracteres de un secreto (token, llave) en los logs.</summary>
        public static string Mask(string value) =>
            string.IsNullOrEmpty(value) ? value : (value.Length <= 6 ? "***" : value.Substring(0, 6) + "***");

        private static string MaskHeader(string name, string value) =>
            name.Equals("Authorization", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("Jcdf-Apib-Subscription-Key", StringComparison.OrdinalIgnoreCase)
                ? Mask(value)
                : value;

        private static StringContent JsonContent<T>(T payload) =>
            new StringContent(ToJson(payload), Encoding.UTF8, "application/json");

        /// <summary>
        /// Ejecuta la llamada y lee el body como texto sin validar el código HTTP (el legado tampoco lo validaba: decide
        /// por el campo "error" del JSON). Los errores de red se propagan; el legado usaba .Result y el mensaje llegaba
        /// envuelto ("One or more errors occurred."), aquí llega el mensaje real.
        /// </summary>
        private static async Task<VigpSignatureProviderResponse> SendAsync(Func<Task<HttpResponseMessage>> send)
        {
            using (var response = await send())
            {
                var body = await response.Content.ReadAsStringAsync();
                return new VigpSignatureProviderResponse
                {
                    StatusCode = response.StatusCode,
                    Body = body,
                    Headers = string.Join(", ", response.Headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value)}")),
                    SetCookies = response.Headers.TryGetValues("Set-Cookie", out var cookies) ? cookies.ToList() : null
                };
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
            _httpClient = null;
        }
    }
}
