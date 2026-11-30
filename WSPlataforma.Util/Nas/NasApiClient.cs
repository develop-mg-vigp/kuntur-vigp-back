
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace WSPlataforma.Util.Nas
{
    public class NasApiCaller
    {
        private readonly string _baseUrl;

        public NasApiCaller()
        {
            //_baseUrl = "https://localhost:44313/api/NasFile";
            _baseUrl = ELog.obtainConfig("urlApiNas");
        }

        public async Task<string> GetAsync(string endpoint)
        {
            using (var client = new HttpClient())
            {
                SetupHeaders(client);
                string clientUrl = $"{_baseUrl}/{endpoint}";
                var response = await client.GetAsync(clientUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }

        private readonly record struct ExistsResponse(bool Exists);

        public async Task<bool> GetValidateAsync(string endpoint)
        {
            using (var client = new HttpClient())
            {
                SetupHeaders(client);
                var response = await client.GetAsync($"{_baseUrl}/{endpoint}").ConfigureAwait(false);

                if (!response.IsSuccessStatusCode) return false;

                string jsonResponse = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                var result = JsonHelper.Deserialize<ExistsResponse>(jsonResponse);

                return result.Exists;
            }
        }

        public async Task<string> UploadAsync(string filePath, string nasPath, bool overwrite)
        {
            using (var client = new HttpClient())
            {
                SetupHeaders(client);
                client.Timeout = TimeSpan.FromMinutes(10);

                using (var content = new MultipartFormDataContent())
                {
                    var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    var streamContent = new StreamContent(fileStream);

                    content.Add(streamContent, "file", Path.GetFileName(filePath));
                    content.Add(new StringContent(nasPath), "path");
                    content.Add(new StringContent(overwrite.ToString().ToLower()), "overwrite");

                    var response = await client.PostAsync($"{_baseUrl}/upload", content);
                    return await response.Content.ReadAsStringAsync();
                }
            }
        }

        public async Task<byte[]> DownloadBytesAsync(string endpoint)
        {
            using (var client = new HttpClient())
            {
                SetupHeaders(client);
                return await client.GetByteArrayAsync($"{_baseUrl}/{endpoint}");
            }
        }

        public async Task<(Stream Content, string ContentType, string FileName)> DownloadStreamAsync(string endpoint)
        {
            var client = new HttpClient();
            SetupHeaders(client);

            var response = await client.GetAsync($"{_baseUrl}/{endpoint}", HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "file.pdf";

            return (content, contentType, fileName);
        }


        public async Task<string> PostJsonAsync(string endpoint, string json)
        {
            using (var client = new HttpClient())
            {
                SetupHeaders(client);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{_baseUrl}/{endpoint}", content);
                return await response.Content.ReadAsStringAsync();
            }
        }


        public async Task<string> PostFolderAsync(string endpoint)
        {
            using (var client = new HttpClient())
            {
                SetupHeaders(client);
                var url = $"{_baseUrl}/{endpoint}";

                var response = await client.PostAsync(url, null).ConfigureAwait(false);
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }

        public async Task<string> DeleteAsync(string endpoint)
        {
            using (var client = new HttpClient())
            {
                SetupHeaders(client);
                var response = await client.DeleteAsync($"{_baseUrl}/{endpoint}").ConfigureAwait(false);
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }


        private void SetupHeaders(HttpClient client)
        {
            int timeoutSec = int.TryParse(ELog.obtainConfig("timeout"), out int t) ? t : 30;
            client.Timeout = TimeSpan.FromSeconds(timeoutSec);

            /*
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "tu_token");
            */
        }
    }


}
