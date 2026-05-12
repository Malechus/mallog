using Xunit;

namespace Mallog.Tests;

public class LogEntryTests
{
    [Fact]
    public void LogEntry_CanBeCreated_WithRequiredFields()
    {
        var now = DateTimeOffset.Now;
        var entry = new LogEntry(LogLevel.Info, "Hello", now);

        Assert.Equal(LogLevel.Info, entry.Level);
        Assert.Equal("Hello", entry.Message);
        Assert.Equal(now, entry.Timestamp);
        Assert.Null(entry.Exception);
    }

    [Fact]
    public void LogEntry_CanBeCreated_WithException()
    {
        var ex = new InvalidOperationException("boom");
        var entry = new LogEntry(LogLevel.Error, "Oops", DateTimeOffset.Now, ex);

        Assert.Equal(ex, entry.Exception);
    }

    [Fact]
    public void LogEntry_IsImmutable()
    {
        var entry = new LogEntry(LogLevel.Debug, "msg", DateTimeOffset.Now);
        // Reassigning produces a new struct; original is unchanged
        var updated = entry with { Message = "changed" };

        Assert.Equal("msg", entry.Message);
        Assert.Equal("changed", updated.Message);
    }
}
