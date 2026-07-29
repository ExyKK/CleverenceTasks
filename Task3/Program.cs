namespace Task3;

internal static class Program
{
    private const int SuccessExitCode = 0;
    private const int ProcessingErrorExitCode = 1;
    private const int InvalidArgumentsExitCode = 2;

    public static async Task<int> Main(string[] args)
    {
        if (args.Length is < 1 or > 3)
        {
            PrintUsage();
            return InvalidArgumentsExitCode;
        }

        try
        {
            string inputPath = args[0];
            string inputDirectory = Path.GetDirectoryName(Path.GetFullPath(inputPath))!;
            string outputPath = args.Length >= 2
                ? args[1]
                : Path.Combine(inputDirectory, "standardized.txt");
            string problemsPath = args.Length >= 3
                ? args[2]
                : Path.Combine(inputDirectory, "problems.txt");

            var processor = new LogFileProcessor(
                new LogParser(),
                new StandardLogFormatter());

            ProcessingResult result = await processor.ProcessAsync(
                inputPath,
                outputPath,
                problemsPath);

            Console.WriteLine($"Записей обработано успешно: {result.SuccessfulLines}");
            Console.WriteLine($"Невалидных записей: {result.ProblemLines}");
            Console.WriteLine($"Выходной файл: {Path.GetFullPath(outputPath)}");
            Console.WriteLine($"Файл невалидных записей: {Path.GetFullPath(problemsPath)}");

            return SuccessExitCode;
        }
        catch (FileNotFoundException exception)
        {
            Console.Error.WriteLine($"Входной файл не найден: {exception.FileName}");
            return ProcessingErrorExitCode;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.Error.WriteLine($"Ошибка доступа к файлу: {exception.Message}");
            return ProcessingErrorExitCode;
        }
        catch (IOException exception)
        {
            Console.Error.WriteLine($"Ошибка обработки файла: {exception.Message}");
            return ProcessingErrorExitCode;
        }
        catch (ArgumentException exception)
        {
            Console.Error.WriteLine($"Неверный аргумент: {exception.Message}");
            return InvalidArgumentsExitCode;
        }
    }

    private static void PrintUsage()
    {
        Console.Error.WriteLine(
            "Использование: Task3 <input-file> [output-file] [problems-file]");
    }
}
