using Xunit;

namespace Mallog.Tests;

public class LogLevelTests
{
    [Fact]
    public void LogLevels_AreOrdered_LeastToMostSevere()
    {
        Assert.True(LogLevel.Trace < LogLevel.Debug);
        Assert.True(LogLevel.Debug < LogLevel.Info);
        Assert.True(LogLevel.Info < LogLevel.Warning);
        Assert.True(LogLevel.Warning < LogLevel.Error);
        Assert.True(LogLevel.Error < LogLevel.Fatal);
    }

    [Theory]
    [InlineData(LogLevel.Trace, 0)]
    [InlineData(LogLevel.Debug, 1)]
    [InlineData(LogLevel.Info, 2)]
    [InlineData(LogLevel.Warning, 3)]
    [InlineData(LogLevel.Error, 4)]
    [InlineData(LogLevel.Fatal, 5)]
    public void LogLevel_HasExpectedIntValue(LogLevel level, int expected)
    {
        Assert.Equal(expected, (int)level);
    }
}
