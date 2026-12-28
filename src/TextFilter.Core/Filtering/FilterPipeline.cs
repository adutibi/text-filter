using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class FilterPipeline : IFilterPipeline
{
    private readonly IReadOnlyList<ITextFilter> _filters;
    private readonly IAppLogger _logger;

    internal FilterPipeline(IEnumerable<ITextFilter> filters, IAppLogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(filters);
        _filters = filters.ToArray();
        _logger = logger ?? NLogAppLogger.For<FilterPipeline>();
    }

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
