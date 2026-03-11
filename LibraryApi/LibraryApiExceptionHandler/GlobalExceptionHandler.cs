using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LibraryApi.LibraryApiExceptionHandler;

public class GlobalExceptionHandler : IExceptionHandler
{
    public readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(
            $"An error occurred while processing your request: {exception.Message}");

        var problemDetails = new ProblemDetails
        {
            Detail = exception.Message,
            Title = exception.GetType().Name,
            Instance = httpContext.Request.Path
        };

        switch (exception)
        {
            case BookNotFoundException :
                problemDetails.Status = (int)HttpStatusCode.NotFound;
                
                break;
            case BadRequestException :
                problemDetails.Status = (int)HttpStatusCode.BadRequest;
                break;

            default:
                problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                problemDetails.Title = "Internal Server Error";
                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}