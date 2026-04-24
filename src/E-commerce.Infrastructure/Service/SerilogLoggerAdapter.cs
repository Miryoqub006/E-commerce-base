using E_commerce.Application.Services.Interfaces.Logging;
using Microsoft.Extensions.Logging;

namespace E_commerce.Infrastructure.Service;

public class SerilogLoggerAdapter<T> : IAppLogger<T>
{
    private readonly ILogger<T> _logger;
    public SerilogLoggerAdapter(ILogger<T> logger)
    {
        _logger = logger;
    }
    public void LogError(Exception ex, string message)
    {
        _logger.LogError(ex, message);
    }

    public void LogInformation(string message)
    {
        _logger.LogInformation(message);
    }

    public void LogWarning(string message)
    {
        _logger.LogWarning(message);
    }
}
