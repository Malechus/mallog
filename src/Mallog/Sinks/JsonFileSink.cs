using System.Text;
using System.Text.Json;

namespace Mallog.Sinks;

/// <summary>
/// A log sink that writes entries as JSON objects into a JSON array file.
/// The file is a valid, parseable JSON array after every individual write.
/// Creates the directory if it doesn't exist. Implements <see cref="IDisposable"/>
/// to release the underlying stream.
/// </summary>
public sealed class JsonFileSink : ILogSink, IDisposable
{
    private readonly FileStream _stream;
    private bool _disposed;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    /// <param name="filePath">Path to the JSON log file. Directory will be created if missing.</param>
    public JsonFileSink(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        _stream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
    }

    /// <inheritdoc/>
    public void Write(LogEntry entry)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var json = SerializeEntry(entry);

        if (_stream.Length == 0)
        {
            var bytes = Encoding.UTF8.GetBytes($"[\n  {json}\n]");
            _stream.Write(bytes);
        }
        else
        {
            // Seek past the closing "\n]" (2 bytes), truncate, then append the new entry
            var truncateAt = _stream.Length - 2;
            _stream.SetLength(truncateAt);
            _stream.Seek(truncateAt, SeekOrigin.Begin);

            var bytes = Encoding.UTF8.GetBytes($",\n  {json}\n]");
            _stream.Write(bytes);
        }

        _stream.Flush();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _stream.Dispose();
        _disposed = true;
    }

    private static string SerializeEntry(LogEntry entry)
    {
        var dto = new LogEntryDto(
            entry.Level.ToString(),
            entry.Message,
            entry.Timestamp,
            entry.Exception?.ToString()
        );
        return JsonSerializer.Serialize(dto, JsonOptions);
    }

    private record LogEntryDto(string Level, string Message, DateTimeOffset Timestamp, string? Exception);
}
