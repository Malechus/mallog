namespace Mallog;

/// <summary>
/// Defines the severity levels for log messages, ordered from least to most severe.
/// </summary>
public enum LogLevel
{
    /// <summary>Fine-grained diagnostic events.</summary>
    Trace = 0,
    /// <summary>Debug-level messages for troubleshooting.</summary>
    Debug = 1,
    /// <summary>General informational messages.</summary>
    Info = 2,
    /// <summary>Potentially harmful situations that deserve attention.</summary>
    Warning = 3,
    /// <summary>Error events that may still allow the application to continue.</summary>
    Error = 4,
    /// <summary>Severe errors that will likely cause the application to abort.</summary>
    Fatal = 5
}
