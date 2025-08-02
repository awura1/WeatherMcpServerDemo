using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace WeatherMcpServerDemo.AppStart;

public static class EnvironmentConfig
{
    /// <summary>
    /// Configures environment 
    /// </summary>
    public static void ConfigureEnvironment(this HostApplicationBuilder builder)
    {
        var environmentName = Environment.GetEnvironmentVariable("ENVIRONMENT");
        environmentName = string.IsNullOrEmpty(environmentName) ? "Development" : environmentName;
        
        builder.Configuration
            .AddJsonFile($"appsettings.{environmentName}.json", true, true)
            .AddEnvironmentVariables();
    }
}