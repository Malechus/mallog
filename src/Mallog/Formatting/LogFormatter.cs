namespace Mallog.Formatting;

/// <summary>
/// Provides default log entry formatting.
/// </summary>
public static class LogFormatter
{
    /// <summary>
    /// Formats a <see cref="LogEntry"/> as a human-readable string.
    /// Output: [LEVEL] yyyy-MM-dd HH:mm:ss.fff zzz — message
    /// Appends exception details if present.
    /// </summary>
    public static string Format(LogEntry entry)
    {
        var timestamp = entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff zzz");
        var level = entry.Level.ToString().ToUpperInvariant().PadRight(7);
        var line = $"[{level}] {timestamp} — {entry.Message}";

        if (entry.Exception is not null)
            line += $"{Environment.NewLine}  Exception: {entry.Exception}";

        return line;
    }
}
