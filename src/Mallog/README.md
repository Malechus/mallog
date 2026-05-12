# mallog

**Mallog** — Malechus' Logger. A lightweight, custom .NET 8 logging library with Console and File sinks.

## Quick start

```csharp
using Mallog;

var logger = new MallogBuilder()
    .AddConsoleSink()
    .AddFileSink("logs/app.log")
    .SetMinLevel(LogLevel.Info)
    .Build();

logger.Info("Application started");
logger.Warning("Low memory");
logger.Error("Unhandled exception", ex);
```

## Log levels

| Level   | Value |
|---------|-------|
| Trace   | 0     |
| Debug   | 1     |
| Info    | 2     |
| Warning | 3     |
| Error   | 4     |
| Fatal   | 5     |

## Sinks

- **ConsoleSink** — colorized console output (per-level colors)
- **FileSink** — appends to a file; creates directories automatically; implements `IDisposable`

Both sinks accept an optional `Func<LogEntry, string>` formatter to override the default output format.

## Custom sinks

Implement `ILogSink` and register via `.AddSink(yourSink)`:

```csharp
public class MySink : ILogSink
{
    public void Write(LogEntry entry) { /* your logic */ }
}

var logger = new MallogBuilder().AddSink(new MySink()).Build();
```
