using TextFilter.Core.Logging;
using TextFilter.Core.Processing;

namespace TextFilter.Core.Facades;

internal sealed class TextFilterFacade : ITextFilterFacade
{
    private readonly ITextProcessor _processor;
    private readonly IAppLogger _logger;

    /// <summary>Creates a facade that delegates filtering to the processor.</summary>
    /// <param name="processor">The processor that performs text and file filtering.</param>
    /// <param name="logger">Optional logger. Uses the facade logger when omitted.</param>
    internal TextFilterFacade(ITextProcessor processor, IAppLogger? logger = null)
    {
        _processor = processor ?? throw new ArgumentNullException(nameof(processor));
        _logger = logger ?? NLogAppLogger.For<TextFilterFacade>();
    }

    /// <summary>Filters the supplied text and returns the surviving words.</summary>
    /// <param name="input">The text to filter.</param>
    public TextFilterResult ProcessText(string input)
    {
        try
        {
            _logger.Trace("Facade starting text processing.");
            return _processor.ProcessText(input);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, "Facade failed while processing input text.");
            return TextFilterResult.Failure("Unable to filter the input text.");
        }
        finally
        {
            _logger.Trace("Facade finished text processing.");
        }
    }

    /// <summary>Reads a file, filters its contents, and returns the surviving words.</summary>
    /// <param name="path">The path of the file to read.</param>
    public TextFilterResult ProcessFile(string path) =>
        ProcessFile(path, progress: null);

    /// <summary>Reads a file, filters its contents, and reports progress while large files are processed.</summary>
    /// <param name="path">The path of the file to read.</param>
    /// <param name="progress">Optional progress sink that receives values from 0 to 100.</param>
    public TextFilterResult ProcessFile(string path, IProgress<int>? progress)
    {
        try
        {
            _logger.Trace($"Facade starting file processing for '{path}'.");
            return _processor.ProcessFile(path, progress);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, $"Facade failed while processing '{path}'.");
            return TextFilterResult.Failure("Unable to filter the input file.");
        }
        finally
        {
            _logger.Trace($"Facade finished file processing for '{path}'.");
        }
    }
}
