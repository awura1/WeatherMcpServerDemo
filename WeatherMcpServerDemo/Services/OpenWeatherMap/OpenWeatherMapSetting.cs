namespace WeatherMcpServerDemo.Services.OpenWeatherMap;

/// <summary>
/// OpenWeatherMap credentials
/// </summary>
public class OpenWeatherMapSetting
{
    //public required string Uri { get; set; }
    
    /// <summary>
    /// Api key from OpenWeatherMap
    /// </summary>
    public required string ApiKey { get; init; }
}