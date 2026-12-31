namespace TextFilter.Contracts;

public sealed class ServiceFailureDto
{
    public string Service { get; set; } = string.Empty;

    public string InstanceId { get; set; } = string.Empty;

    public int Failures { get; set; }

    public string? LastError { get; set; }

    public DateTimeOffset? LastFailure { get; set; }
}
