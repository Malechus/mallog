namespace Mallog;

/// <summary>
/// Represents an output destination for log entries.
/// </summary>
public interface ILogSink
{
    /// <summary>Writes a <see cref="LogEntry"/> to this sink.</summary>
    void Write(LogEntry entry);
}
