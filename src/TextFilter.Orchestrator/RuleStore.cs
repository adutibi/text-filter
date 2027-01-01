using System.Text.Json;
using TextFilter.Core.Rules;

namespace TextFilter.Orchestrator;

internal sealed class RuleStore
{
    private readonly string _path;
    private readonly Lock _gate = new();
    private List<FilterRule> _rules;

    public RuleStore(IConfiguration configuration)
    {
        var dataPath = configuration["DATA_PATH"] ?? Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataPath);
        _path = Path.Combine(dataPath, "rules.json");
        _rules = Load();
    }

    public IReadOnlyList<FilterRule> Get()
    {
        lock (_gate)
        {
            return _rules.Select(Clone).ToList();
        }
    }

    public IReadOnlyList<FilterRule> Save(IEnumerable<FilterRule> rules)
    {
        var next = rules.Select(Clone).ToList();
        Validate(next);

        lock (_gate)
        {
            _rules = next;
            File.WriteAllText(_path, JsonSerializer.Serialize(_rules, JsonOptions()));
            return _rules.Select(Clone).ToList();
        }
    }

    private List<FilterRule> Load()
    {
        if (!File.Exists(_path))
        {
            var defaults = DefaultRules.Create().ToList();
            File.WriteAllText(_path, JsonSerializer.Serialize(defaults, JsonOptions()));
            return defaults;
        }

        var json = File.ReadAllText(_path);
        var loaded = JsonSerializer.Deserialize<List<FilterRule>>(json, JsonOptions())
            ?? DefaultRules.Create().ToList();
        return loaded.Select(Clone).ToList();
    }

    private static void Validate(IEnumerable<FilterRule> rules)
    {
        foreach (var rule in rules)
        {
            RuleEngine.Validate(rule);
        }
    }

    public static string Preview(string text, IEnumerable<FilterRule> rules)
    {
        var next = rules.Select(RuleCloner.Clone).ToList();
        Validate(next);
        return RuleEngine.Apply(text ?? string.Empty, next);
    }

    private static FilterRule Clone(FilterRule rule) =>
        RuleCloner.Clone(rule);

    private static JsonSerializerOptions JsonOptions() =>
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };
}
