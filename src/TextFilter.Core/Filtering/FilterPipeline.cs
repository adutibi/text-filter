using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class FilterPipeline : IFilterPipeline
{
    private readonly IReadOnlyList<ITextFilter> _filters;
    private readonly IAppLogger _logger;

    /// <summary>Creates a pipeline that applies the supplied filters in order.</summary>
    /// <param name="filters">The filters to run from first to last.</param>
    /// <param name="logger">Optional logger. Uses the pipeline logger when omitted.</param>
    internal FilterPipeline(IEnumerable<ITextFilter> filters, IAppLogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(filters);
        _filters = filters.ToArray();
        _logger = logger ?? NLogAppLogger.For<FilterPipeline>();
    }

    /// <summary>Applies every filter in order and returns the surviving words.</summary>
    /// <param name="input">The text to filter.</param>
    public string Apply(string input)
    {
        try
        {
            return ApplyCore(input);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, "Filter pipeline failed while applying all filters.");
            throw;
        }
        finally
        {
            _logger.Trace("Filter pipeline finished applying all filters.");
        }
    }

    /// <summary>Runs each filter on the output of the previous filter.</summary>
    /// <param name="input">The text to filter.</param>
    private string ApplyCore(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var result = input;
        foreach (var filter in _filters)
        {
            result = filter.Apply(result);
        }

        return result;
    }
}
