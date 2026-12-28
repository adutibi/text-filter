using TextFilter.Core;

namespace TextFilter.Tests;

public class VowelInMiddleFilterTests
{
    [Fact]
    public void ProcessText_WhenCentreLetterIsVowel_RemovesWord()
    {
        var result = TextFilterFactory.CreateDefault().ProcessText("clean");

        Assert.True(result.Succeeded);
        Assert.Equal(string.Empty, result.Output);
    }

    [Fact]
    public void ProcessText_WhenWordSurvivesAllFilters_KeepsWord()
    {
        var result = TextFilterFactory.CreateDefault().ProcessText("why");

        Assert.True(result.Succeeded);
        Assert.Equal("why", result.Output);
    }

    [Fact]
    public void ProcessText_WhenWordIsShorterThanThree_RemovesWord()
    {
        var result = TextFilterFactory.CreateDefault().ProcessText("to");

        Assert.True(result.Succeeded);
        Assert.Equal(string.Empty, result.Output);
    }

    [Fact]
    public void ProcessText_WhenWordContainsT_RemovesWord()
    {
        var result = TextFilterFactory.CreateDefault().ProcessText("the");

        Assert.True(result.Succeeded);
        Assert.Equal(string.Empty, result.Output);
    }

    [Fact]
    public void ProcessText_WhenSentenceHasMixedWords_KeepsOnlySurvivors()
    {
        var result = TextFilterFactory.CreateDefault()
            .ProcessText("Alice currently has a clean sky why the");

        Assert.True(result.Succeeded);
        Assert.Equal("sky why", result.Output);
    }

    [Fact]
    public void ProcessText_WhenSurvivorHasOuterPunctuation_KeepsOriginalToken()
    {
        var result = TextFilterFactory.CreateDefault().ProcessText("Hello, the, sky.");

        Assert.True(result.Succeeded);
        Assert.Equal("Hello, sky.", result.Output);
    }
}
