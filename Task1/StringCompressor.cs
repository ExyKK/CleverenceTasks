using System.Text;

namespace Task1;

public static class StringCompressor
{
    public static string Compress(string? input)
    {
        ValidateNotNullOrEmpty(input);

        var result = new StringBuilder(input.Length);
        char currentSymbol = input[0];
        ValidateSourceSymbol(currentSymbol, 0, nameof(input));
        int count = 1;

        for (int i = 1; i < input.Length; i++)
        {
            char symbol = input[i];
            ValidateSourceSymbol(symbol, i, nameof(input));

            if (symbol == currentSymbol)
            {
                count++;
                continue;
            }

            AppendGroup(result, currentSymbol, count);

            currentSymbol = symbol;
            count = 1;
        }

        AppendGroup(result, currentSymbol, count);

        return result.ToString();
    }

    public static string Decompress(string? input)
    {
        ValidateNotNullOrEmpty(input);

        var result = new StringBuilder();
        int index = 0;

        while (index < input.Length)
        {
            char symbol = input[index];

            if (!IsLowercaseLatinLetter(symbol))
            {
                throw new FormatException(
                    $"Ожидалась строчная латинская буква в позиции {index}");
            }

            index++;

            int repeatCount = ReadRepeatCount(input, ref index);
            result.Append(symbol, repeatCount);
        }

        return result.ToString();
    }

    private static int ReadRepeatCount(string input, ref int index)
    {
        if (index == input.Length || !IsAsciiDigit(input[index]))
        {
            return 1;
        }

        if (input[index] == '0')
        {
            throw new FormatException(
                $"Количество повторений не может начинаться с нуля в позиции {index}");
        }

        int repeatCount = 0;

        while (index < input.Length && IsAsciiDigit(input[index]))
        {
            int digit = input[index] - '0';

            try
            {
                repeatCount = checked(repeatCount * 10 + digit);
            }
            catch (OverflowException exception)
            {
                throw new FormatException(
                    "Количество повторений слишком велико", 
                    exception);
            }

            index++;
        }

        if (repeatCount == 1)
        {
            throw new FormatException(
                "Количество 1 не указывается в сжатой строке");
        }

        return repeatCount;
    }

    private static void AppendGroup(
        StringBuilder result,
        char symbol,
        int count)
    {
        result.Append(symbol);

        if (count > 1)
        {
            result.Append(count);
        }
    }
    
    private static void ValidateNotNullOrEmpty(string? input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        if (input.Length == 0)
        {
            throw new ArgumentException(
                "Ожидается непустая строка",
                nameof(input));
        }
    }

    private static void ValidateSourceSymbol(
        char symbol,
        int index,
        string parameterName)
    {
        if (!IsLowercaseLatinLetter(symbol))
        {
            throw new ArgumentException(
                $"Строка должна содержать только строчные латинские буквы. " +
                $"Недопустимый символ в позиции {index}.",
                parameterName);
        }
    }

    private static bool IsLowercaseLatinLetter(char symbol)
    {
        return symbol is >= 'a' and <= 'z';
    }
    
    private static bool IsAsciiDigit(char symbol)
    {
        return symbol is >= '0' and <= '9';
    }
}