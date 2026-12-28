namespace TextFilter.Core.Logging;

internal interface IAppLogger
{
    void Trace(string message);

    void Error(Exception exception, string message);
}
