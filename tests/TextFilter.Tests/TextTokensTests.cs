using TextFilter.Core.Filtering;

namespace TextFilter.Tests;

public class TextTokensTests
{
    [Theory]
    [InlineData("clean what the sky rhythm", 5)]
    [InlineData("hello, world!", 2)]
    [InlineData("...", 0)]
    [InlineData("  apple   banana  ", 2)]
    [InlineData("", 0)]
    public void CountMatchesFilterTokens(string input, long expected)
    {
        Assert.Equal(expected, TextTokens.Count(input));
    }

    [Fact]
    public void StreamCountMatchesStringCount()
    {
        const string input = "clean, what the sky.";
        using var reader = new StringReader(input);

        Assert.Equal(TextTokens.Count(input), TextTokens.Count(reader));
    }
}
