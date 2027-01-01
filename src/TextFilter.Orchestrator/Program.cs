using Microsoft.AspNetCore.Http.Features;
using TextFilter.Contracts;
using TextFilter.Core.Rules;
using TextFilter.Messaging;
using TextFilter.Orchestrator;

const long MaxUploadBytes = 2L * 1024 * 1024 * 1024;

var builder = WebApplication.CreateBuilder(args);
var rabbitUri = RequiredSetting.Read(builder.Configuration, "RABBITMQ_URI");
var bus = RabbitConnector.Connect(rabbitUri);
var instanceId = Environment.GetEnvironmentVariable("HOSTNAME") ?? "orchestrator";

builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = MaxUploadBytes);
builder.Services.Configure<FormOptions>(ConfigureForms);
builder.Services.AddSignalR();
builder.Services.AddHttpClient();
builder.Services.AddSingleton(bus);
builder.Services.AddSingleton(new EventPublisher(bus, "orchestrator", instanceId));
builder.Services.AddSingleton<RuleStore>();
builder.Services.AddSingleton<JobCoordinator>();
builder.Services.AddSingleton<DockerWorkerScaler>();
builder.Services.AddSingleton<StatusService>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<DockerWorkerScaler>());
builder.Services.AddHostedService<ResultConsumer>();
builder.Services.AddHostedService<StatusBroadcaster>();

var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/status", (StatusService status, CancellationToken ct) => status.GetAsync(ct));
app.MapGet("/api/rules", (RuleStore store) => RuleMapper.ToDtos(store.Get()));
app.MapPut("/api/rules", SaveRules);
app.MapPost("/api/rules/preview", PreviewRules);
app.MapPost("/api/jobs", StartJob);
app.MapGet("/api/jobs/{jobId}", GetJob);
app.MapGet("/api/jobs/{jobId}/output", GetJobOutput);
app.MapHub<StatusHub>("/hubs/status");
await app.RunAsync();

static void ConfigureForms(FormOptions options)
{
    options.MultipartBodyLengthLimit = MaxUploadBytes;
    options.ValueLengthLimit = int.MaxValue;
    options.MemoryBufferThreshold = 64 * 1024;
}

static IResult SaveRules(List<FilterRuleDto> rules, RuleStore store)
{
    try
    {
        var saved = store.Save(RuleMapper.ToRules(rules));
        return Results.Ok(RuleMapper.ToDtos(saved));
    }
    catch (Exception exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
}

static IResult PreviewRules(RulePreviewRequest request)
{
    try
    {
        var rules = request.Rules ?? [];
        var output = RuleStore.Preview(request.Text, RuleMapper.ToRules(rules));
        return Results.Ok(new RulePreviewResponse { Output = output });
    }
    catch (Exception exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
}

static async Task<IResult> StartJob(HttpRequest request, JobCoordinator jobs)
{
    var file = await ReadUpload(request);
    if (file is null)
    {
        return Results.BadRequest(new { error = "A text file is required." });
    }

    var job = jobs.CreateQueued();
    await JobCoordinator.SaveUploadAsync(job, file);
    jobs.Begin(job);
    return Results.Ok(JobCoordinator.ToStatus(job));
}

static IResult GetJob(string jobId, JobCoordinator jobs)
{
    var job = jobs.Get(jobId);
    return job is null ? Results.NotFound() : Results.Ok(job);
}

static IResult GetJobOutput(string jobId, JobCoordinator jobs)
{
    var path = jobs.OutputPath(jobId);
    return path is null
        ? Results.NotFound()
        : Results.File(path, "text/plain", "filtered.txt");
}

static async Task<IFormFile?> ReadUpload(HttpRequest request)
{
    if (!request.HasFormContentType)
    {
        return null;
    }

    try
    {
        var form = await request.ReadFormAsync();
        return form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
    }
    catch (InvalidDataException)
    {
        return null;
    }
}
