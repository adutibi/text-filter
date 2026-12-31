using System.Net;
using System.Net.Http.Json;

namespace TextFilter.ApiE2E;

public sealed class JobApiTests : IDisposable
{
    private readonly ApiClient _api = new();

    [Fact]
    public async Task MissingFileIsRejected()
    {
        using var body = new MultipartFormDataContent();
        body.Add(new StringContent("no-file"), "note");
        using var response = await _api.Http.PostAsync("api/jobs", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UnknownJobReturnsNotFound()
    {
        using var response = await _api.Http.GetAsync("api/jobs/missing-job");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SmallFileIsFilteredAndStatsAreReturned()
    {
        using var submitted = await _api.PostFileAsync(
            "api/jobs",
            "sample.txt",
            "clean what the sky rhythm");
        submitted.EnsureSuccessStatusCode();
        var created = await submitted.Content.ReadFromJsonAsync<JobStatus>();
        Assert.False(string.IsNullOrWhiteSpace(created?.JobId));

        var job = await _api.WaitForJobAsync(created!.JobId);

        Assert.Equal("completed", job.State);
        Assert.Equal("sky", job.Output);
        Assert.True(job.OutputReady);
        Assert.NotNull(job.Stats);
        Assert.True(job.Stats!.InputTokens >= 5);
        Assert.Equal(1, job.Stats.OutputTokens);
        Assert.True(job.Stats.PeakWorkers >= 1);
        Assert.True(job.Stats.ChunkCount >= 1);
        Assert.True(job.CompletedChunks == job.ChunkCount);
    }

    public void Dispose() => _api.Dispose();
}
