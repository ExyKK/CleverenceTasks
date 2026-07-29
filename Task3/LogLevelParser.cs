namespace Task3;

internal static class LogLevelParser
{
    public static bool TryParse(string source, out LogLevel level)
    {
        switch (source.Trim().ToUpperInvariant())
        {
            case "INFO":
            case "INFORMATION":
                level = LogLevel.Info;
                return true;

            case "WARN":
            case "WARNING":
                level = LogLevel.Warn;
                return true;

            case "ERROR":
                level = LogLevel.Error;
                return true;

            case "DEBUG":
                level = LogLevel.Debug;
                return true;

            default:
                level = default;
                return false;
        }
    }
}