namespace Main.Modules.Shared.Extensions;

public static class ConfigurationExtensions
{
    public static string GetRequiredString(
        this IConfiguration configuration,
        string key
    )
    {
        string? value = configuration.GetValue<string>(key);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Missing required configuration value for key '{key}'.");
        }

        return value;
    }
}
