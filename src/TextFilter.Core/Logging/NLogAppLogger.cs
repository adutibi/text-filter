using NLog;

namespace TextFilter.Core.Logging;

internal sealed class NLogAppLogger : IAppLogger
{
    private readonly Logger _logger;

    /// <summary>Creates a logger wrapper around an NLog logger.</summary>
    /// <param name="logger">The NLog logger that receives trace and error messages.</param>
    internal NLogAppLogger(Logger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Creates a logger named after the supplied type.</summary>
    internal static NLogAppLogger For<T>() =>
        new(LogManager.GetLogger(typeof(T).FullName ?? typeof(T).Name));

    /// <summary>Creates a logger with the supplied name.</summary>
    /// <param name="name">The logger name used by NLog.</param>
    internal static NLogAppLogger ForName(string name) =>
        new(LogManager.GetLogger(name));

    /// <summary>Writes a trace message for method start, finish, or similar detail.</summary>
    /// <param name="message">The trace text to record.</param>
    public void Trace(string message) => _logger.Trace(message);

    /// <summary>Writes an error with the exception that caused it.</summary>
    /// <param name="exception">The exception that was caught.</param>
    /// <param name="message">The error text to record.</param>
    public void Error(Exception exception, string message) =>
        _logger.Error(exception, message);
}
