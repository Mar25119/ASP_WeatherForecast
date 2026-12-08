namespace WeatherProxy.Models;

public class WeatherDto
{
    public string City { get; set; } = default!;
    public double TemperatureC { get; set; }
    public string Description { get; set; } = default!;
    public DateTime RetrievedAt { get; set; }
    public bool FromCache { get; set; }
}