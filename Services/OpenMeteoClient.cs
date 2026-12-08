using System.Globalization;
using System.Text.Json;
using WeatherProxy.Models;

namespace WeatherProxy.Services;

public class OpenMeteoClient : IOpenMeteoClient
{
    private readonly HttpClient _http;
    private readonly ILogger<OpenMeteoClient> _logger;

    public OpenMeteoClient(HttpClient http, ILogger<OpenMeteoClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<GeocodingResult?> GetCoordinatesAsync(string city, CancellationToken ct)
    {
        var cleanCity = city.Trim();
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(cleanCity)}&count=1&language=ru&format=json";
        
        _logger.LogInformation("[HTTP] Запрос координат: {Url}", url);

        var response = await _http.GetAsync(url, ct);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("[HTTP] Ошибка от внешнего API (Геокодинг). Код: {StatusCode}. Тело: {ErrorBody}", response.StatusCode, errorBody);
            throw new HttpRequestException($"Внешний API вернул ошибку {response.StatusCode}");
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var data = JsonSerializer.Deserialize<GeocodingResponse>(body, options);
        
        return data?.Results?.FirstOrDefault();
    }

    public async Task<ForecastResponse?> GetForecastAsync(double lat, double lon, CancellationToken ct)
    {
        var latStr = lat.ToString(CultureInfo.InvariantCulture);
        var lonStr = lon.ToString(CultureInfo.InvariantCulture);
        
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={latStr}&longitude={lonStr}&current_weather=true";
        
        _logger.LogInformation("[HTTP] Запрос погоды: {Url}", url);

        var response = await _http.GetAsync(url, ct);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("[HTTP] Ошибка от внешнего API (Прогноз). Код: {StatusCode}. Тело: {ErrorBody}", response.StatusCode, errorBody);
            throw new HttpRequestException($"Внешний API вернул ошибку {response.StatusCode}");
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<ForecastResponse>(body, options);
    }
}