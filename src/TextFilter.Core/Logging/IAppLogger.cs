namespace TextFilter.Core.Logging;

internal interface IAppLogger
{
    /// <summary>Writes a trace message for method start, finish, or similar detail.</summary>
    /// <param name="message">The trace text to record.</param>
    void Trace(string message);

    /// <summary>Writes an error with the exception that caused it.</summary>
    /// <param name="exception">The exception that was caught.</param>
    /// <param name="message">The error text to record.</param>
    void Error(Exception exception, string message);
}
