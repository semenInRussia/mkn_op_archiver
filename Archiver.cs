using System.Text;

namespace ArchiverApp;

public static class Archiver
{
    /// <summary>
    /// Должна сжимать строку методом RLE.
    /// Текущая реализация не удовлетворяет всем тестам
    /// Также требуется использовать метод WriteRun для записи в outputLine и
    /// заменить тип string на StringBuilder.
    /// Пример: "aaabb" → "3a2b"
    /// Пример: "aabccc"   → "2ab3c"
    /// </summary>

    public static string CompressString(string input)
    {
        StringBuilder result = new("");
        int cnt = 0; // count repeated in row characters (call it group)
        for (int i = 0; i < input.Length; i++)
        {
            // start new group of repeated characters
            if (i > 0 && input[i] != input[i - 1])
            {
                WriteRun(result, input[i - 1], cnt); // save previous group
                cnt = 1;
            }
            else // continue previous group
            {
                ++cnt;
            }
        }
        WriteRun(result, input[^1], cnt);
        return result.ToString();
    }

    /// <summary>
    /// должна разжимать строку, сжатую методом RLE.
    /// Пример: "3a2b" → "aaabb"
    /// Пример: "2ab3c"   → "aabccc"
    /// Пример: "3a2\1"   → "aaa11"
    /// Пример: "5\\"   → "\\\\\"
    /// Пример: "4\d"   → "dddd"
    /// </summary>
    public static string DecompressString(string input)
    {
        StringBuilder result = new("");
        int cnt = 0;
        bool escaped = false;
        foreach (char c in input)
        {
            if (c == '\\' && !escaped)
            {
                escaped = true;
                continue;
            }
            if (Char.IsDigit(c) && !escaped)  // amount part
            {
                cnt *= 10;
                cnt += c - '0';
            }
            else // just a character
            {
                if (cnt == 0)
                {
                    cnt = 1;
                }
                for (int j = 0; j < cnt; j++)
                {
                    result.Append(c);
                }
                cnt = 0;
            }
            escaped = false;
        }
        return result.ToString();
    }

    /// <summary>
    /// Должна записывать (count, symbol) в выходной буфер.
    /// Пример: count=3, symbol='a' → "3a"
    /// Пример: count=1, symbol='b' → "b"
    /// Пример: count=3, symbol='1' → "3\1"
    /// </summary>
    public static void WriteRun(StringBuilder output, char symbol, int count)
    {
        if (count > 1)
        {
            output.Append(count);
        }
        output.Append(NormalizeToDecode(symbol));
    }

    /// <summary>
    /// Должна возвращать строчку, пригодную для использования в результате
    /// декода.
    /// Пример: symbol='a' → "a"
    /// Пример: symbol='\'→ "\\"
    /// Пример: symbol='1' → "\1"
    /// </summary>
    static string NormalizeToDecode(char symbol)
    {
        StringBuilder result = new("");
        if (Char.IsDigit(symbol) || symbol == '\\')
        {
            result.Append('\\');
        }
        result.Append(symbol);
        return result.ToString();
    }
}
