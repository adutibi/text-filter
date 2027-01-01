using TextFilter.Core.Facades;
using TextFilter.Core.Filtering;
using TextFilter.Core.IO;
using TextFilter.Core.Logging;
using TextFilter.Core.Processing;

namespace TextFilter.Core;

public static class TextFilterFactory
{
    /// <summary>Creates the default facade with the three assignment filters.</summary>
    /// <param name="options">Optional chunking and parallelism settings. Uses defaults when omitted.</param>
    public static ITextFilterFacade CreateDefault(ProcessingOptions? options = null)
    {
        try
        {
            return CreateDefaultCore(options ?? new ProcessingOptions());
        }
        catch (Exception exception)
        {
            var logger = NLogAppLogger.ForName("TextFilter.Core.TextFilterFactory");
            logger.Error(exception, "Factory failed while creating the default text filter.");
            throw;
        }
    }

    /// <summary>Builds the default filter pipeline, processor, and facade.</summary>
    /// <param name="options">Chunking and parallelism settings for file processing.</param>
    private static ITextFilterFacade CreateDefaultCore(ProcessingOptions options)
    {
        var tokenizer = new WordTokenizer();
        var filters = new ITextFilter[]
        {
            new VowelInMiddleFilter(tokenizer),
            new MinimumLengthFilter(tokenizer: tokenizer),
            new ContainsLetterFilter(tokenizer: tokenizer)
        };

        var pipeline = new FilterPipeline(filters);
        var processor = new TextProcessor(
            pipeline,
            new TextFileReader(),
            new ChunkReader(),
            options);

        return new TextFilterFacade(processor);
    }
}
