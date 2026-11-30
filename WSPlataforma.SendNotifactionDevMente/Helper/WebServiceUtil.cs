using Microsoft.AspNetCore.Http;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.SendNotifactionDevMente.Helper
{
    public class WebServiceUtil
    {
        public async Task<string> invocarServicio(string json, string url, string token = null, string usuario = null, string password = null)
        {
            string response = String.Empty;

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

                        client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));
                        var data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
                        response = await data.Content.ReadAsStringAsync();
                    }
                    catch (Exception ex)
                    {
                        client.CancelPendingRequests();
                        response = ELog.obtainConfig("desTimeout");
                        ELog.save(this, ex);
                    }
                }

            }
            catch (Exception ex)
            {
                response = ELog.obtainConfig("desTimeout");
                ELog.save(this, ex);
            }

            return await Task.FromResult(response);
        }

        public async Task<string> invocarServicioWithFiles(string json, string url, IFormFile http_file, string token = null, string usuario = null, string password = null)
        {
            string response = String.Empty;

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

                        client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));

                        //var data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(http_file.ContentType));

                        var requestContent = new MultipartFormDataContent();
                        var fileContent = new StreamContent(http_file.OpenReadStream());
                        requestContent.Add(fileContent);

                        var data = await client.PutAsync(url, requestContent);

                        response = await data.Content.ReadAsStringAsync();
                    }
                    catch (Exception ex)
                    {
                        client.CancelPendingRequests();
                        response = ELog.obtainConfig("desTimeout");
                        ELog.save(this, ex);
                    }
                }

            }
            catch (Exception ex)
            {
                response = ELog.obtainConfig("desTimeout");
                ELog.save(this, ex);
            }

            return await Task.FromResult(response);
        }

        #region Marcos Silverio
        public async Task<ResponseEntity> CallApiService(string json, string url, string token = null, string usuario = null, string password = null)
        {
            ResponseEntity response = new ResponseEntity();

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

                        client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));
                        var data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

                        response.Status = data.StatusCode;
                        response.Body = await data.Content.ReadAsStringAsync();
                    }
                    catch (Exception ex)
                    {
                        client.CancelPendingRequests();
                        response.Error = ex.ToString(); //ELog.obtainConfig("desTimeout");
                        ELog.save(this, ex);
                    }
                }

            }
            catch (Exception ex)
            {
                response.Error = ex.ToString();// ELog.obtainConfig("desTimeout");
                ELog.save(this, ex);
            }

            return await Task.FromResult(response);
        }

        public async Task<ResponseEntity> CallApiServiceWithFiles(string json, string url, IFormFile http_file, string token = null, string usuario = null, string password = null)
        {
            ResponseEntity response = new ResponseEntity();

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

                        client.Timeout = TimeSpan.FromSeconds(Convert.ToInt32(ELog.obtainConfig("timeout")));

                        //var data = await client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(http_file.ContentType));

                        var requestContent = new MultipartFormDataContent();
                        var fileContent = new StreamContent(http_file.OpenReadStream());
                        requestContent.Add(fileContent);

                        var data = await client.PutAsync(url, requestContent);

                        response.Status = data.StatusCode;
                        response.Body = await data.Content.ReadAsStringAsync();
                    }
                    catch (Exception ex)
                    {
                        client.CancelPendingRequests();
                        response.Error = ex.ToString(); // ELog.obtainConfig("desTimeout");
                        ELog.save(this, ex);
                    }
                }

            }
            catch (Exception ex)
            {
                response.Error = ex.ToString(); // = ELog.obtainConfig("desTimeout");
                ELog.save(this, ex);
            }

            return await Task.FromResult(response);
        }

        #endregion
    }

    public class ResponseEntity
    {
        public HttpStatusCode Status { get; set; }
        public string Body { get; set; }
        public string Error { get; set; }
    }
}