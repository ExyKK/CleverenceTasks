using Task3;

namespace Task3Tests;

public sealed class LogStandardizerTests
{
    private readonly LogParser _parser = new();
    private readonly StandardLogFormatter _formatter = new();

    [Fact]
    public void FirstFormat_IsConverted_AndDefaultCallerIsAdded()
    {
        const string source =
            "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";

        bool parsed = _parser.TryParse(source, out LogEntry? entry);

        Assert.True(parsed);
        Assert.NotNull(entry);
        Assert.Equal(
            "10-03-2025\t15:14:49.523\tINFO\tDEFAULT\tВерсия программы: '3.4.0.48729'",
            _formatter.Format(entry));
    }

    [Fact]
    public void SecondFormat_IsConverted_AndCallerIsPreserved()
    {
        const string source =
            "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";

        bool parsed = _parser.TryParse(source, out LogEntry? entry);

        Assert.True(parsed);
        Assert.NotNull(entry);
        Assert.Equal(
            "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
            _formatter.Format(entry));
    }

    [Theory]
    [InlineData("INFO", "INFO")]
    [InlineData("INFORMATION", "INFO")]
    [InlineData("WARN", "WARN")]
    [InlineData("WARNING", "WARN")]
    [InlineData("ERROR", "ERROR")]
    [InlineData("DEBUG", "DEBUG")]
    public void SupportedLevels_AreNormalized(string sourceLevel, string expectedLevel)
    {
        string source = $"10.03.2025 15:14:49.523 {sourceLevel} Test message";

        bool parsed = _parser.TryParse(source, out LogEntry? entry);

        Assert.True(parsed);
        Assert.NotNull(entry);
        string[] fields = _formatter.Format(entry).Split('\t');
        Assert.Equal(expectedLevel, fields[2]);
    }

    [Fact]
    public void MessageInSecondFormat_MayContainPipeCharacters()
    {
        const string source =
            "2025-03-10 15:14:51.5882| INFO|11|Some.Method| first | second | third";

        bool parsed = _parser.TryParse(source, out LogEntry? entry);

        Assert.True(parsed);
        Assert.NotNull(entry);
        Assert.Equal("first | second | third", entry.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("31.02.2025 15:14:49.523 INFORMATION Impossible date")]
    [InlineData("10.03.2025 25:14:49.523 INFORMATION Impossible time")]
    [InlineData("10.03.2025 15:14:49.523 TRACE Unsupported level")]
    [InlineData("2025-03-10 15:14:51.5882| INFO|11|| Missing caller")]
    public void InvalidLine_IsRejected(string source)
    {
        bool parsed = _parser.TryParse(source, out LogEntry? entry);

        Assert.False(parsed);
        Assert.Null(entry);
    }

    [Fact]
    public async Task Processor_WritesValidAndInvalidLines_ToDifferentFiles()
    {
        DirectoryInfo directory = Directory.CreateTempSubdirectory("log-standardizer-tests-");

        try
        {
            string inputPath = Path.Combine(directory.FullName, "input.txt");
            string outputPath = Path.Combine(directory.FullName, "output.txt");
            string problemsPath = Path.Combine(directory.FullName, "problems.txt");

            const string validLine =
                "10.03.2025 15:14:49.523 INFORMATION Test message";
            const string invalidLine = "invalid log line";

            await File.WriteAllLinesAsync(inputPath, new[] { validLine, invalidLine });

            var processor = new LogFileProcessor(_parser, _formatter);
            ProcessingResult result = await processor.ProcessAsync(
                inputPath,
                outputPath,
                problemsPath);

            Assert.Equal(new ProcessingResult(1, 1), result);
            Assert.Equal(
                new[] { "10-03-2025\t15:14:49.523\tINFO\tDEFAULT\tTest message" },
                await File.ReadAllLinesAsync(outputPath));
            Assert.Equal(
                new[] { invalidLine },
                await File.ReadAllLinesAsync(problemsPath));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
