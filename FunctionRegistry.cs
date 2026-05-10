using ConsoleAgent.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleAgent;

public static class FunctionRegistry
{
    public static IEnumerable<AITool> GetTools(this IServiceProvider sp)
    {
        var weatherService = sp.GetRequiredService<WeatherService>();
        var getWeatherFn = typeof(WeatherService)
            .GetMethod(nameof(WeatherService.GetWeatherInCity),
            [typeof(string), typeof(CancellationToken)])!;
        yield return AIFunctionFactory.Create(
            getWeatherFn,
            weatherService,
            new AIFunctionFactoryOptions
            {
                Name = "get_weather",
                Description = "Get the current description in a specified city."
            }
        );
    }
}