namespace TextFilter.Console;

internal sealed class ConsoleProgress : IProgress<int>
{
    private readonly TextWriter _error;
    private int _lastPercent = -1;
    private bool _started;

    /// <summary>Creates a progress writer that draws a bar on the error stream.</summary>
    /// <param name="error">The writer that receives the progress bar.</param>
    internal ConsoleProgress(TextWriter error)
    {
        _error = error ?? throw new ArgumentNullException(nameof(error));
    }

    /// <summary>Redraws the progress bar when the percentage changes.</summary>
    /// <param name="value">The current progress from 0 to 100.</param>
    public void Report(int value)
    {
        var percent = Math.Clamp(value, 0, 100);
        if (percent == _lastPercent)
        {
            return;
        }

        _lastPercent = percent;
        _started = true;
        var filled = percent / 5;
        _error.Write($"\r[{new string('#', filled)}{new string('-', 20 - filled)}] {percent,3}%");
        if (percent >= 100)
        {
            _error.WriteLine();
        }
    }

    /// <summary>Ends the progress line when processing stopped before 100 percent.</summary>
    internal void Finish()
    {
        if (_started && _lastPercent < 100)
        {
            _error.WriteLine();
        }
    }
}
