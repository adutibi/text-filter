using TextFilter.FilterWorker;
using TextFilter.Messaging;

var builder = WebApplication.CreateBuilder(args);
var rabbitUri = RequiredSetting(builder.Configuration, "RABBITMQ_URI");
var bus = RabbitConnector.Connect(rabbitUri);
var workerId = builder.Configuration["WORKER_ID"]
    ?? Environment.GetEnvironmentVariable("HOSTNAME")
    ?? Guid.NewGuid().ToString("N");

builder.Services.AddSingleton(bus);
builder.Services.AddSingleton(new EventPublisher(bus, "filter-worker", workerId));
builder.Services.AddSingleton<WorkerStats>();
builder.Services.AddHostedService<ChunkConsumer>();
builder.Services.AddHostedService<HeartbeatService>();

var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "ok", workerId }));
await app.RunAsync();

static string RequiredSetting(IConfiguration configuration, string name)
{
    var value = configuration[name];
    if (string.IsNullOrWhiteSpace(value))
    {
        throw new InvalidOperationException($"Configuration value '{name}' is required.");
    }

    return value;
}
