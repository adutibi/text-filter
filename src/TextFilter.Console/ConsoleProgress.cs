namespace TextFilter.Console;

internal sealed class ConsoleProgress : IProgress<int>
{
    private readonly TextWriter _error;
    private int _lastPercent = -1;
    private bool _started;

    internal ConsoleProgress(TextWriter error)
    {
        _error = error ?? throw new ArgumentNullException(nameof(error));
    }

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

    internal void Finish()
    {
        if (_started && _lastPercent < 100)
        {
            _error.WriteLine();
        }
    }
}
