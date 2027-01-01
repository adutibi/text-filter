using TextFilter.Core.Filtering;

namespace TextFilter.Core.Rules;

internal static class ConditionEvaluator
{
    public static bool Matches(FilterRule rule, WordToken token)
    {
        if (rule.Conditions.Count == 0)
        {
            throw new ArgumentException("A condition rule needs at least one condition.");
        }

        return IsAny(rule.Match)
            ? rule.Conditions.Any(condition => Evaluate(condition, token))
            : rule.Conditions.All(condition => Evaluate(condition, token));
    }

    public static void Validate(FilterRule rule)
    {
        if (rule.Conditions.Count == 0)
        {
            throw new ArgumentException("A condition rule needs at least one condition.");
        }

        foreach (var condition in rule.Conditions)
        {
            Validate(condition);
        }
    }

    private static bool IsAny(string match) =>
        string.Equals(match, RuleMatchModes.Any, StringComparison.OrdinalIgnoreCase);

    private static void Validate(FilterCondition condition)
    {
        _ = ReadField(condition.Field, new WordToken("sample", "sample"));
        if (ConditionFields.IsNumeric(condition.Field))
        {
            _ = ReadNumber(condition.Value);
            EnsureNumericOperator(condition.Operator);
            return;
        }

        EnsureTextOperator(condition.Operator);
    }

    private static bool Evaluate(FilterCondition condition, WordToken token)
    {
        var field = ReadField(condition.Field, token);
        return ConditionFields.IsNumeric(condition.Field)
            ? CompareNumber(field, condition)
            : CompareText(field, condition);
    }

    private static string ReadField(string field, WordToken token) =>
        field switch
        {
            ConditionFields.Text => token.Core,
            ConditionFields.Original => token.Original,
            ConditionFields.Length => token.Core.Length.ToString(),
            ConditionFields.FirstLetter => WordMetrics.FirstLetter(token.Core),
            ConditionFields.LastLetter => WordMetrics.LastLetter(token.Core),
            ConditionFields.Middle => WordMetrics.Middle(token.Core),
            ConditionFields.VowelCount => WordMetrics.VowelCount(token.Core).ToString(),
            _ => throw new ArgumentException($"Unknown condition field '{field}'.")
        };

    private static bool CompareText(string field, FilterCondition condition)
    {
        var value = condition.Value ?? string.Empty;
        return condition.Operator switch
        {
            ConditionOperators.EqualsTo => Same(field, value),
            ConditionOperators.NotEquals => !Same(field, value),
            ConditionOperators.Contains => Contains(field, value),
            ConditionOperators.NotContains => !Contains(field, value),
            ConditionOperators.StartsWith => field.StartsWith(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperators.EndsWith => field.EndsWith(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperators.Matches => WildcardMatcher.IsMatch(field, value),
            _ => throw new ArgumentException($"Unknown text operator '{condition.Operator}'.")
        };
    }

    private static bool CompareNumber(string field, FilterCondition condition)
    {
        var left = ReadNumber(field);
        var right = ReadNumber(condition.Value);
        return condition.Operator switch
        {
            ConditionOperators.EqualsTo => left == right,
            ConditionOperators.NotEquals => left != right,
            ConditionOperators.GreaterThan => left > right,
            ConditionOperators.GreaterOrEqual => left >= right,
            ConditionOperators.LessThan => left < right,
            ConditionOperators.LessOrEqual => left <= right,
            _ => throw new ArgumentException($"Unknown number operator '{condition.Operator}'.")
        };
    }

    private static void EnsureTextOperator(string op)
    {
        if (op is ConditionOperators.EqualsTo or ConditionOperators.NotEquals
            or ConditionOperators.Contains or ConditionOperators.NotContains
            or ConditionOperators.StartsWith or ConditionOperators.EndsWith
            or ConditionOperators.Matches)
        {
            return;
        }

        throw new ArgumentException($"Unknown text operator '{op}'.");
    }

    private static void EnsureNumericOperator(string op)
    {
        if (op is ConditionOperators.EqualsTo or ConditionOperators.NotEquals
            or ConditionOperators.GreaterThan or ConditionOperators.GreaterOrEqual
            or ConditionOperators.LessThan or ConditionOperators.LessOrEqual)
        {
            return;
        }

        throw new ArgumentException($"Unknown number operator '{op}'.");
    }

    private static bool Same(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    private static bool Contains(string left, string right) =>
        left.Contains(right, StringComparison.OrdinalIgnoreCase);

    private static int ReadNumber(string value) =>
        int.TryParse(value, out var number)
            ? number
            : throw new ArgumentException($"'{value}' is not a number.");
}
