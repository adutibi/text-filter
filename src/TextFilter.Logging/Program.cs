using TextFilter.Logging;
using TextFilter.Messaging;

var builder = WebApplication.CreateBuilder(args);
var rabbitUri = builder.Configuration["RABBITMQ_URI"] ?? "amqp://guest:guest@localhost:5672";
var bus = RabbitConnector.Connect(rabbitUri);

builder.Services.AddSingleton(bus);
builder.Services.AddSingleton<StatsStore>();
builder.Services.AddHostedService<LoggingConsumer>();

var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/stats", (StatsStore store) => store.Snapshot());
app.Run();
