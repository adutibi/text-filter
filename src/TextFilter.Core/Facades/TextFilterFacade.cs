using TextFilter.Core.Logging;
using TextFilter.Core.Processing;

namespace TextFilter.Core.Facades;

internal sealed class TextFilterFacade : ITextFilterFacade
{
    private readonly ITextProcessor _processor;
    private readonly IAppLogger _logger;

    internal TextFilterFacade(ITextProcessor processor, IAppLogger? logger = null)
    {
        _processor = processor ?? throw new ArgumentNullException(nameof(processor));
        _logger = logger ?? NLogAppLogger.For<TextFilterFacade>();
    }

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

    public TextFilterResult ProcessFile(string path) =>
        ProcessFile(path, progress: null);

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
