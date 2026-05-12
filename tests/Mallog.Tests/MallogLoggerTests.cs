using Xunit;

namespace Mallog.Tests;

public class MallogLoggerTests
{
    private sealed class CaptureSink : ILogSink
    {
        public List<LogEntry> Entries { get; } = [];
        public void Write(LogEntry entry) => Entries.Add(entry);
    }

    [Fact]
    public void Logger_WritesToSink_WhenLevelMeetsMinimum()
    {
        var sink = new CaptureSink();
        var logger = new MallogBuilder()
            .AddSink(sink)
            .SetMinLevel(LogLevel.Info)
            .Build();

        logger.Info("hello");

        Assert.Single(sink.Entries);
        Assert.Equal("hello", sink.Entries[0].Message);
        Assert.Equal(LogLevel.Info, sink.Entries[0].Level);
    }

    [Fact]
    public void Logger_IgnoresEntries_BelowMinLevel()
    {
        var sink = new CaptureSink();
        var logger = new MallogBuilder()
            .AddSink(sink)
            .SetMinLevel(LogLevel.Warning)
            .Build();

        logger.Trace("t");
        logger.Debug("d");
        logger.Info("i");

        Assert.Empty(sink.Entries);
    }

    [Fact]
    public void Logger_WritesToAllSinks()
    {
        var sink1 = new CaptureSink();
        var sink2 = new CaptureSink();
        var logger = new MallogBuilder()
            .AddSink(sink1)
            .AddSink(sink2)
            .SetMinLevel(LogLevel.Trace)
            .Build();

        logger.Debug("broadcast");

        Assert.Single(sink1.Entries);
        Assert.Single(sink2.Entries);
    }

    [Fact]
    public void Logger_AttachesException_ToErrorEntry()
    {
        var sink = new CaptureSink();
        var logger = new MallogBuilder().AddSink(sink).SetMinLevel(LogLevel.Error).Build();
        var ex = new Exception("bad");

        logger.Error("fail", ex);

        Assert.Equal(ex, sink.Entries[0].Exception);
    }

    [Theory]
    [InlineData(LogLevel.Info, LogLevel.Debug, false)]
    [InlineData(LogLevel.Info, LogLevel.Info, true)]
    [InlineData(LogLevel.Info, LogLevel.Error, true)]
    public void IsEnabled_ReflectsMinLevel(LogLevel minLevel, LogLevel checkLevel, bool expected)
    {
        var logger = new MallogBuilder().SetMinLevel(minLevel).Build();
        Assert.Equal(expected, logger.IsEnabled(checkLevel));
    }
}
