namespace Mallog;

/// <summary>
/// The core logger. Dispatches <see cref="LogEntry"/> instances to all registered sinks
/// for entries that meet or exceed the configured minimum <see cref="LogLevel"/>.
/// </summary>
public sealed class MallogLogger
{
    private readonly IReadOnlyList<ILogSink> _sinks;
    private readonly LogLevel _minLevel;

    internal MallogLogger(IReadOnlyList<ILogSink> sinks, LogLevel minLevel)
    {
        _sinks = sinks;
        _minLevel = minLevel;
    }

    /// <inheritdoc cref="Log(LogLevel, string, Exception?)"/>
    public void Trace(string message)   => Log(LogLevel.Trace, message);
    /// <inheritdoc cref="Log(LogLevel, string, Exception?)"/>
    public void Debug(string message)   => Log(LogLevel.Debug, message);
    /// <inheritdoc cref="Log(LogLevel, string, Exception?)"/>
    public void Info(string message)    => Log(LogLevel.Info, message);
    /// <inheritdoc cref="Log(LogLevel, string, Exception?)"/>
    public void Warning(string message) => Log(LogLevel.Warning, message);
    /// <inheritdoc cref="Log(LogLevel, string, Exception?)"/>
    public void Error(string message, Exception? ex = null) => Log(LogLevel.Error, message, ex);
    /// <inheritdoc cref="Log(LogLevel, string, Exception?)"/>
    public void Fatal(string message, Exception? ex = null) => Log(LogLevel.Fatal, message, ex);

    /// <summary>
    /// Logs a message at the specified level with an optional exception.
    /// </summary>
    public void Log(LogLevel level, string message, Exception? exception = null)
    {
        if (level < _minLevel) return;

        var entry = new LogEntry(level, message, DateTimeOffset.Now, exception);
        foreach (var sink in _sinks)
            sink.Write(entry);
    }

    /// <summary>Returns true if entries at <paramref name="level"/> will be processed.</summary>
    public bool IsEnabled(LogLevel level) => level >= _minLevel;
}
