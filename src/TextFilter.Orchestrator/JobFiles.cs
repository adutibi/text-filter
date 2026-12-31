using System.Text;

namespace TextFilter.Orchestrator;

internal static class JobFiles
{
    private const int PreviewBytes = 200_000;

    public static void WriteResult(JobRecord job, int index, string output) =>
        File.WriteAllText(ResultPath(job, index), output);

    public static void Join(JobRecord job)
    {
        using var writer = new StreamWriter(job.OutputPath, false, new UTF8Encoding(false));
        var wrote = false;
        for (var index = 0; index < job.ChunkCount; index++)
        {
            wrote = AppendPart(writer, File.ReadAllText(ResultPath(job, index)), wrote);
        }
    }

    public static string? ReadPreview(JobRecord job)
    {
        if (job.State != "completed" || !File.Exists(job.OutputPath))
        {
            return null;
        }

        if (new FileInfo(job.OutputPath).Length > PreviewBytes)
        {
            return null;
        }

        return File.ReadAllText(job.OutputPath);
    }

    public static bool OutputReady(JobRecord job) =>
        job.State == "completed" && File.Exists(job.OutputPath);

    private static bool AppendPart(StreamWriter writer, string part, bool wrote)
    {
        if (string.IsNullOrWhiteSpace(part))
        {
            return wrote;
        }

        if (wrote)
        {
            writer.Write(' ');
        }

        writer.Write(part);
        return true;
    }

    private static string ResultPath(JobRecord job, int index) =>
        Path.Combine(job.ResultsDirectory, $"{index:D8}.txt");
}
