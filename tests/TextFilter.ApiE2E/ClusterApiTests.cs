namespace TextFilter.ApiE2E;

public sealed class ClusterApiTests : IDisposable
{
    private readonly ApiClient _api = new();

    [Fact]
    public async Task StatusReportsAtLeastOneRunningWorker()
    {
        var status = await _api.GetAsync<ClusterStatus>("api/status");

        Assert.True(status.RunningWorkers >= 1);
        Assert.Contains(status.Workers, worker => worker.State == "running");
    }

    [Fact]
    public async Task RulesExposeTheDefaultPipeline()
    {
        var rules = await _api.GetAsync<List<FilterRule>>("api/rules");

        Assert.Contains(rules, rule => rule.Type == "vowelInMiddle" && rule.Enabled);
        Assert.Contains(rules, rule => rule.Type == "minimumLength" && rule.Enabled);
        Assert.Contains(rules, rule => rule.Type == "containsLetter" && rule.Enabled);
    }

    public void Dispose() => _api.Dispose();
}
