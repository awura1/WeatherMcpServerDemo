using System.Text.Json.Serialization;

namespace WeatherMcpServerDemo.Services.OpenWeatherMap.Dto;

/// <summary>
/// Current weather dto
/// </summary>
public class CurrentWeatherDto
{
    [JsonPropertyName("main")]
    public required WeatherValueDto Value { get; init; }
    
    [JsonPropertyName("weather")]
    public required WeatherDescDto[] Descriptions { get; init; }
    
    [JsonPropertyName("name")]
    public string? CityName { get; init; }
    public override string ToString()
    {
        var result = $"Weather in {CityName}: \n" +
                     $"Temperature: {Value.Temperature} \n" +
                     $"Humidity: {Value.Humidity} \n";
        
        if(Descriptions.Length > 0)
            return result + Descriptions[0].Description;
        
        return result;
    }
}