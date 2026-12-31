using System.Text;

namespace TextFilter.Core.Filtering;

public static class TextTokens
{
    public static long Count(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return new WordTokenizer().Tokenize(input).LongCount();
    }

    public static long Count(TextReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return CountStream(reader);
    }

    private static long CountStream(TextReader reader)
    {
        long count = 0;
        var buffer = new StringBuilder();
        int next;
        while ((next = reader.Read()) != -1)
        {
            count += Take((char)next, buffer);
        }

        return count + Flush(buffer);
    }

    private static int Take(char character, StringBuilder buffer)
    {
        if (!char.IsWhiteSpace(character))
        {
            buffer.Append(character);
            return 0;
        }

        return Flush(buffer);
    }

    private static int Flush(StringBuilder buffer)
    {
        if (buffer.Length == 0)
        {
            return 0;
        }

        var counted = HasCore(buffer.ToString()) ? 1 : 0;
        buffer.Clear();
        return counted;
    }

    private static bool HasCore(string token)
    {
        var start = 0;
        var end = token.Length - 1;
        while (start <= end && char.IsPunctuation(token[start]))
        {
            start++;
        }

        while (end >= start && char.IsPunctuation(token[end]))
        {
            end--;
        }

        return start <= end;
    }
}
