namespace TextFilter.Orchestrator;

internal static class RequiredSetting
{
    public static string Read(IConfiguration configuration, string name)
    {
        var value = configuration[name];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Configuration value '{name}' is required.");
        }

        return value;
    }
}
