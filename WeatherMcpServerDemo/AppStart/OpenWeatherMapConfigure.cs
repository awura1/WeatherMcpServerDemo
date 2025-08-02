using System.Net.Http.Headers;
using System.Net.Mime;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WeatherMcpServerDemo.Services.OpenWeatherMap;

namespace WeatherMcpServerDemo.AppStart;

public static class OpenWeatherMapConfigure
{
    /// <summary>
    /// Configures OpenWeatherMap service
    /// </summary>
    /// <exception cref="Exception">Throws on start if OpenWeatherMap credentials was not provided</exception>
    public static void ConfigureOpenWeatherMap(this IServiceCollection serviceCollection, IConfiguration config)
    {
        var uri = config.GetSection("OpenWeatherMap").GetValue<string?>("Uri");
        if (string.IsNullOrEmpty(uri))
            throw new Exception("OpenWeatherMap client not configured");
        
        serviceCollection
            .AddOptions<OpenWeatherMapSetting>()
            .BindConfiguration("OpenWeatherMap")
            .ValidateOnStart();
    
        serviceCollection.AddHttpClient<OpenWeatherMapClient>(client =>
        {
            client.BaseAddress = new Uri(uri);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
        });
    }
}