namespace Mallog;

/// <summary>
/// Represents a single, immutable log event.
/// </summary>
public readonly record struct LogEntry(
    LogLevel Level,
    string Message,
    DateTimeOffset Timestamp,
    Exception? Exception = null
);
