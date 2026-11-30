namespace WSPlataforma.ApiServiceClient;

using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WSPlataforma.Util;

/// <summary>
/// Cliente para llamadas a la API.
/// </summary>
public partial class ApiClient
{
    private readonly HttpClient _httpClient;
    private Uri baseEndpoint { get; set; }

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ApiClient"/>.
    /// </summary>
    public ApiClient()
    {
        _httpClient = new HttpClient();
        baseEndpoint = new Uri("https://lwlt-quotator-api.staging.devmente.com/");
    }

    private async Task<bool> PostVoid<T>(Uri requestUrl, T content)
    {
        using var response = await _httpClient.PostAsync(requestUrl.ToString(), CreateHttpContent(content)).ConfigureAwait(false);
        return response.IsSuccessStatusCode;
    }

    /// <summary>
    /// Obtiene un archivo desde la URL especificada y devuelve su contenido como array de bytes.
    /// </summary>
    /// <param name="requestUrl">URI de la petición que devuelve el archivo.</param>
    /// <returns>Array de bytes con el contenido del archivo.</returns>
    public async Task<byte[]> GetFileAsync(Uri requestUrl)
    {
        return await _httpClient.GetByteArrayAsync(requestUrl.ToString()).ConfigureAwait(false);
    }

    private async Task<U> PostAsync<T, U>(Uri requestUrl, T content)
    {
        using var response = await _httpClient.PostAsync(requestUrl.ToString(), CreateHttpContent(content)).ConfigureAwait(false);

        // Se reemplazó .Result por await para erradicar deadlocks del ThreadPool
        var data = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        if (string.IsNullOrWhiteSpace(data))
        {
            return default;
        }

        // Se pasan las opciones para respetar camelCase de Devmente hacia PascalCase de C#
        return JsonHelper.Deserialize<U>(data, _jsonOptions);
    }

    private Uri CreateRequestUri(string relativePath, string queryString = "")
    {
        var endpoint = new Uri(baseEndpoint, relativePath);
        var uriBuilder = new UriBuilder(endpoint)
        {
            Query = queryString
        };
        return uriBuilder.Uri;
    }

    private static HttpContent CreateHttpContent<T>(T content)
    {
        var json = JsonHelper.Serialize(content, _jsonOptions);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }
}