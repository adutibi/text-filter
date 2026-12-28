using TextFilter.Core;
using TextFilter.Core.Processing;

namespace TextFilter.Console;

public static class App
{
    private const string Usage = "Usage: TextFilter --path <file> [--sequential|--parallel] [--quiet]";

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        try
        {
            if (args.Any(argument => argument is "--help" or "-h"))
            {
                output.WriteLine(Usage);
                return 0;
            }

            if (!TryParseArguments(args, out var path, out var options, out var quiet, out var parseError))
            {
                error.WriteLine(parseError);
                error.WriteLine(Usage);
                return 1;
            }

            return Process(path, options, quiet, output, error);
        }
        catch (Exception)
        {
            error.WriteLine("An unexpected error occurred while processing the file.");
            return 1;
        }
    }

    private static int Process(
        string path,
        ProcessingOptions options,
        bool quiet,
        TextWriter output,
        TextWriter error)
    {
        if (quiet)
        {
            return WriteResult(TextFilterFactory.CreateDefault(options).ProcessFile(path), output, error);
        }

        var started = DateTime.Now;
        error.WriteLine($"Start time: {started:yyyy-MM-dd HH:mm:ss.fff}");
        var progress = new ConsoleProgress(error);
        var result = TextFilterFactory.CreateDefault(options).ProcessFile(path, progress);
        progress.Finish();
        WriteTiming(error, started, DateTime.Now);
        return WriteResult(result, output, error);
    }

    private static void WriteTiming(TextWriter error, DateTime started, DateTime ended)
    {
        error.WriteLine($"End time: {ended:yyyy-MM-dd HH:mm:ss.fff}");
        error.WriteLine($"Completion time: {ended - started}");
    }

    private static int WriteResult(TextFilterResult result, TextWriter output, TextWriter error)
    {
        if (!result.Succeeded)
        {
            error.WriteLine(result.Error);
            return 1;
        }

        output.WriteLine(result.Output);
        return 0;
    }

    private static bool TryParseArguments(
        string[] args,
        out string path,
        out ProcessingOptions options,
        out bool quiet,
        out string error)
    {
        path = "input.txt";
        options = new ProcessingOptions();
        quiet = false;
        error = string.Empty;

        var flags = new ArgumentFlags();
        for (var index = 0; index < args.Length; index++)
        {
            if (!TryApplyArgument(args, ref index, flags, out error))
            {
                return false;
            }
        }

        if (flags.Sequential && flags.Parallel)
        {
            error = "Use either --sequential or --parallel, not both.";
            return false;
        }

        path = flags.Path ?? "input.txt";
        options = BuildOptions(flags);
        quiet = flags.Quiet;
        return true;
    }

    private static bool TryApplyArgument(
        string[] args,
        ref int index,
        ArgumentFlags flags,
        out string error)
    {
        error = string.Empty;
        var argument = args[index];

        if (TryApplyFlag(argument, flags))
        {
            return true;
        }

        if (argument.Equals("--path", StringComparison.OrdinalIgnoreCase))
        {
            return TrySetNamedPath(args, ref index, flags, out error);
        }

        error = argument.StartsWith('-')
            ? $"Unknown option: {argument}"
            : "Provide the file path with --path <file>.";
        return false;
    }

    private static bool TryApplyFlag(string argument, ArgumentFlags flags)
    {
        if (argument.Equals("--sequential", StringComparison.OrdinalIgnoreCase))
        {
            flags.Sequential = true;
            return true;
        }

        if (argument.Equals("--parallel", StringComparison.OrdinalIgnoreCase))
        {
            flags.Parallel = true;
            return true;
        }

        if (argument.Equals("--quiet", StringComparison.OrdinalIgnoreCase))
        {
            flags.Quiet = true;
            return true;
        }

        return false;
    }

    private static bool TrySetNamedPath(
        string[] args,
        ref int index,
        ArgumentFlags flags,
        out string error)
    {
        error = string.Empty;
        if (flags.Path is not null)
        {
            error = "Only one input path can be provided.";
            return false;
        }

        if (index + 1 >= args.Length || args[index + 1].StartsWith('-'))
        {
            error = "Option --path requires a file path.";
            return false;
        }

        index++;
        flags.Path = args[index];
        return true;
    }

    private static ProcessingOptions BuildOptions(ArgumentFlags flags) =>
        new()
        {
            UseParallel = !flags.Sequential,
            LargeFileThresholdBytes = flags.Parallel ? 0 : 1 * 1024 * 1024
        };

    private sealed class ArgumentFlags
    {
        public bool Sequential { get; set; }

        public bool Parallel { get; set; }

        public bool Quiet { get; set; }

        public string? Path { get; set; }
    }
}
