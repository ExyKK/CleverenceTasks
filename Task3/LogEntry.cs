namespace Task3;

public enum LogLevel
{
    Info,
    Warn,
    Error,
    Debug
}

public sealed record LogEntry(
    DateOnly Date,
    string Time,
    LogLevel Level,
    string CallerMethod,
    string Message);