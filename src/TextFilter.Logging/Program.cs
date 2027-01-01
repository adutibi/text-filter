using TextFilter.Logging;
using TextFilter.Messaging;

var builder = WebApplication.CreateBuilder(args);
var rabbitUri = RequiredSetting(builder.Configuration, "RABBITMQ_URI");
var bus = RabbitConnector.Connect(rabbitUri);

builder.Services.AddSingleton(bus);
builder.Services.AddSingleton<StatsStore>();
builder.Services.AddHostedService<LoggingConsumer>();

var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/stats", (StatsStore store) => store.Snapshot());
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
