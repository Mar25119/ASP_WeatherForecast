using WeatherProxy.Models;

namespace WeatherProxy.Services;

public interface IOpenMeteoClient
{
    Task<GeocodingResult?> GetCoordinatesAsync(string city, CancellationToken ct);
    Task<ForecastResponse?> GetForecastAsync(double lat, double lon, CancellationToken ct);
}