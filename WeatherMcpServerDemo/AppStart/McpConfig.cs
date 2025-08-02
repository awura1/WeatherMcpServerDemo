using Microsoft.Extensions.DependencyInjection;

namespace WeatherMcpServerDemo.AppStart;

public static class McpConfig
{
    /// <summary>
    /// Configures MCP Server (Standard I/O)
    /// </summary>
    public static void ConfigureMcp(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithToolsFromAssembly();
    }
}