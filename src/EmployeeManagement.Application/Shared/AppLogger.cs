using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Shared;

public sealed class AppLogger<T>(ILogger<T> logger) : IAppLogger<T>
{
    public void LogDebug(string messageTemplate, params object?[] args)
        => logger.LogDebug(messageTemplate, args);

    public void LogInformation(string messageTemplate, params object?[] args)
        => logger.LogInformation(messageTemplate, args);

    public void LogWarning(string messageTemplate, params object?[] args)
        => logger.LogWarning(messageTemplate, args);

    public void LogWarning(Exception exception, string messageTemplate, params object?[] args)
        => logger.LogWarning(exception, messageTemplate, args);

    public void LogError(string messageTemplate, params object?[] args)
        => logger.LogError(messageTemplate, args);

    public void LogError(Exception exception, string messageTemplate, params object?[] args)
        => logger.LogError(exception, messageTemplate, args);

    public void LogCritical(string messageTemplate, params object?[] args)
        => logger.LogCritical(messageTemplate, args);

    public void LogCritical(Exception exception, string messageTemplate, params object?[] args)
        => logger.LogCritical(exception, messageTemplate, args);
}
