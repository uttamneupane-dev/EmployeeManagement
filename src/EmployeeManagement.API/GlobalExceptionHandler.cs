using EmployeeManagement.Application.Shared;
using Microsoft.AspNetCore.Diagnostics;

namespace EmployeeManagement.API;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is ValidationException validationException)
        {
            logger.LogWarning("Validation failed: {Errors}", validationException.Errors);

            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(
                ApiResult.Failure(validationException.Errors, ResultStatus.BadRequest),
                cancellationToken);

            return true;
        }

        return false;
    }
}
