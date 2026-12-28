using System.Security.AccessControl;
using System.Security.Principal;
using TextFilter.Core;
using TextFilter.Core.Processing;

namespace TextFilter.Tests;

public class TextFilterFacadeFileTests
{
    [Fact]
    public void ProcessFile_WhenFileDoesNotExist_ReturnsFailure()
    {
        var path = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.txt");

        var result = TextFilterFactory.CreateDefault().ProcessFile(path);

        Assert.False(result.Succeeded);
        Assert.StartsWith("File not found:", result.Error);
    }

    [Fact]
    public void ProcessFile_WhenFileExists_ReturnsFilteredText()
    {
        var path = Path.Combine(Path.GetTempPath(), $"text-filter-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, "Hello, currently the sky");
        try
        {
            var result = TextFilterFactory.CreateDefault().ProcessFile(path);

            Assert.True(result.Succeeded);
            Assert.Equal("Hello, sky", result.Output);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ProcessFile_WhenPathIsDirectory_ReturnsFailure()
    {
        var result = TextFilterFactory.CreateDefault().ProcessFile(Path.GetTempPath());

        Assert.False(result.Succeeded);
        Assert.StartsWith("Path is a directory:", result.Error);
    }

    [Fact]
    public void ProcessFile_WhenFileIsLocked_ReturnsFailure()
    {
        var path = Path.Combine(Path.GetTempPath(), $"locked-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, "why sky");
        try
        {
            using var locked = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            var result = TextFilterFactory.CreateDefault().ProcessFile(path);

            Assert.False(result.Succeeded);
            Assert.StartsWith("File is in use:", result.Error);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ProcessFile_WhenFileIsEmpty_ReturnsEmptyOutput()
    {
        var path = Path.Combine(Path.GetTempPath(), $"empty-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, string.Empty);
        try
        {
            var result = TextFilterFactory.CreateDefault().ProcessFile(path);

            Assert.True(result.Succeeded);
            Assert.Equal(string.Empty, result.Output);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ProcessFile_WhenFileIsLarge_ReturnsFilteredText()
    {
        var path = Path.Combine(Path.GetTempPath(), $"large-{Guid.NewGuid():N}.txt");
        var content = string.Join(" ", Enumerable.Repeat("sky clean", 2000));
        File.WriteAllText(path, content);
        try
        {
            var options = new ProcessingOptions
            {
                LargeFileThresholdBytes = 0,
                ChunkSizeChars = 64,
                UseParallel = true
            };
            var result = TextFilterFactory.CreateDefault(options).ProcessFile(path);

            Assert.True(result.Succeeded);
            Assert.Equal(2000, result.Output.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length);
            Assert.DoesNotContain("clean", result.Output);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ProcessFile_WhenProgressIsRequested_ReportsCompletion()
    {
        var path = Path.Combine(Path.GetTempPath(), $"progress-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, string.Join(" ", Enumerable.Repeat("sky clean", 200)));
        try
        {
            var reported = new List<int>();
            var options = new ProcessingOptions
            {
                LargeFileThresholdBytes = 0,
                ChunkSizeChars = 64,
                UseParallel = true
            };
            var result = TextFilterFactory.CreateDefault(options).ProcessFile(path, new RecordingProgress(reported));

            Assert.True(result.Succeeded);
            Assert.Equal(0, reported[0]);
            Assert.Equal(100, reported[^1]);
            Assert.True(reported.SequenceEqual(reported.OrderBy(value => value)));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ProcessFile_WhenSequentialAndParallel_ReturnTheSameText()
    {
        var path = Path.Combine(Path.GetTempPath(), $"modes-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, "Alice clean sky why cry the");
        try
        {
            var sequential = ProcessWithMode(path, useParallel: false);
            var parallel = ProcessWithMode(path, useParallel: true);

            Assert.True(sequential.Succeeded);
            Assert.Equal("sky why cry", sequential.Output);
            Assert.Equal(sequential.Output, parallel.Output);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ProcessFile_WhenPathIsInvalid_ReturnsFailure()
    {
        var result = TextFilterFactory.CreateDefault().ProcessFile("   ");

        Assert.False(result.Succeeded);
        Assert.StartsWith("Invalid path:", result.Error);
    }

    [Fact]
    public void ProcessFile_WhenReadAccessIsDenied_ReturnsFailure()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var path = Path.Combine(Path.GetTempPath(), $"denied-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, "why sky");
        FileSystemAccessRule? denyRule = null;
        try
        {
            denyRule = TryDenyRead(path);
            if (denyRule is null)
            {
                return;
            }

            var result = TextFilterFactory.CreateDefault().ProcessFile(path);

            Assert.False(result.Succeeded);
            Assert.StartsWith("Access denied:", result.Error);
        }
        finally
        {
            RestoreRead(path, denyRule);
            TryDelete(path);
        }
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static FileSystemAccessRule? TryDenyRead(string path)
    {
        try
        {
            var fileInfo = new FileInfo(path);
            var security = fileInfo.GetAccessControl();
            var identity = WindowsIdentity.GetCurrent().User;
            if (identity is null)
            {
                return null;
            }

            var denyRule = new FileSystemAccessRule(identity, FileSystemRights.Read, AccessControlType.Deny);
            security.AddAccessRule(denyRule);
            fileInfo.SetAccessControl(security);
            return denyRule;
        }
        catch (Exception)
        {
            return null;
        }
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static void RestoreRead(string path, FileSystemAccessRule? denyRule)
    {
        if (denyRule is null || !File.Exists(path))
        {
            return;
        }

        try
        {
            var fileInfo = new FileInfo(path);
            var security = fileInfo.GetAccessControl();
            security.RemoveAccessRule(denyRule);
            fileInfo.SetAccessControl(security);
        }
        catch (Exception)
        {
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception)
        {
        }
    }

    private sealed class RecordingProgress : IProgress<int>
    {
        private readonly List<int> _reported;

        internal RecordingProgress(List<int> reported)
        {
            _reported = reported;
        }

        public void Report(int value) => _reported.Add(value);
    }

    private static TextFilterResult ProcessWithMode(string path, bool useParallel) =>
        TextFilterFactory.CreateDefault(new ProcessingOptions
        {
            LargeFileThresholdBytes = 0,
            ChunkSizeChars = 8,
            UseParallel = useParallel,
            MaxDegreeOfParallelism = 4
        }).ProcessFile(path);
}
