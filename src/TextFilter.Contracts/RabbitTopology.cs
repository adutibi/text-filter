namespace TextFilter.Contracts;

public static class RabbitTopology
{
    public const string WorkExchange = "textfilter.work";
    public const string ResultExchange = "textfilter.results";
    public const string EventExchange = "textfilter.events";

    public const string ChunkQueue = "filter.chunks";
    public const string ResultQueue = "orchestrator.results";
    public const string LoggingQueue = "logging.events";

    public const string ChunkRoutingKey = "chunk";
    public const string ResultRoutingKey = "result";
}
