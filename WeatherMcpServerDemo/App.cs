using WeatherMcpServerDemo.Services.OpenWeatherMap;

namespace WeatherMcpServerDemo;


public class App
{
    private readonly OpenWeatherMapService  _openWeatherMapService;

    public App(OpenWeatherMapService openWeatherMapService)
    {
        _openWeatherMapService = openWeatherMapService;
    }

    public async Task StartConsole()
    {
        while (true)
        {
            
            var a = await _openWeatherMapService.GetCurrentWeather(["Astana", "Austin", "pp"], CancellationToken.None);

            foreach (var aa in a)
            {
                Console.WriteLine(aa.IsSuccess
                    ? aa.Result!.ToString()
                    : $"Error: {aa.ErrorMessage}");
            }
            
            Console.WriteLine("Enter city name or stop to exit:");
            var city = Console.ReadLine();
        
            if (string.IsNullOrEmpty(city) || string.IsNullOrWhiteSpace(city))
                continue;
            
            if(city == "stop")
                break;
            
            var weatherResult = await _openWeatherMapService.GetForecast(city);

            Console.WriteLine(weatherResult.IsSuccess
                ? weatherResult.Result!.ToString()
                : $"Error: {weatherResult.ErrorMessage}");
        }
    } 
}