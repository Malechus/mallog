using Xunit;
using Mallog.Sinks;

namespace Mallog.Tests.Sinks;

public class ConsoleSinkTests
{
    [Fact]
    public void ConsoleSink_WritesEntry_WithoutThrowing()
    {
        var sink = new ConsoleSink();
        var entry = new LogEntry(LogLevel.Info, "console test", DateTimeOffset.Now);

        // Redirect stdout so CI doesn't pollute output
        var original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            sink.Write(entry);
            var output = writer.ToString();
            Assert.Contains("console test", output);
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    [Fact]
    public void ConsoleSink_UsesCustomFormatter()
    {
        var sink = new ConsoleSink(e => $">>>{e.Message}<<<");

        var original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            sink.Write(new LogEntry(LogLevel.Warning, "custom", DateTimeOffset.Now));
            Assert.Contains(">>>custom<<<", writer.ToString());
        }
        finally
        {
            Console.SetOut(original);
        }
    }
}
