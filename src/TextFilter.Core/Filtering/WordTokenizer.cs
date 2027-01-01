using System.Text;
using TextFilter.Core.Logging;

namespace TextFilter.Core.Filtering;

internal sealed class WordTokenizer : IWordTokenizer
{
    private readonly IAppLogger _logger;

    /// <summary>Creates a tokenizer that can log split failures.</summary>
    /// <param name="logger">Optional logger. Uses the tokenizer logger when omitted.</param>
    internal WordTokenizer(IAppLogger? logger = null)
    {
        _logger = logger ?? NLogAppLogger.For<WordTokenizer>();
    }

    /// <summary>Splits text into original tokens and stripped cores.</summary>
    /// <param name="input">The text to split on whitespace.</param>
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

    /// <summary>Walks the input and collects tokens that still have a core after stripping.</summary>
    /// <param name="input">The text to split on whitespace.</param>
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

    /// <summary>Adds the buffered token when it still has letters after outer punctuation is stripped.</summary>
    /// <param name="tokens">The list that receives completed tokens.</param>
    /// <param name="buffer">The characters collected for the current token.</param>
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

    /// <summary>Removes leading and trailing punctuation while keeping inner punctuation.</summary>
    /// <param name="token">The original whitespace-delimited token.</param>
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
