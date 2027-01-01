namespace TextFilter.Orchestrator;

internal sealed class ScalerOptions
{
    public bool Enabled { get; init; }

    public string Endpoint { get; init; } = string.Empty;

    public string Image { get; init; } = "textfilter-filter-worker:latest";

    public string Network { get; init; } = "textfilter_default";

    public string RabbitUri { get; init; } = string.Empty;

    public int MinWorkers { get; init; } = 1;

    public int MaxWorkers { get; init; } = 8;

    public int ChunksPerWorker { get; init; } = 2;

    public static ScalerOptions From(IConfiguration configuration) =>
        new()
        {
            Enabled = ReadBool(configuration, "DOCKER_ENABLED", false),
            Endpoint = RequiredSetting.Read(configuration, "DOCKER_ENDPOINT"),
            Image = configuration["WORKER_IMAGE"] ?? "textfilter-filter-worker:latest",
            Network = configuration["WORKER_NETWORK"] ?? "textfilter_default",
            RabbitUri = RequiredSetting.Read(configuration, "RABBITMQ_URI"),
            MinWorkers = ReadInt(configuration, "WORKER_MIN", 1),
            MaxWorkers = ReadInt(configuration, "WORKER_MAX", 8),
            ChunksPerWorker = ReadInt(configuration, "CHUNKS_PER_WORKER", 2)
        };

    private static bool ReadBool(IConfiguration configuration, string name, bool fallback) =>
        bool.TryParse(configuration[name], out var value) ? value : fallback;

    private static int ReadInt(IConfiguration configuration, string name, int fallback) =>
        int.TryParse(configuration[name], out var value) && value > 0 ? value : fallback;
}
