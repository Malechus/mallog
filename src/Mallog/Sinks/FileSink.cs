using Mallog.Formatting;

namespace Mallog.Sinks;

/// <summary>
/// A log sink that appends entries to a file. Creates the directory if it doesn't exist.
/// Implements <see cref="IDisposable"/> to release the underlying stream.
/// </summary>
public sealed class FileSink : ILogSink, IDisposable
{
    private readonly StreamWriter _writer;
    private readonly Func<LogEntry, string>? _formatter;
    private bool _disposed;

    /// <param name="filePath">Path to the log file. Directory will be created if missing.</param>
    /// <param name="formatter">Optional custom formatter. Defaults to <see cref="LogFormatter.Format"/>.</param>
    public FileSink(string filePath, Func<LogEntry, string>? formatter = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        _writer = new StreamWriter(filePath, append: true) { AutoFlush = true };
        _formatter = formatter;
    }

    /// <inheritdoc/>
    public void Write(LogEntry entry)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var message = _formatter is not null ? _formatter(entry) : LogFormatter.Format(entry);
        _writer.WriteLine(message);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _writer.Dispose();
        _disposed = true;
    }
}
