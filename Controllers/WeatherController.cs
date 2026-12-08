using Microsoft.AspNetCore.Mvc;
using WeatherProxy.Models;
using WeatherProxy.Services;

namespace WeatherProxy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(WeatherDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<WeatherDto>> GetWeather([FromQuery] string? city, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest(new { error = "Параметр 'city' обязателен и не может быть пустым." });
        }

        var result = await _weatherService.GetWeatherAsync(city, ct);
        return Ok(result);
    }
}