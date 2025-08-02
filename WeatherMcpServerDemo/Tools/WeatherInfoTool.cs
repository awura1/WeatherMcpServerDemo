using System.ComponentModel;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using WeatherMcpServerDemo.Services.OpenWeatherMap;

namespace WeatherMcpServerDemo.Tools;

/// <summary>
/// MCP server tools
/// </summary>
[McpServerToolType]
public class WeatherInfoTool
{
    private readonly OpenWeatherMapService  _openWeatherMapService;
    private readonly ILogger<WeatherInfoTool> _logger;

    public WeatherInfoTool(OpenWeatherMapService openWeatherMapService, ILogger<WeatherInfoTool> logger)
    {
        _openWeatherMapService = openWeatherMapService;
        _logger = logger;
    }

    /// <summary>
    /// Tool to get current weather for input city
    /// </summary>
    /// <param name="city">City name</param>
    /// <returns></returns>
    [McpServerTool(Name = "GetSingleWeatherInfo")]
    [Description("Returns the current weather for the specified city")]
    public async Task<object?> GetCurrentWeatherInfo(string city)
    {
        _logger.LogInformation("Current weather is requested for {requestedCity}", city);

        var result = await _openWeatherMapService.GetCurrentWeather(city);
        return result.IsSuccess 
            ? result.Result!
            : result.ErrorMessage;
    }
    
    /// <summary>
    /// Tool to get current weather for input cities
    /// </summary>
    /// <param name="cities">City names</param>
    /// <returns></returns>
    [McpServerTool(Name = "GetMultipleWeatherInfo")]
    [Description("Returns the current weather for the requested cities")]
    public async Task<object?> GetCurrentWeatherInfo(string[] cities)
    {
        _logger.LogInformation("Current weather is requested for {requestedCities}", string.Join(",", cities));

        var result = await _openWeatherMapService.GetCurrentWeather(cities);
        
        return result.Select(c => c.IsSuccess ? c.Result! : null);
    }
    
    /// <summary>
    /// Tool to get forecast for input city
    /// </summary>
    /// <param name="city">City name</param>
    /// <returns></returns>
    [McpServerTool(Name = "GetForecastInfo")]
    [Description("Returns the forecast for the specified city")]
    public async Task<object?> GetForecastInfo(string city)
    {
        _logger.LogInformation("Forecast is requested for {requestedCity}", city);

        var result = await _openWeatherMapService.GetForecast(city);
        return result.IsSuccess 
            ? result.Result!
            : result.ErrorMessage;
    }
}