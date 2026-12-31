using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace TextFilter.ApiE2E;

internal sealed class ApiClient : IDisposable
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiClient()
    {
        var baseUrl = Environment.GetEnvironmentVariable("TEXTFILTER_BASE_URL") ?? "http://localhost:8080";
        Http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromMinutes(2)
        };
    }

    public HttpClient Http { get; }

    public Task<T> GetAsync<T>(string path) =>
        ReadAsync<T>(Http.GetAsync(path));

    public async Task<HttpResponseMessage> PostFileAsync(string path, string fileName, string contents)
    {
        using var body = new MultipartFormDataContent();
        var file = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(contents));
        file.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        body.Add(file, "file", fileName);
        return await Http.PostAsync(path, body);
    }

    public async Task<JobStatus> WaitForJobAsync(string jobId)
    {
        var deadline = DateTime.UtcNow.AddMinutes(1);
        while (DateTime.UtcNow < deadline)
        {
            var job = await GetAsync<JobStatus>($"api/jobs/{jobId}");
            if (IsFinished(job))
            {
                return job;
            }

            await Task.Delay(250);
        }

        throw new TimeoutException($"Job {jobId} did not finish.");
    }

    public void Dispose() => Http.Dispose();

    private static bool IsFinished(JobStatus job) =>
        job.State is "completed" or "failed" && job.Stats?.CompletedAt is not null;

    private static async Task<T> ReadAsync<T>(Task<HttpResponseMessage> pending)
    {
        using var response = await pending;
        response.EnsureSuccessStatusCode();
        var value = await response.Content.ReadFromJsonAsync<T>(Json);
        return value ?? throw new InvalidOperationException("The API returned an empty body.");
    }
}
