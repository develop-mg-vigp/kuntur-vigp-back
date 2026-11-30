using Microsoft.AspNetCore.Http;

using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WSPlataforma.Entities.Graphql;

namespace WSPlataforma.Util
{
    public class WebServiceUtil
    {
        private static readonly HttpClient _httpClient = new(new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(15)
        });
        private static readonly int _timeoutSeconds = Convert.ToInt32(ELog.obtainConfig("timeout"));
        private static readonly string _msgDesTimeout = ELog.obtainConfig("desTimeout");
        private static readonly string _urlPagoMultiple = ELog.obtainConfig("PagoGeneraCIP_Multiple");

        static WebServiceUtil()
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(_timeoutSeconds);
        }

        public async Task<string> invocarServicio(string json, string url, string token = null, string usuario = null, string password = null, bool servicesCIP = false)
        {
            string response = String.Empty;
            HttpResponseMessage data;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(token))
                        {
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(usuario) && !string.IsNullOrEmpty(password))
                            {
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.Default.GetBytes(usuario + ":" + password)));
                            }
                        }

                        if (servicesCIP)
                        {
                            try
                            {
                                client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));
                                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(json);
                                var Data = System.Convert.ToBase64String(plainTextBytes);
                                var jsonCIP = JsonHelper.Serialize(new { Data = Data });

                                if (url == ELog.obtainConfig("PagoGeneraCIP_Multiple"))
                                {
                                    data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
                                }
                                else
                                {
                                    data = await client.PostAsync(url, new StringContent(jsonCIP, Encoding.UTF8, "application/json"));
                                }
                                response = await data.Content.ReadAsStringAsync();
                            }
                            catch (Exception)
                            {
                                client.CancelPendingRequests();
                            }
                        }
                        else
                        {
                            client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));
                            data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
                            response = await data.Content.ReadAsStringAsync();
                        }
                    }
                    catch (Exception)
                    {
                        client.CancelPendingRequests();
                        response = ELog.obtainConfig("desTimeout");
                    }
                }

            }
            catch (Exception)
            {
                response = ELog.obtainConfig("desTimeout");
            }

            return await Task.FromResult(response);
        }

        public async Task<string> invocarServicioV2(string json, string url, string token = null, string usuario = null, string password = null, bool servicesCIP = false)
        {
            string response = string.Empty;

            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }
                    else if (!string.IsNullOrEmpty(usuario) && !string.IsNullOrEmpty(password))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.Default.GetBytes(usuario + ":" + password)));
                    }

                    string jsonBody = json;

                    if (servicesCIP)
                    {
                        LogControl.save("GenerarCIPTransaccionesPD", $"invocarServicio 1: {json} | URL: {url}", "2");

                        if (url != _urlPagoMultiple)
                        {
                            string dataBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
                            jsonBody = JsonHelper.Serialize(new { Data = dataBase64 });
                        }

                        LogControl.save("GenerarCIPTransaccionesPD", $"invocarServicio 2: {jsonBody} | JSON Original: {json}", "2");
                    }

                    request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    using (HttpResponseMessage data = await _httpClient.SendAsync(request).ConfigureAwait(false))
                    {
                        response = await data.Content.ReadAsStringAsync().ConfigureAwait(false);

                        if (servicesCIP)
                        {
                            string nivelCip = data.IsSuccessStatusCode ? "2" : "3";
                            LogControl.save("GenerarCIPTransaccionesPD", $"invocarServicio 3 ({(int)data.StatusCode}): {response} | JSON: {json}", nivelCip);
                        }
                        else if (!data.IsSuccessStatusCode)
                        {
                            LogControl.save("invocarServicio", $"ERROR HTTP | URL: {url} | StatusCode: {(int)data.StatusCode} ({data.StatusCode}) | Response: {response} | JSON: {json}", "3");
                        }
                    }
                }
            }
            catch (TaskCanceledException ex)
            {
                response = _msgDesTimeout;
                LogControl.save("invocarServicio", $"TIMEOUT | URL: {url} | JSON: {json} | ERROR: {ex.Message}", "3");
            }
            catch (Exception ex)
            {
                response = _msgDesTimeout;
                LogControl.save("invocarServicio", $"ERROR | URL: {url} | JSON: {json} | ERROR: {ex.Message} | STACK: {ex.StackTrace}", "3");
            }

            return response;
        }

        public async Task<string> invocarServicioKushki(string json, string url, string token = null, string usuario = null, string password = null, bool servicesCIP = false)
        {
            string response = String.Empty;
            HttpResponseMessage data;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(token))
                        {
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        }

                        if (servicesCIP)
                        {
                            try
                            {
                                client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));
                                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(json);
                                LogControl.save("PagoGeneraCIP_Kushki", json, "2");
                                var Data = System.Convert.ToBase64String(plainTextBytes);
                                var jsonCIP = JsonHelper.Serialize(new { Data = Data });
                                LogControl.save("PagoGeneraCIP_Kushki", jsonCIP, "2");

                                data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

                                response = await data.Content.ReadAsStringAsync();
                                LogControl.save("PagoGeneraCIP_Kushki", response, "2");
                            }
                            catch (Exception ex)
                            {
                                client.CancelPendingRequests();
                                LogControl.save("PagoGeneraCIP_Kushki", ex.ToString(), "3");
                            }
                        }
                        else
                        {
                            client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));
                            data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

                            if (data.IsSuccessStatusCode)
                            {
                                response = "success";
                            }
                            else
                            {
                                response = "error";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        client.CancelPendingRequests();
                        response = ELog.obtainConfig("desTimeout");
                        LogControl.save("invocarServicioKushki", ex.ToString(), "4");
                    }
                }

            }
            catch (Exception ex)
            {
                response = ELog.obtainConfig("desTimeout");
                LogControl.save("invocarServicioKushki", ex.ToString(), "4");
            }

            return await Task.FromResult(response);
        }

        public async Task<string> invocarServicioWithFiles(string json, string url, IFormFile http_file, string cotizacion, string ruta, string token = null, string usuario = null, string password = null)
        {
            string response = string.Empty;
            string rutaFinal = string.IsNullOrEmpty(ruta)
                ? string.Format(ELog.obtainConfig("pathPrincipal"), $"{ELog.obtainConfig("pathCotizacion")}{cotizacion}\\{ELog.obtainConfig("cotizacionKey")}\\")
                : string.Format(ELog.obtainConfig("pathPrincipal"), ruta);
            string filePath = Path.Combine(rutaFinal, http_file.FileName);

            try
            {
                if (!File.Exists(filePath))
                {
                    response = $"El archivo no existe en la ruta: {filePath}";
                    LogControl.save("invocarServicioWithFiles", response, "3");
                    return response;
                }

                int timeoutSec = int.TryParse(ELog.obtainConfig("timeoutUploadFiles")?.ToString(), out var t) && t > 0 ? t : 300;
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSec));
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920, useAsync: true);
                using var content = new StreamContent(fileStream);

                if (!string.IsNullOrWhiteSpace(http_file.ContentType) &&
                    System.Net.Http.Headers.MediaTypeHeaderValue.TryParse(http_file.ContentType, out var parsedContentType))
                {
                    content.Headers.ContentType = parsedContentType;
                }

                using var request = new HttpRequestMessage(HttpMethod.Put, url)
                {
                    Content = content
                };

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }
                else if (!string.IsNullOrEmpty(usuario) && !string.IsNullOrEmpty(password))
                {
                    string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{usuario}:{password}"));
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
                }

                using var httpResponse = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(false);

                if (httpResponse.StatusCode == HttpStatusCode.OK)
                {
                    response = "OK";
                    LogControl.save("invocarServicioWithFiles", $"Envio de archivos a Devmente {cotizacion} - Resultado: OK", "2");
                }
                else
                {
                    string errorDetail = await httpResponse.Content.ReadAsStringAsync(cts.Token).ConfigureAwait(false);
                    response = $"Error HTTP: {(int)httpResponse.StatusCode} - {httpResponse.ReasonPhrase} // Body: {errorDetail}";
                    LogControl.save("invocarServicioWithFiles", response, "3");
                }
            }
            catch (OperationCanceledException ex)
            {
                response = $"Timeout excedido al transferir archivo a Devmente: {ex.Message}";
                LogControl.save("invocarServicioWithFiles", response, "3");
            }
            catch (Exception ex)
            {
                response = ex.ToString();
                LogControl.save("invocarServicioWithFiles", ex.ToString(), "3");
            }

            return response;
        }


        public async Task<string> validateToken(string baseUrl, string url, string token)
        {
            string result = String.Empty;
            try
            {
                UriBuilder builder = new UriBuilder(baseUrl + url);
                using (var httpClient = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var response = httpClient.GetAsync(builder.Uri).Result;
                    result = response.Content.ReadAsStringAsync().Result;
                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        result = "Unauthorized";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return await Task.FromResult(result);
        }

        public async Task<string> invocarServicioGraphql(string json, string url, string trxKey, string branch = "")
        {
            LogControl.save("invocarServicioGraphql - JSON", json, "2");
            string result = string.Empty;

            try
            {
                var client = new RestClient(url);
                var request = new RestRequest("", Method.Post);
                request.AddHeader("X-api-key", ELog.obtainConfig("apiKey" + trxKey + branch));
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", json, ParameterType.RequestBody);

                var response = client.Execute(request);

                if (response == null)
                {
                    return JsonHelper.Serialize(new
                    {
                        codError = 1,
                        message = "No hubo respuesta del servicio externo.",
                        data = (object)null,
                        errors = new[] { new { message = "Respuesta nula desde GraphQL" } }
                    });
                }

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return JsonHelper.Serialize(new
                    {
                        codError = 1,
                        message = $"Error HTTP {((int)response.StatusCode)} - {response.StatusDescription}",
                        data = (object)null,
                        errors = new[] { new { message = response.Content ?? response.ErrorMessage ?? "Error desconocido en GraphQL" } }
                    });
                }

                result = response.Content;
            }
            catch (Exception ex)
            {
                LogControl.save("invocarServicioGraphql", ex.ToString(), "3");
                return JsonHelper.Serialize(new
                {
                    codError = 1,
                    message = "Excepción interna invocando GraphQL",
                    data = (object)null,
                    errors = new[] { new { message = ex.Message } }
                });
            }

            LogControl.save("invocarServicioGraphql - RESULT", result, "2");

            return await Task.FromResult(result);
        }

        public async Task<string> invocarServicioGraphqlV2(string json, string url, string trxKey, string branch = "")
        {
            LogControl.save("invocarServicioGraphql - JSON", json, "2");

            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    string apiKey = ELog.obtainConfig($"apiKey{trxKey}{branch}");
                    request.Headers.Add("X-api-key", apiKey);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    using (var response = await _httpClient.SendAsync(request).ConfigureAwait(false))
                    {
                        string result = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                        if (!response.IsSuccessStatusCode)
                        {
                            return FormatearErrorServicio((int)response.StatusCode,
                                $"Error HTTP {(int)response.StatusCode} - {response.ReasonPhrase}", result);
                        }

                        LogControl.save("invocarServicioGraphql - RESULT", result, "2");
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("invocarServicioGraphql", ex.ToString(), "3");
                return FormatearErrorServicio(1, "Excepción interna invocando GraphQL", ex.Message);
            }
        }

        private string FormatearErrorServicio(int cod, string msg, string detail)
        {
            return JsonHelper.Serialize(new
            {
                codError = cod,
                message = msg,
                data = (object)null,
                errors = new[] { new { message = detail } }
            });
        }

        public async Task<string> PostServicioRentas(string baseUrl, string url, string token, HttpContent content)
        {
            string result = string.Empty;
            try
            {
                UriBuilder builder = new UriBuilder(url);
                using (var httpClient = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var response = await httpClient.PostAsync(builder.Uri, content);
                    result = await response.Content.ReadAsStringAsync();
                }
            }
            catch (Exception)
            {
                throw;
            }

            return result;
        }

        public async Task<string> GetServicioRentas(string baseUrl, string url, string token)
        {
            string result = String.Empty;
            try
            {
                UriBuilder builder = new UriBuilder(url);
                using (var httpClient = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(token))
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }

                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var response = httpClient.GetAsync(builder.Uri).Result;
                    result = response.Content.ReadAsStringAsync().Result;

                }
            }
            catch (Exception)
            {
                throw;
            }

            return await Task.FromResult(result);
        }

        public async Task<string> InvocarTarifario(string url, string json = null, int type_service = 1)
        {
            string result = String.Empty;
            try
            {
                var authResponse = await GetTariffToken();
                var token = authResponse?.Data?.token;
                if (string.IsNullOrEmpty(token))
                {
                    LogControl.save("InvocarTarifario-response", authResponse.ToString(), "2");
                }

                result = await SendHttpRequest(url, json, type_service, token);
                LogControl.save("InvocarTarifario-response", result, "2");

            }
            catch (Exception ex)
            {
                LogControl.save("InvocarTarifario", ex.ToString(), "3");
            }
            return await Task.FromResult(result);
        }

        private async Task<TariffAuthVigpVM> GetTariffToken()
        {
            var result = new TariffAuthVigpVM()
            {
                IsSuccessful = false,
            };
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var data = new
                    {
                        username = "plataforma",
                        password = "111d$ficultpsw"
                    };

                    var url = String.Format(ELog.obtainConfig("authtarifarioVIGP"), "0", "0");
                    string json = JsonHelper.Serialize(data);

                    var (encryptedData, iv) = AesEncryptionHelper.EncryptForTariff(json);
                    string encryptedBase64 = Convert.ToBase64String(encryptedData);
                    string ivBase64 = Convert.ToBase64String(iv);

                    var encryptedBody = new { payload = encryptedBase64 };
                    string encryptedJson = JsonHelper.Serialize(encryptedBody);

                    var content = new StringContent(encryptedJson, Encoding.UTF8, "application/json");
                    content.Headers.Add("X-Iv", ivBase64);

                    var response = await client.PostAsync(url, content);
                    var responseJson = await response.Content.ReadAsStringAsync();

                    result = JsonHelper.Deserialize<TariffAuthVigpVM>(responseJson);
                }

            }
            catch (Exception ex)
            {
                LogControl.save("TariffAuthentication", ex.ToString(), "3");
            }

            return result;
        }

        private async Task<string> SendHttpRequest(string url, string json, int requestMethod, string token = null)
        {
            LogControl.save("SendHttpRequest", "Url: " + " " + url + " , " + "json: " + " " + json + " , " + "type_service: " + " " + requestMethod.ToString(), "2");
            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeoutTarifario")));
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                if (requestMethod == (int)TypeService.Post)
                {
                    var (encryptedData, iv) = AesEncryptionHelper.EncryptForTariff(json);
                    string encryptedBase64 = Convert.ToBase64String(encryptedData);
                    string ivBase64 = Convert.ToBase64String(iv);

                    var encryptedBody = new { payload = encryptedBase64 };
                    string encryptedJson = JsonHelper.Serialize(encryptedBody);

                    var content = new StringContent(encryptedJson, Encoding.UTF8, "application/json");
                    content.Headers.Add("X-Iv", ivBase64);

                    var response = await client.PostAsync(url, content);
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    var response = await client.GetAsync(url);
                    return await response.Content.ReadAsStringAsync();
                }
            }
        }

        public async Task<string> InvocarServicioEmail(string json, string url)
        {
            try
            {
                LogControl.save("InvocarServicioEmail", "Iniciando llamada al servicio de email", "1");

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(5);

                    LogControl.save("InvocarServicioEmail", $"Enviando solicitud a: {url}", "1");
                    LogControl.save("InvocarServicioEmail", $"JSON: {json} caracteres", "1");
                    LogControl.save("InvocarServicioEmail", $"Tamaño del JSON: {json.Length} caracteres", "1");

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);

                    LogControl.save("InvocarServicioEmail", $"Código de estado: {response.StatusCode}", "1");

                    if (!response.IsSuccessStatusCode)
                    {
                        LogControl.save("InvocarServicioEmail",
                            $"Error en la respuesta del servicio: {response.StatusCode}", "3");
                    }

                    var responseContent = await response.Content.ReadAsStringAsync();
                    LogControl.save("InvocarServicioEmail", $"Respuesta: {responseContent}", "1");

                    return responseContent;
                }
            }
            catch (TaskCanceledException ex)
            {
                LogControl.save("InvocarServicioEmail",
                    $"Timeout al invocar el servicio de email: {ex.Message}", "3");
                return "{'codError':'1', 'descError': 'La solicitud ha superado el tiempo establecido. Intente con un archivo más pequeño o contacte al administrador.'}";
            }
            catch (Exception ex)
            {
                LogControl.save("InvocarServicioEmail",
                    $"Error al invocar el servicio de email: {ex.Message}\n{ex.StackTrace}", "3");
                return "{'codError':'1', 'descError': 'Error al procesar la solicitud: " + ex.Message.Replace("'", "\\'") + "'}";
            }
        }

        public async Task<ResponseEntity> CallApiService(string json, string url, string token = null, string usuario = null, string password = null)
        {
            var response = new ResponseEntity();

            try
            {
                int timeoutSec = int.TryParse(ELog.obtainConfig("timeout")?.ToString(), out var t) && t > 0 ? t : 60;
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSec));

                using var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(json ?? string.Empty, Encoding.UTF8, "application/json")
                };

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
                else if (!string.IsNullOrEmpty(usuario) && !string.IsNullOrEmpty(password))
                {
                    string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{usuario}:{password}"));
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                }

                using var httpResponse = await _httpClient.SendAsync(request, cts.Token).ConfigureAwait(false);

                response.Status = httpResponse.StatusCode;
                response.Body = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch (OperationCanceledException ex) when (!string.IsNullOrEmpty(ex.Message))
            {
                response.Status = HttpStatusCode.RequestTimeout;
                response.Error = "La solicitud al servicio externo superó el tiempo límite configurado (Timeout).";
                LogControl.save("CallApiService", $"Timeout invocando URL: {url} // Error: {ex.Message}", "3");
            }
            catch (Exception ex)
            {
                response.Status = HttpStatusCode.InternalServerError;
                response.Error = ex.ToString();
                LogControl.save("CallApiService", $"Error invocando URL: {url} // {ex}", "3");
            }

            return response;
        }
    }

    public class ResponseEntity
    {
        public HttpStatusCode Status { get; set; }
        public string Body { get; set; }
        public string Error { get; set; }
        public string errorType { get; set; }
        public string errorMessage { get; set; }
        public List<string> trace { get; set; }
    }

    public enum TypeService
    {
        Get = 1,
        Post = 2,
        Patch = 3,
        Delete = 4
    }
}