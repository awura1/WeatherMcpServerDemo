using Microsoft.Extensions.Options;
using WeatherMcpServerDemo.Services.OpenWeatherMap.Dto;

namespace WeatherMcpServerDemo.Services.OpenWeatherMap;

/// <summary>
/// OpenWeatherMap service
/// </summary>
public class OpenWeatherMapService
{
    //private const int MaxCitiesCountPerRequest = 5;
    private readonly OpenWeatherMapSetting _setting;
    private readonly OpenWeatherMapClient _client;

    public OpenWeatherMapService(IOptions<OpenWeatherMapSetting> options, OpenWeatherMapClient client)
    {
        _client = client;
        _setting = options.Value;
    }

    /// <summary>
    /// Current weather for input city
    /// </summary>
    /// <param name="city">City name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Returns <see cref="AppResult{T}"/>, where T is <see cref="CurrentWeatherDto"/></returns>
    public async Task<AppResult<CurrentWeatherDto>> GetCurrentWeather(string city, CancellationToken cancellationToken = default)
    {
        return await _client.GetAsync<CurrentWeatherDto>("weather",
        [
            new KeyValuePair<string, string>("q", city),
            new KeyValuePair<string, string>("appid", _setting.ApiKey),
            new KeyValuePair<string, string>("units", "metric")
        ], cancellationToken);
    }
    
    /// <summary>
    /// Current weather for input cities
    /// </summary>
    /// <param name="cities">City names</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Returns <see cref="AppResult{T}"/>, where T is <see cref="CurrentWeatherDto"/></returns>
    public async Task<IEnumerable<AppResult<CurrentWeatherDto>>> GetCurrentWeather(string[] cities, CancellationToken cancellationToken = default)
    {
        if(cities.Length == 0)
            return [AppResult<CurrentWeatherDto>.Error("No cities found")];

        var tasks = cities.Select(c => _client.GetAsync<CurrentWeatherDto>("weather",
        [
            new KeyValuePair<string, string>("q", c),
            new KeyValuePair<string, string>("appid", _setting.ApiKey),
            new KeyValuePair<string, string>("units", "metric")
        ], cancellationToken));
        
        var results = await Task.WhenAll(tasks);
        return results;
    }
    
    /// <summary>
    /// Three hourly forecast for input city
    /// </summary>
    /// <param name="city">City name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Returns <see cref="AppResult{T}"/>, where T is <see cref="CurrentWeatherDto"/></returns>
    public async Task<AppResult<ForecastWeatherDto>> GetForecast(string city, CancellationToken cancellationToken = default)
    {
        return await _client.GetAsync<ForecastWeatherDto>("forecast",
        [
            new KeyValuePair<string, string>("q", city),
            new KeyValuePair<string, string>("appid", _setting.ApiKey),
            new KeyValuePair<string, string>("units", "metric")
        ], cancellationToken);
    }
    
    
}