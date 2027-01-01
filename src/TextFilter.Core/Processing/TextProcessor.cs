using TextFilter.Core.Filtering;
using TextFilter.Core.IO;
using TextFilter.Core.Logging;

namespace TextFilter.Core.Processing;

internal sealed class TextProcessor : ITextProcessor
{
    private readonly IFilterPipeline _pipeline;
    private readonly ITextFileReader _fileReader;
    private readonly IChunkReader _chunkReader;
    private readonly ProcessingOptions _options;
    private readonly IAppLogger _logger;

    /// <summary>Creates a processor that filters text and files through the supplied pipeline.</summary>
    /// <param name="pipeline">The filter pipeline applied to text and file chunks.</param>
    /// <param name="fileReader">Optional file reader. Uses the default reader when omitted.</param>
    /// <param name="chunkReader">Optional chunk reader. Uses the default reader when omitted.</param>
    /// <param name="options">Optional chunking and parallelism settings. Uses defaults when omitted.</param>
    /// <param name="logger">Optional logger. Uses the processor logger when omitted.</param>
    internal TextProcessor(
        IFilterPipeline pipeline,
        ITextFileReader? fileReader = null,
        IChunkReader? chunkReader = null,
        ProcessingOptions? options = null,
        IAppLogger? logger = null)
    {
        _pipeline = pipeline ?? throw new ArgumentNullException(nameof(pipeline));
        _fileReader = fileReader ?? new TextFileReader();
        _chunkReader = chunkReader ?? new ChunkReader();
        _options = options ?? new ProcessingOptions();
        _logger = logger ?? NLogAppLogger.For<TextProcessor>();
    }

    /// <summary>Filters the supplied text and returns the surviving words.</summary>
    /// <param name="input">The text to filter.</param>
    public TextFilterResult ProcessText(string input)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(input);
            var output = _pipeline.Apply(input);
            _logger.Trace("Processor finished filtering the input text.");
            return TextFilterResult.Success(output);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, "Processor failed while filtering the input text.");
            return TextFilterResult.Failure("Unable to filter the input text.");
        }
        finally
        {
            _logger.Trace("Processor completed ProcessText.");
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
            progress?.Report(0);
            using var file = _fileReader.Open(path);
            var output = file.Length >= _options.LargeFileThresholdBytes
                ? ProcessLargeFile(file.Reader, file.Length, progress)
                : ProcessSmallFile(file.Reader);
            progress?.Report(100);
            return TextFilterResult.Success(output);
        }
        catch (FileAccessException exception)
        {
            _logger.Error(exception, exception.Message);
            return TextFilterResult.Failure(exception.Message);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, $"Processor failed while filtering '{path}'.");
            return TextFilterResult.Failure("Unable to filter the input file.");
        }
        finally
        {
            _logger.Trace($"Processor completed ProcessFile for '{path}'.");
        }
    }

    /// <summary>Reads the whole file and applies the filter pipeline once.</summary>
    /// <param name="reader">The reader for a file below the large-file threshold.</param>
    private string ProcessSmallFile(TextReader reader) =>
        _pipeline.Apply(reader.ReadToEnd());

    /// <summary>Filters a large file in whitespace-aligned chunks and joins the survivors.</summary>
    /// <param name="reader">The reader for a file at or above the large-file threshold.</param>
    /// <param name="fileLength">The file size in bytes, used to calculate progress.</param>
    /// <param name="progress">Optional progress sink that receives values from 0 to 100.</param>
    private string ProcessLargeFile(TextReader reader, long fileLength, IProgress<int>? progress)
    {
        var survivors = new List<string>();
        var batchSize = GetBatchSize();
        var batch = new List<string>(batchSize);
        long processedChars = 0;

        foreach (var chunk in _chunkReader.ReadChunks(reader, _options.ChunkSizeChars))
        {
            batch.Add(chunk);
            if (batch.Count < batchSize)
            {
                continue;
            }

            survivors.AddRange(FilterChunkBatch(batch));
            processedChars += CountChars(batch);
            ReportProgress(progress, processedChars, fileLength);
            batch.Clear();
        }

        if (batch.Count > 0)
        {
            survivors.AddRange(FilterChunkBatch(batch));
        }

        return string.Join(" ", survivors);
    }

    /// <summary>Adds the character counts of every chunk in the batch.</summary>
    /// <param name="batch">The chunks whose lengths should be totalled.</param>
    private static long CountChars(IReadOnlyList<string> batch)
    {
        long total = 0;
        foreach (var chunk in batch)
        {
            total += chunk.Length;
        }

        return total;
    }

    /// <summary>Reports large-file progress as a percentage below 100 until processing finishes.</summary>
    /// <param name="progress">Optional progress sink that receives values from 0 to 100.</param>
    /// <param name="processedChars">The number of characters filtered so far.</param>
    /// <param name="fileLength">The file size in bytes, used as the progress total.</param>
    private static void ReportProgress(IProgress<int>? progress, long processedChars, long fileLength)
    {
        if (progress is null || fileLength <= 0)
        {
            return;
        }

        var percent = (int)Math.Min(99, processedChars * 100 / fileLength);
        progress.Report(percent);
    }

    /// <summary>Returns how many chunks to filter together in one round.</summary>
    private int GetBatchSize() =>
        _options.UseParallel ? Math.Max(1, _options.MaxDegreeOfParallelism) : 1;

    /// <summary>Filters a batch of chunks and drops empty results.</summary>
    /// <param name="batch">The chunks to filter in the current round.</param>
    private IEnumerable<string> FilterChunkBatch(IReadOnlyList<string> batch)
    {
        try
        {
            var filtered = FilterBatchCore(batch);
            return filtered.Where(chunk => !string.IsNullOrEmpty(chunk));
        }
        catch (Exception exception)
        {
            _logger.Error(exception, "Processor failed while filtering a chunk batch.");
            throw;
        }
        finally
        {
            _logger.Trace("Processor finished filtering a chunk batch.");
        }
    }

    /// <summary>Applies the pipeline to each chunk, in parallel when that option is enabled.</summary>
    /// <param name="batch">The chunks to filter in the current round.</param>
    private string[] FilterBatchCore(IReadOnlyList<string> batch)
    {
        var filtered = new string[batch.Count];
        if (_options.UseParallel && batch.Count > 1)
        {
            Parallel.For(
                0,
                batch.Count,
                new ParallelOptions { MaxDegreeOfParallelism = _options.MaxDegreeOfParallelism },
                index => filtered[index] = _pipeline.Apply(batch[index]));
            return filtered;
        }

        for (var index = 0; index < batch.Count; index++)
        {
            filtered[index] = _pipeline.Apply(batch[index]);
        }

        return filtered;
    }
}
