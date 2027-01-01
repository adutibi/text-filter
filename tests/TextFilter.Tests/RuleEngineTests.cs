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
    public void VowelRuleCanTargetOtherLetters()
    {
        var rules = new[]
        {
            new FilterRule
            {
                Type = RuleTypes.VowelInMiddle,
                Enabled = true,
                Parameters = new Dictionary<string, string> { ["vowels"] = "y" }
            }
        };

        var output = RuleEngine.Apply("gym fly sky", rules);

        Assert.Equal("fly sky", output);
    }

    [Fact]
    public void InvalidVowelsAreRejected()
    {
        var rule = new FilterRule
        {
            Type = RuleTypes.VowelInMiddle,
            Parameters = new Dictionary<string, string> { ["vowels"] = "123" }
        };

        Assert.Throws<ArgumentException>(() => RuleEngine.Validate(rule));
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

    [Fact]
    public void ConditionRuleCanKeepWordsWithTwoVowels()
    {
        var rules = new[]
        {
            KeepWhen(ConditionFields.VowelCount, ConditionOperators.GreaterOrEqual, "2")
        };

        var output = RuleEngine.Apply("clean fly sky currently", rules);

        Assert.Equal("clean currently", output);
    }

    [Fact]
    public void ConditionRuleCanMatchAnyWildcard()
    {
        var rule = new FilterRule
        {
            Type = RuleTypes.Condition,
            Action = RuleActions.Keep,
            Match = RuleMatchModes.Any,
            Conditions =
            [
                new FilterCondition
                {
                    Field = ConditionFields.Text,
                    Operator = ConditionOperators.Matches,
                    Value = "*ly"
                },
                new FilterCondition
                {
                    Field = ConditionFields.Text,
                    Operator = ConditionOperators.StartsWith,
                    Value = "wh"
                }
            ]
        };

        var output = RuleEngine.Apply("what clean fly rather", [rule]);

        Assert.Equal("what fly", output);
    }

    [Fact]
    public void FormulaRuleCanKeepLongWordsWithoutT()
    {
        var rule = new FilterRule
        {
            Type = RuleTypes.Formula,
            Action = RuleActions.Keep,
            Formula = "AND(LEN(word)>=3, NOT(CONTAINS(word,\"t\")))"
        };

        var output = RuleEngine.Apply("clean what sky a", [rule]);

        Assert.Equal("clean sky", output);
    }

    [Fact]
    public void InvalidFormulaIsRejected()
    {
        var rule = new FilterRule
        {
            Type = RuleTypes.Formula,
            Formula = "AND(LEN(word)"
        };

        Assert.Throws<ArgumentException>(() => RuleEngine.Validate(rule));
    }

    [Fact]
    public void FormulaCanKeepWordsThatStartWithWhOrEndWithLy()
    {
        var rule = new FilterRule
        {
            Type = RuleTypes.Formula,
            Formula = "OR(STARTSWITH(word,\"wh\"), ENDSWITH(word,\"ly\"))"
        };

        var output = RuleEngine.Apply("what clean fly rather hello", [rule]);

        Assert.Equal("what fly", output);
    }

    [Fact]
    public void FormulaCanInspectTheOriginalToken()
    {
        var rule = new FilterRule
        {
            Type = RuleTypes.Formula,
            Formula = "AND(LEN(word)>=4, NOT(CONTAINS(original,\"'\")))"
        };

        var output = RuleEngine.Apply("Don't currently sky", [rule]);

        Assert.Equal("currently", output);
    }

    [Fact]
    public void FormulaVowelCountKeepsWordsWithTwoVowels()
    {
        var rule = new FilterRule
        {
            Type = RuleTypes.Formula,
            Formula = "VOWELS(word)>=2"
        };

        var output = RuleEngine.Apply("clean fly sky currently", [rule]);

        Assert.Equal("clean currently", output);
    }

    [Fact]
    public void EmptyConditionRuleIsRejected()
    {
        var rule = new FilterRule { Type = RuleTypes.Condition };

        Assert.Throws<ArgumentException>(() => RuleEngine.Validate(rule));
    }

    private static FilterRule KeepWhen(string field, string op, string value) =>
        new()
        {
            Type = RuleTypes.Condition,
            Action = RuleActions.Keep,
            Match = RuleMatchModes.All,
            Conditions =
            [
                new FilterCondition { Field = field, Operator = op, Value = value }
            ]
        };
}
