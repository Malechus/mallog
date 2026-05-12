using System.Text.Json;
using Xunit;
using Mallog.Sinks;

namespace Mallog.Tests.Sinks;

public class JsonFileSinkTests : IDisposable
{
    private readonly string _tempFile = Path.Combine(Path.GetTempPath(), $"mallog-test-{Guid.NewGuid()}.json");

    [Fact]
    public void JsonFileSink_WritesSingleEntry_ProducesValidJsonArray()
    {
        using var sink = new JsonFileSink(_tempFile);
        var entry = new LogEntry(LogLevel.Info, "hello json", DateTimeOffset.Now);

        sink.Write(entry);

        var content = File.ReadAllText(_tempFile);
        var array = JsonSerializer.Deserialize<JsonElement[]>(content);
        Assert.NotNull(array);
        Assert.Single(array);
        Assert.Equal("Info", array[0].GetProperty("level").GetString());
        Assert.Equal("hello json", array[0].GetProperty("message").GetString());
    }

    [Fact]
    public void JsonFileSink_AppendsMultipleEntries_ProducesValidJsonArray()
    {
        using var sink = new JsonFileSink(_tempFile);
        sink.Write(new LogEntry(LogLevel.Info, "first", DateTimeOffset.Now));
        sink.Write(new LogEntry(LogLevel.Warning, "second", DateTimeOffset.Now));
        sink.Write(new LogEntry(LogLevel.Error, "third", DateTimeOffset.Now));

        var content = File.ReadAllText(_tempFile);
        var array = JsonSerializer.Deserialize<JsonElement[]>(content);
        Assert.NotNull(array);
        Assert.Equal(3, array.Length);
        Assert.Equal("first", array[0].GetProperty("message").GetString());
        Assert.Equal("second", array[1].GetProperty("message").GetString());
        Assert.Equal("third", array[2].GetProperty("message").GetString());
    }

    [Fact]
    public void JsonFileSink_FileIsValidJson_AfterEachWrite()
    {
        using var sink = new JsonFileSink(_tempFile);

        for (int i = 0; i < 5; i++)
        {
            sink.Write(new LogEntry(LogLevel.Debug, $"entry {i}", DateTimeOffset.Now));

            var content = File.ReadAllText(_tempFile);
            var array = JsonSerializer.Deserialize<JsonElement[]>(content);
            Assert.NotNull(array);
            Assert.Equal(i + 1, array.Length);
        }
    }

    [Fact]
    public void JsonFileSink_CreatesDirectory_IfMissing()
    {
        var nestedPath = Path.Combine(Path.GetTempPath(), $"mallog-{Guid.NewGuid()}", "sub", "app.json");
        try
        {
            using var sink = new JsonFileSink(nestedPath);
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
    public void JsonFileSink_SerializesException_AsString()
    {
        using var sink = new JsonFileSink(_tempFile);
        var ex = new InvalidOperationException("boom");
        sink.Write(new LogEntry(LogLevel.Error, "with exception", DateTimeOffset.Now, ex));

        var content = File.ReadAllText(_tempFile);
        var array = JsonSerializer.Deserialize<JsonElement[]>(content);
        Assert.NotNull(array);
        var exceptionValue = array[0].GetProperty("exception").GetString();
        Assert.NotNull(exceptionValue);
        Assert.Contains("InvalidOperationException", exceptionValue);
        Assert.Contains("boom", exceptionValue);
    }

    [Fact]
    public void JsonFileSink_SerializesNullException_AsNull()
    {
        using var sink = new JsonFileSink(_tempFile);
        sink.Write(new LogEntry(LogLevel.Info, "no exception", DateTimeOffset.Now));

        var content = File.ReadAllText(_tempFile);
        var array = JsonSerializer.Deserialize<JsonElement[]>(content);
        Assert.NotNull(array);
        Assert.Equal(JsonValueKind.Null, array[0].GetProperty("exception").ValueKind);
    }

    [Fact]
    public void JsonFileSink_ThrowsAfterDispose()
    {
        var sink = new JsonFileSink(_tempFile);
        sink.Dispose();

        Assert.Throws<ObjectDisposedException>(() =>
            sink.Write(new LogEntry(LogLevel.Info, "after dispose", DateTimeOffset.Now)));
    }

    public void Dispose()
    {
        if (File.Exists(_tempFile)) File.Delete(_tempFile);
    }
}
