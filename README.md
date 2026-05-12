# mallog

**Mallog** — Malechus' Logger. A lightweight, custom .NET 8 logging library with Console and File sinks, designed to be dropped into any .NET project.

## Features

- 🎨 **Colorized console output** — per-level colors so log severity is instantly visible
- 📁 **File logging** — appends to a log file; creates directories automatically
- 🔌 **Extensible sink architecture** — implement `ILogSink` to add your own output targets
- ⚙️ **Fluent configuration** — clean builder API to wire it all up
- 🔇 **Min-level filtering** — silence noise below your chosen severity threshold
- 📦 **NuGet-ready** — packaged with metadata for easy distribution

---

## Installation

### As a project reference

```bash
dotnet add reference path/to/src/Mallog/Mallog.csproj
```

### As a NuGet package (after publishing)

```bash
dotnet add package Mallog
```

---

## Quick start

```csharp
using Mallog;

var logger = new MallogBuilder()
    .AddConsoleSink()
    .AddFileSink("logs/app.log")
    .SetMinLevel(LogLevel.Info)
    .Build();

logger.Trace("Very detailed info");   // filtered out (below Info)
logger.Debug("Debugging something");  // filtered out (below Info)
logger.Info("Application started");
logger.Warning("Low disk space");
logger.Error("Request failed", ex);
logger.Fatal("Unrecoverable error", ex);
```

---

## Log levels

Levels are ordered from least to most severe. Any entry below `MinLevel` is silently discarded.

| Level     | Value | Console Color |
|-----------|-------|---------------|
| `Trace`   | 0     | Dark Gray     |
| `Debug`   | 1     | Gray          |
| `Info`    | 2     | Cyan          |
| `Warning` | 3     | Yellow        |
| `Error`   | 4     | Red           |
| `Fatal`   | 5     | Dark Red      |

---

## Configuration

### `MallogBuilder` API

| Method | Description |
|--------|-------------|
| `.AddConsoleSink(formatter?)` | Add a colorized console sink |
| `.AddFileSink(path, formatter?)` | Add an appending file sink |
| `.AddSink(ILogSink)` | Add any custom sink |
| `.SetMinLevel(LogLevel)` | Set the minimum severity (default: `Info`) |
| `.Build()` | Construct and return the `MallogLogger` |

### `MallogLogger` API

| Method | Description |
|--------|-------------|
| `.Trace(message)` | Log at Trace level |
| `.Debug(message)` | Log at Debug level |
| `.Info(message)` | Log at Info level |
| `.Warning(message)` | Log at Warning level |
| `.Error(message, ex?)` | Log at Error level, optional exception |
| `.Fatal(message, ex?)` | Log at Fatal level, optional exception |
| `.Log(level, message, ex?)` | Log at any level |
| `.IsEnabled(level)` | Check if a level will be processed |

---

## Custom formatters

Both `ConsoleSink` and `FileSink` accept an optional `Func<LogEntry, string>` to override the default output format:

```csharp
var logger = new MallogBuilder()
    .AddConsoleSink(entry => $"[{entry.Level}] {entry.Message}")
    .AddFileSink("logs/app.log", entry => $"{entry.Timestamp:O} | {entry.Level} | {entry.Message}")
    .Build();
```

The default format is:
```
[INFO   ] 2026-05-12 15:00:00.000 +00:00 — Your message here
```

---

## Custom sinks

Implement `ILogSink` to send log entries anywhere — a database, HTTP endpoint, in-memory buffer, etc.:

```csharp
public sealed class MyCustomSink : ILogSink
{
    public void Write(LogEntry entry)
    {
        // entry.Level, entry.Message, entry.Timestamp, entry.Exception
    }
}

var logger = new MallogBuilder()
    .AddSink(new MyCustomSink())
    .Build();
```

If your sink holds unmanaged resources, implement `IDisposable` as well (see `FileSink` for reference).

---

## Project structure

```
mallog/
├── mallog.sln
├── src/
│   └── Mallog/
│       ├── LogLevel.cs            # Severity enum
│       ├── LogEntry.cs            # Immutable log event record
│       ├── ILogSink.cs            # Sink interface
│       ├── Formatting/
│       │   └── LogFormatter.cs    # Default formatter
│       ├── Sinks/
│       │   ├── ConsoleSink.cs     # Colorized console sink
│       │   └── FileSink.cs        # Appending file sink
│       ├── MallogLogger.cs        # Core logger
│       └── MallogBuilder.cs       # Fluent builder
└── tests/
    └── Mallog.Tests/              # xUnit test project
```

---

## Building & testing

```bash
dotnet build
dotnet test
```

---

## License

MIT
