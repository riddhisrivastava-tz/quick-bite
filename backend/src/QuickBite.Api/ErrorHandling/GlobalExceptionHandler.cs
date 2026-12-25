using Microsoft.AspNetCore.Diagnostics;
using QuickBite.Domain.Common;

namespace QuickBite.Api.ErrorHandling;

/// <summary>The one place where exceptions become HTTP responses, so controllers need no try/catch.</summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, detail) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ConflictException => (StatusCodes.Status409Conflict, exception.Message),
            BusinessRuleException => (StatusCodes.Status422UnprocessableEntity, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Something went wrong on our side. Please try again later.")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            // The full story goes to the log. The caller only gets the safe message above.
            logger.LogError(exception, "Unexpected error on {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }

        await Results.Problem(detail, statusCode: status).ExecuteAsync(httpContext);
        return true;
    }
}
