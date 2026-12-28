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

    public TextFilterResult ProcessFile(string path) =>
        ProcessFile(path, progress: null);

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

    private string ProcessSmallFile(TextReader reader) =>
        _pipeline.Apply(reader.ReadToEnd());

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

    private static long CountChars(IReadOnlyList<string> batch)
    {
        long total = 0;
        foreach (var chunk in batch)
        {
            total += chunk.Length;
        }

        return total;
    }

    private static void ReportProgress(IProgress<int>? progress, long processedChars, long fileLength)
    {
        if (progress is null || fileLength <= 0)
        {
            return;
        }

        var percent = (int)Math.Min(99, processedChars * 100 / fileLength);
        progress.Report(percent);
    }

    private int GetBatchSize() =>
        _options.UseParallel ? Math.Max(1, _options.MaxDegreeOfParallelism) : 1;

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
