using System.Text;

namespace Task3;

public sealed record ProcessingResult(int SuccessfulLines, int ProblemLines);

public sealed class LogFileProcessor
{
    private static readonly Encoding Utf8WithoutBom = new UTF8Encoding(false);

    private readonly LogParser _parser;
    private readonly StandardLogFormatter _formatter;

    public LogFileProcessor(LogParser parser, StandardLogFormatter formatter)
    {
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
        _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
    }

    public async Task<ProcessingResult> ProcessAsync(
        string inputPath,
        string outputPath,
        string problemsPath,
        CancellationToken cancellationToken = default)
    {
        ValidatePaths(inputPath, outputPath, problemsPath);
        CreateParentDirectory(outputPath);
        CreateParentDirectory(problemsPath);

        using var input = new StreamReader(inputPath, Utf8WithoutBom, detectEncodingFromByteOrderMarks: true);
        await using var output = new StreamWriter(outputPath, append: false, encoding: Utf8WithoutBom);
        await using var problems = new StreamWriter(problemsPath, append: false, encoding: Utf8WithoutBom);

        int successfulLines = 0;
        int problemLines = 0;

        string? line;
        
        while ((line = await input.ReadLineAsync(cancellationToken)) is not null)
        {
            if (_parser.TryParse(line, out LogEntry? entry))
            {
                await output.WriteLineAsync(_formatter.Format(entry).AsMemory(), cancellationToken);
                successfulLines++;
            }
            else
            {
                await problems.WriteLineAsync(line.AsMemory(), cancellationToken);
                problemLines++;
            }
        }

        return new ProcessingResult(successfulLines, problemLines);
    }

    private static void ValidatePaths(string inputPath, string outputPath, string problemsPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(problemsPath);

        string fullInputPath = Path.GetFullPath(inputPath);
        string fullOutputPath = Path.GetFullPath(outputPath);
        string fullProblemsPath = Path.GetFullPath(problemsPath);

        var comparer = OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;

        if (comparer.Equals(fullInputPath, fullOutputPath) ||
            comparer.Equals(fullInputPath, fullProblemsPath) ||
            comparer.Equals(fullOutputPath, fullProblemsPath))
        {
            throw new ArgumentException("Входной, выходной и файл невалидных записей должны иметь разные пути");
        }
    }

    private static void CreateParentDirectory(string filePath)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
        }
    }
}