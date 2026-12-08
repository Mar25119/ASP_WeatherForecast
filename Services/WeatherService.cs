using Microsoft.Extensions.Caching.Memory;
using WeatherProxy.Exceptions;
using WeatherProxy.Models;

namespace WeatherProxy.Services;

public class WeatherService : IWeatherService
{
    private readonly IOpenMeteoClient _client;
    private readonly IMemoryCache _cache;
    private readonly ILogger<WeatherService> _logger;

    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public WeatherService(IOpenMeteoClient client, IMemoryCache cache, ILogger<WeatherService> logger)
    {
        _client = client;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WeatherDto> GetWeatherAsync(string city, CancellationToken ct)
    {
        var cacheKey = $"weather:{city.Trim().ToLowerInvariant()}";

        if (_cache.TryGetValue(cacheKey, out WeatherDto? cached) && cached is not null)
        {
            _logger.LogInformation("Кэш использован для города '{City}'", city);
            cached.FromCache = true;
            return cached;
        }

        _logger.LogInformation("Кэш промахнулся для '{City}'. Иду во внешний API.", city);

        var geo = await _client.GetCoordinatesAsync(city, ct);
        if (geo is null)
            throw new CityNotFoundException($"Город '{city}' не найден.");

        var forecast = await _client.GetForecastAsync(geo.Latitude, geo.Longitude, ct);
        var cw = forecast?.CurrentWeather
                 ?? throw new InvalidOperationException("Пустой ответ от Open-Meteo.");

        var dto = new WeatherDto
        {
            City = geo.Name,
            TemperatureC = cw.Temperature,
            Description = cw.WeatherCode.ToDescription(),
            RetrievedAt = DateTime.UtcNow,
            FromCache = false
        };

        _cache.Set(cacheKey, dto, CacheDuration);
        _logger.LogInformation("Кэш обновлён для '{City}' на {Min} минут", geo.Name, CacheDuration.TotalMinutes);

        return dto;
    }
}