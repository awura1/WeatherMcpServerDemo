using System.Text;
using System.Text.Json.Serialization;

namespace WeatherMcpServerDemo.Services.OpenWeatherMap.Dto;

public class ForecastWeatherDto
{
    [JsonPropertyName("list")] public IEnumerable<ForecastDetailDto> Details { get; set; } = [];

    public override string ToString()
    {
        var sb = new StringBuilder();

        foreach (var detail in Details)
        {
            sb.AppendLine(detail.ToString());
            sb.AppendLine();
        }
        
        return sb.ToString();
    }
}

public class ForecastDetailDto
{
    [JsonPropertyName("dt_txt")]
    public required string DateTimeTxt { get; set; }
    
    [JsonPropertyName("main")]
    public required WeatherValueDto Value { get; init; }
    
    [JsonPropertyName("weather")]
    public required WeatherDescDto[] Descriptions { get; init; }

    public override string ToString()
    {
        var result = $"Date: {DateTimeTxt} \n" +
                     $"Temperature: {Value.Temperature} \n" +
                     $"Humidity: {Value.Humidity} \n";
        
        if(Descriptions.Length > 0)
            return result + Descriptions[0].Description;
        
        return result;
    }
}