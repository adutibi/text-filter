namespace TextFilter.Orchestrator;

internal static class UploadReader
{
    public static async Task SaveAsync(IFormFile file, string destination)
    {
        await using var input = file.OpenReadStream();
        await using var output = File.Create(destination);
        await input.CopyToAsync(output);
    }
}
