using TextFilter.Core.Rules;

namespace TextFilter.Tests;

public class RuleEngineTests
{
    [Fact]
    public void DefaultRulesMatchTheConsolePipeline()
    {
        var output = RuleEngine.Apply(
            "clean what the sky rhythm",
            DefaultRules.Create());

        Assert.Equal("sky", output);
    }

    [Fact]
    public void ContainsLetterRuleCanTargetAnotherLetter()
    {
        var rules = new[]
        {
            new FilterRule
            {
                Type = RuleTypes.ContainsLetter,
                Enabled = true,
                Parameters = new Dictionary<string, string> { ["letter"] = "x" }
            }
        };

        var output = RuleEngine.Apply("box apple", rules);

        Assert.Equal("apple", output);
    }
}
