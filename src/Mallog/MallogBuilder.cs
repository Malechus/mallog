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
