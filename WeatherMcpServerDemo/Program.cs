using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WeatherMcpServerDemo;
using WeatherMcpServerDemo.AppStart;
using WeatherMcpServerDemo.Services.OpenWeatherMap;


var builder = Host.CreateApplicationBuilder(args);

builder.ConfigureEnvironment();

builder.Services.ConfigureLogger();
builder.Services.ConfigureOpenWeatherMap(builder.Configuration);
builder.Services.ConfigureMcp();

builder.Services.AddTransient<OpenWeatherMapService>();
//builder.Services.AddSingleton<App>();

builder.Build().Run();

//await builder.Services.BuildServiceProvider().GetRequiredService<App>().StartConsole();

    
   