using Mallog.Sinks;

namespace Mallog;

/// <summary>
/// Fluent builder for constructing a configured <see cref="MallogLogger"/>.
/// </summary>
/// <example>
/// <code>
/// var logger = new MallogBuilder()
///     .AddConsoleSink()
///     .AddFileSink("logs/app.log")
///     .SetMinLevel(LogLevel.Info)
///     .Build();
/// </code>
/// </example>
public sealed class MallogBuilder
{
    private readonly List<ILogSink> _sinks = [];
    private LogLevel _minLevel = LogLevel.Info;

    /// <summary>Adds a colorized console sink.</summary>
    /// <param name="formatter">Optional custom formatter.</param>
    public MallogBuilder AddConsoleSink(Func<LogEntry, string>? formatter = null)
    {
        _sinks.Add(new ConsoleSink(formatter));
        return this;
    }

    /// <summary>Adds a file sink that appends to <paramref name="filePath"/>.</summary>
    /// <param name="filePath">Destination log file path.</param>
    /// <param name="formatter">Optional custom formatter.</param>
    public MallogBuilder AddFileSink(string filePath, Func<LogEntry, string>? formatter = null)
    {
        _sinks.Add(new FileSink(filePath, formatter));
        return this;
    }

    /// <summary>Adds a JSON file sink that writes entries as objects in a JSON array to <paramref name="filePath"/>.</summary>
    /// <param name="filePath">Destination JSON log file path.</param>
    public MallogBuilder AddJsonFileSink(string filePath)
    {
        _sinks.Add(new JsonFileSink(filePath));
        return this;
    }

    /// <summary>
    /// Adds both a plain-text file sink and a JSON file sink using <paramref name="baseFilePath"/>
    /// as the base name. The <c>.log</c> and <c>.json</c> extensions are appended automatically.
    /// </summary>
    /// <param name="baseFilePath">Base path without extension, e.g. <c>logs/app</c>.</param>
    /// <param name="logFormatter">Optional custom formatter for the plain-text sink.</param>
    /// <example>
    /// <code>
    /// var logger = new MallogBuilder()
    ///     .AddFileSinks("logs/app")
    ///     .Build();
    /// // Writes to logs/app.log and logs/app.json
    /// </code>
    /// </example>
    public MallogBuilder AddFileSinks(string baseFilePath, Func<LogEntry, string>? logFormatter = null)
    {
        AddFileSink(baseFilePath + ".log", logFormatter);
        AddJsonFileSink(baseFilePath + ".json");
        return this;
    }

    /// <summary>Adds a custom <see cref="ILogSink"/> implementation.</summary>
    public MallogBuilder AddSink(ILogSink sink)
    {
        ArgumentNullException.ThrowIfNull(sink);
        _sinks.Add(sink);
        return this;
    }

    /// <summary>Sets the minimum log level. Entries below this level are silently ignored.</summary>
    public MallogBuilder SetMinLevel(LogLevel level)
    {
        _minLevel = level;
        return this;
    }

    /// <summary>Builds and returns the configured <see cref="MallogLogger"/>.</summary>
    public MallogLogger Build() => new(_sinks.AsReadOnly(), _minLevel);
}
