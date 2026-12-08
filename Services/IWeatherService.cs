using WeatherProxy.Models;

namespace WeatherProxy.Services;

public interface IWeatherService
{
    Task<WeatherDto> GetWeatherAsync(string city, CancellationToken ct);
}