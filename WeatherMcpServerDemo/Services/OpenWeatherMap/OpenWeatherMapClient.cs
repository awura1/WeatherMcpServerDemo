using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace WeatherMcpServerDemo.Services.OpenWeatherMap;

/// <summary>
/// OpenWeatherMap client to integrate with external API
/// </summary>
public class OpenWeatherMapClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenWeatherMapClient> _logger;

    public OpenWeatherMapClient(HttpClient httpClient, ILogger<OpenWeatherMapClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// OpenWeatherMap Get request
    /// </summary>
    /// <param name="resource">resource</param>
    /// <param name="queryParameters">Query parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <typeparam name="T">Type of return value</typeparam>
    /// <returns>Returns <see cref="AppResult{T}"/></returns>
    public async Task<AppResult<T>> GetAsync<T>(string resource, IEnumerable<KeyValuePair<string, string>> queryParameters, 
        CancellationToken cancellationToken = default)
    {
        var uriBuilder = new UriBuilder
        {
            Query = string.Join("&", queryParameters.Select(c => $"{c.Key}={c.Value}"))
        };
        
        var response = await _httpClient.GetAsync($"{resource}{uriBuilder.Query}", cancellationToken);
        
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<T>(cancellationToken);

            _logger.LogInformation("Succeeded get request");
            return AppResult<T>.Success(result!);
        }
        
        _logger.LogError("Failed get request. Error: {ErrorReason}", response.ReasonPhrase);
        return AppResult<T>.Error(response.ReasonPhrase);
    }
    
    
}