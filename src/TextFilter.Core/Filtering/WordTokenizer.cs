using System.Text;
using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class WordTokenizer : IWordTokenizer
{
    private readonly IAppLogger _logger;

    internal WordTokenizer(IAppLogger? logger = null)
    {
        _logger = logger ?? NLogAppLogger.For<WordTokenizer>();
    }

    public IEnumerable<WordToken> Tokenize(string input)
    {
        try
        {
            return TokenizeCore(input);
        }
        catch (Exception exception)
        {
            _logger.Error(exception, "Tokenizer failed while splitting the input text.");
            throw;
        }
        finally
        {
            _logger.Trace("Tokenizer finished splitting the input text.");
        }
    }

    private static IEnumerable<WordToken> TokenizeCore(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var tokens = new List<WordToken>();
        var buffer = new StringBuilder();

        foreach (var character in input)
        {
            if (char.IsWhiteSpace(character))
            {
                AddToken(tokens, buffer);
                continue;
            }

            buffer.Append(character);
        }

        AddToken(tokens, buffer);
        return tokens;
    }

    private static void AddToken(List<WordToken> tokens, StringBuilder buffer)
    {
        if (buffer.Length == 0)
        {
            return;
        }

        var original = buffer.ToString();
        buffer.Clear();

        var core = StripOuterPunctuation(original);
        if (core.Length == 0)
        {
            return;
        }

        tokens.Add(new WordToken(original, core));
    }

    private static string StripOuterPunctuation(string token)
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

        return start > end ? string.Empty : token[start..(end + 1)];
    }
}
