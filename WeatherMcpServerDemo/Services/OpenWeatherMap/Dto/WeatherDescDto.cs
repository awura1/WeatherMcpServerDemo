using System.Text.Json.Serialization;

namespace WeatherMcpServerDemo.Services.OpenWeatherMap.Dto;

/// <summary>
/// Description weather dto
/// </summary>
public class WeatherDescDto
{
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}