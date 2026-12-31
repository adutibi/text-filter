namespace TextFilter.Contracts;

public sealed class ChunkJob
{
    public string JobId { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public int ChunkCount { get; set; }

    public string Text { get; set; } = string.Empty;

    public List<FilterRuleDto> Rules { get; set; } = [];
}
