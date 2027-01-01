using TextFilter.Core;
using TextFilter.Core.Processing;

namespace TextFilter.Console;

public static class App
{
    private const string Usage = "Usage: TextFilter --path <file> [--sequential|--parallel] [--quiet]";

    /// <summary>Parses arguments, filters the file, and writes the result or an error.</summary>
    /// <param name="args">The command-line arguments supplied to the host.</param>
    /// <param name="output">The writer that receives surviving words.</param>
    /// <param name="error">The writer that receives usage, progress, and error text.</param>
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

    /// <summary>Filters the file and writes progress unless quiet mode is enabled.</summary>
    /// <param name="path">The path of the file to filter.</param>
    /// <param name="options">Chunking and parallelism settings for the run.</param>
    /// <param name="quiet">True when progress and timing should be hidden.</param>
    /// <param name="output">The writer that receives surviving words.</param>
    /// <param name="error">The writer that receives progress, timing, and error text.</param>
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

    /// <summary>Writes the end time and elapsed duration of the run.</summary>
    /// <param name="error">The writer that receives the timing lines.</param>
    /// <param name="started">The time processing began.</param>
    /// <param name="ended">The time processing finished.</param>
    private static void WriteTiming(TextWriter error, DateTime started, DateTime ended)
    {
        error.WriteLine($"End time: {ended:yyyy-MM-dd HH:mm:ss.fff}");
        error.WriteLine($"Completion time: {ended - started}");
    }

    /// <summary>Writes surviving words to output, or the error message to error.</summary>
    /// <param name="result">The filter result to print.</param>
    /// <param name="output">The writer that receives surviving words.</param>
    /// <param name="error">The writer that receives the error message.</param>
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

    /// <summary>Reads command-line arguments into a path, options, and quiet flag.</summary>
    /// <param name="args">The command-line arguments supplied to the host.</param>
    /// <param name="path">The file path to process. Defaults to input.txt.</param>
    /// <param name="options">The processing options built from the flags.</param>
    /// <param name="quiet">True when --quiet was supplied.</param>
    /// <param name="error">The parse error message when the arguments are invalid.</param>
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

    /// <summary>Applies one command-line argument to the collected flags.</summary>
    /// <param name="args">The command-line arguments supplied to the host.</param>
    /// <param name="index">The current argument index, advanced when --path consumes a value.</param>
    /// <param name="flags">The flags collected so far.</param>
    /// <param name="error">The parse error message when the argument is invalid.</param>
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

    /// <summary>Sets sequential, parallel, or quiet when the argument is one of those flags.</summary>
    /// <param name="argument">The current command-line argument.</param>
    /// <param name="flags">The flags collected so far.</param>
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

    /// <summary>Reads the value that follows --path and stores it as the input file.</summary>
    /// <param name="args">The command-line arguments supplied to the host.</param>
    /// <param name="index">The index of --path, advanced to the path value on success.</param>
    /// <param name="flags">The flags collected so far.</param>
    /// <param name="error">The parse error message when the path value is missing.</param>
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

    /// <summary>Builds processing options from the sequential and parallel flags.</summary>
    /// <param name="flags">The flags collected from the command line.</param>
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
