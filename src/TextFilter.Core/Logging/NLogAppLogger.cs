using NLog;

namespace TextFilter.Core.Logging;

internal sealed class NLogAppLogger : IAppLogger
{
    private readonly Logger _logger;

    internal NLogAppLogger(Logger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    internal static NLogAppLogger For<T>() =>
        new(LogManager.GetLogger(typeof(T).FullName ?? typeof(T).Name));

    internal static NLogAppLogger ForName(string name) =>
        new(LogManager.GetLogger(name));

    public void Trace(string message) => _logger.Trace(message);

    public void Error(Exception exception, string message) =>
        _logger.Error(exception, message);
}
