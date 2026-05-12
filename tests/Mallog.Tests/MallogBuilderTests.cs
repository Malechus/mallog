using System.Text.Json;
using Xunit;

namespace Mallog.Tests;

public class MallogBuilderTests : IDisposable
{
    private readonly string _tempBase = Path.Combine(Path.GetTempPath(), $"mallog-builder-{Guid.NewGuid()}");

    [Fact]
    public void AddFileSinks_CreatesBothLogAndJsonFiles()
    {
        var logPath = _tempBase + ".log";
        var jsonPath = _tempBase + ".json";

        var logger = new MallogBuilder()
            .AddFileSinks(_tempBase)
            .Build();

        logger.Info("dual sink test");

        Assert.True(File.Exists(logPath), ".log file should exist");
        Assert.True(File.Exists(jsonPath), ".json file should exist");

        var logContent = File.ReadAllText(logPath);
        Assert.Contains("dual sink test", logContent);

        var jsonContent = File.ReadAllText(jsonPath);
        var array = JsonSerializer.Deserialize<JsonElement[]>(jsonContent);
        Assert.NotNull(array);
        Assert.Single(array);
        Assert.Equal("dual sink test", array[0].GetProperty("message").GetString());
    }

    [Fact]
    public void AddFileSinks_UsesCustomLogFormatter_ForLogFile()
    {
        var logPath = _tempBase + ".log";
        var jsonPath = _tempBase + ".json";

        var logger = new MallogBuilder()
            .AddFileSinks(_tempBase, e => $"CUSTOM:{e.Message}")
            .Build();

        logger.Info("formatted");

        var logContent = File.ReadAllText(logPath);
        Assert.StartsWith("CUSTOM:formatted", logContent.Trim());

        // JSON file should still use standard JSON format, not the custom formatter
        var jsonContent = File.ReadAllText(jsonPath);
        var array = JsonSerializer.Deserialize<JsonElement[]>(jsonContent);
        Assert.NotNull(array);
        Assert.Equal("formatted", array[0].GetProperty("message").GetString());
    }

    public void Dispose()
    {
        if (File.Exists(_tempBase + ".log")) File.Delete(_tempBase + ".log");
        if (File.Exists(_tempBase + ".json")) File.Delete(_tempBase + ".json");
    }
}
