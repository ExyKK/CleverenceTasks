using System.Globalization;
using System.Text.RegularExpressions;

namespace Task3;

internal interface ILogLineParser
{
    bool TryParse(string line, out LogEntry? entry);
}

internal static class LogEntryFactory
{
    public static bool TryCreate(
        string dateText,
        string dateFormat,
        string timeText,
        string timeFormat,
        string levelText,
        string callerMethod,
        string message,
        out LogEntry? entry)
    {
        entry = null;

        if (!DateOnly.TryParseExact(
                dateText,
                dateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date))
        {
            return false;
        }

        if (!TimeOnly.TryParseExact(
                timeText,
                timeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
        {
            return false;
        }

        if (!LogLevelParser.TryParse(levelText, out LogLevel level))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(callerMethod) || string.IsNullOrWhiteSpace(message))
        {
            return false;
        }

        entry = new LogEntry(date, timeText, level, callerMethod, message);
        return true;
    }
}

internal sealed partial class FirstFormatLogParser : ILogLineParser
{
    private const string DefaultCallerMethod = "DEFAULT";

    public bool TryParse(string line, out LogEntry? entry)
    {
        ArgumentNullException.ThrowIfNull(line);

        Match match = LineRegex().Match(line);
        if (!match.Success)
        {
            entry = null;
            return false;
        }

        return LogEntryFactory.TryCreate(
            match.Groups["date"].Value,
            "dd.MM.yyyy",
            match.Groups["time"].Value,
            "HH:mm:ss.fff",
            match.Groups["level"].Value,
            DefaultCallerMethod,
            match.Groups["message"].Value,
            out entry);
    }

    [GeneratedRegex(
        @"^(?<date>\d{2}\.\d{2}\.\d{4})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d{3})\s+(?<level>[A-Za-z]+)\s+(?<message>.+)$",
        RegexOptions.CultureInvariant)]
    private static partial Regex LineRegex();
}

internal sealed partial class SecondFormatLogParser : ILogLineParser
{
    public bool TryParse(string line, out LogEntry? entry)
    {
        ArgumentNullException.ThrowIfNull(line);

        Match match = LineRegex().Match(line);
        if (!match.Success)
        {
            entry = null;
            return false;
        }

        return LogEntryFactory.TryCreate(
            match.Groups["date"].Value,
            "yyyy-MM-dd",
            match.Groups["time"].Value,
            "HH:mm:ss.ffff",
            match.Groups["level"].Value,
            match.Groups["caller"].Value.Trim(),
            match.Groups["message"].Value.TrimStart(),
            out entry);
    }

    [GeneratedRegex(
        @"^(?<date>\d{4}-\d{2}-\d{2})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d{4})\|\s*(?<level>[A-Za-z]+)\s*\|\s*(?<thread>\d+)\s*\|(?<caller>[^|]+)\|(?<message>.+)$",
        RegexOptions.CultureInvariant)]
    private static partial Regex LineRegex();
}

public sealed class LogParser
{
    private readonly IReadOnlyList<ILogLineParser> _parsers;

    public LogParser()
        : this(new ILogLineParser[]
        {
            new FirstFormatLogParser(),
            new SecondFormatLogParser()
        })
    {
    }

    internal LogParser(IEnumerable<ILogLineParser> parsers)
    {
        ArgumentNullException.ThrowIfNull(parsers);
        _parsers = parsers.ToArray();
    }

    public bool TryParse(string line, out LogEntry? entry)
    {
        ArgumentNullException.ThrowIfNull(line);

        foreach (ILogLineParser parser in _parsers)
        {
            if (parser.TryParse(line, out entry))
            {
                return true;
            }
        }

        entry = null;
        return false;
    }
}