using Mallog.Formatting;

namespace Mallog.Sinks;

/// <summary>
/// A log sink that writes colorized output to the console.
/// </summary>
public sealed class ConsoleSink : ILogSink
{
    private readonly Func<LogEntry, string>? _formatter;

    /// <param name="formatter">Optional custom formatter. Defaults to <see cref="LogFormatter.Format"/>.</param>
    public ConsoleSink(Func<LogEntry, string>? formatter = null)
    {
        _formatter = formatter;
    }

    /// <inheritdoc/>
    public void Write(LogEntry entry)
    {
        var color = LevelToColor(entry.Level);
        var message = _formatter is not null ? _formatter(entry) : LogFormatter.Format(entry);

        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }

    private static ConsoleColor LevelToColor(LogLevel level) => level switch
    {
        LogLevel.Trace   => ConsoleColor.DarkGray,
        LogLevel.Debug   => ConsoleColor.Gray,
        LogLevel.Info    => ConsoleColor.Cyan,
        LogLevel.Warning => ConsoleColor.Yellow,
        LogLevel.Error   => ConsoleColor.Red,
        LogLevel.Fatal   => ConsoleColor.DarkRed,
        _                => ConsoleColor.White
    };
}
