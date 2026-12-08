namespace WeatherProxy.Exceptions;

public class CityNotFoundException : Exception
{
    public CityNotFoundException(string message) : base(message) { }
}