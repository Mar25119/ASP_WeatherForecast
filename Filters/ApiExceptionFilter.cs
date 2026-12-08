using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WeatherProxy.Exceptions;

namespace WeatherProxy.Filters;


public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var ex = context.Exception;

        switch (ex)
        {
            case HttpRequestException httpEx:
                _logger.LogError(httpEx, "Внешний API недоступен: {Msg}", httpEx.Message);
                context.Result = new ObjectResult(new
                {
                    error = "Внешний погодный сервис недоступен. Попробуйте позже.",
                    detail = httpEx.Message
                })
                { StatusCode = StatusCodes.Status502BadGateway };
                break;

            case TaskCanceledException tcEx when !tcEx.CancellationToken.IsCancellationRequested:
                _logger.LogError(tcEx, "Таймаут обращения к внешнему API");
                context.Result = new ObjectResult(new
                {
                    error = "Превышено время ожидания ответа от внешнего сервиса (5 с)."
                })
                { StatusCode = StatusCodes.Status502BadGateway };
                break;

            case CityNotFoundException cnf:
                _logger.LogWarning("Город не найден: {Msg}", cnf.Message);
                context.Result = new ObjectResult(new { error = cnf.Message })
                { StatusCode = StatusCodes.Status404NotFound };
                break;

            default:
                _logger.LogError(ex, "Непредвиденная ошибка");
                context.Result = new ObjectResult(new { error = "Внутренняя ошибка сервера." })
                { StatusCode = StatusCodes.Status500InternalServerError };
                break;
        }

        context.ExceptionHandled = true;
    }
}