using System.Globalization;

namespace Task3;

public sealed class StandardLogFormatter
{
    private const string OutputDateFormat = "dd-MM-yyyy";

    public string Format(LogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        return string.Join(
            '\t',
            entry.Date.ToString(OutputDateFormat, CultureInfo.InvariantCulture),
            entry.Time,
            FormatLevel(entry.Level),
            entry.CallerMethod,
            entry.Message);
    }

    private static string FormatLevel(LogLevel level) => level switch
    {
        LogLevel.Info => "INFO",
        LogLevel.Warn => "WARN",
        LogLevel.Error => "ERROR",
        LogLevel.Debug => "DEBUG",
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Нераспознанный уровень логирования")
    };
}