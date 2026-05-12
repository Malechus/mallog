using Xunit;
using Mallog.Sinks;

namespace Mallog.Tests.Sinks;

public class FileSinkTests : IDisposable
{
    private readonly string _tempFile = Path.Combine(Path.GetTempPath(), $"mallog-test-{Guid.NewGuid()}.log");

    [Fact]
    public void FileSink_WritesEntryToFile()
    {
        using var sink = new FileSink(_tempFile);
        var entry = new LogEntry(LogLevel.Info, "file test", DateTimeOffset.Now);

        sink.Write(entry);

        var lines = File.ReadAllLines(_tempFile);
        Assert.Single(lines);
        Assert.Contains("file test", lines[0]);
    }

    [Fact]
    public void FileSink_AppendsMultipleEntries()
    {
        using var sink = new FileSink(_tempFile);
        sink.Write(new LogEntry(LogLevel.Info, "first", DateTimeOffset.Now));
        sink.Write(new LogEntry(LogLevel.Warning, "second", DateTimeOffset.Now));

        var lines = File.ReadAllLines(_tempFile);
        Assert.Equal(2, lines.Length);
    }

    [Fact]
    public void FileSink_CreatesDirectory_IfMissing()
    {
        var nestedPath = Path.Combine(Path.GetTempPath(), $"mallog-{Guid.NewGuid()}", "sub", "app.log");
        try
        {
            using var sink = new FileSink(nestedPath);
            sink.Write(new LogEntry(LogLevel.Debug, "nested", DateTimeOffset.Now));
            Assert.True(File.Exists(nestedPath));
        }
        finally
        {
            var dir = Path.GetDirectoryName(Path.GetDirectoryName(nestedPath))!;
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void FileSink_AcceptsCustomFormatter()
    {
        using var sink = new FileSink(_tempFile, e => $"CUSTOM:{e.Message}");
        sink.Write(new LogEntry(LogLevel.Info, "formatted", DateTimeOffset.Now));

        var content = File.ReadAllText(_tempFile);
        Assert.StartsWith("CUSTOM:formatted", content.Trim());
    }

    [Fact]
    public void FileSink_ThrowsAfterDispose()
    {
        var sink = new FileSink(_tempFile);
        sink.Dispose();

        Assert.Throws<ObjectDisposedException>(() =>
            sink.Write(new LogEntry(LogLevel.Info, "after dispose", DateTimeOffset.Now)));
    }

    public void Dispose()
    {
        if (File.Exists(_tempFile)) File.Delete(_tempFile);
    }
}
