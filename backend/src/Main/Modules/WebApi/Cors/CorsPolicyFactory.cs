using Microsoft.AspNetCore.Cors.Infrastructure;

namespace Main.Modules.WebApi.Cors;

public static class CorsPolicyFactory
{
    public static IReadOnlyDictionary<string, CorsPolicy> Create(
        IEnumerable<CorsOriginConfiguration> corsOriginConfigurations,
        string configurationKey
    )
    {
        Dictionary<string, CorsPolicy> corsPolicies = new(StringComparer.OrdinalIgnoreCase);

        foreach (CorsOriginConfiguration corsOriginConfiguration in corsOriginConfigurations)
        {
            Validate(corsOriginConfiguration, configurationKey);

            CorsPolicy policy = new CorsPolicyBuilder()
                .WithOrigins(corsOriginConfiguration.Origin)
                .WithHeaders(corsOriginConfiguration.AllowedHeaders)
                .WithMethods(corsOriginConfiguration.AllowedMethods)
                .Build();

            if (!corsPolicies.TryAdd(corsOriginConfiguration.Origin, policy))
            {
                throw new InvalidOperationException(
                    $"Configuration value for key '{configurationKey}' contains duplicate origin '{corsOriginConfiguration.Origin}'."
                );
            }
        }

        return corsPolicies;
    }

    private static void Validate(
        CorsOriginConfiguration corsOriginConfiguration,
        string configurationKey
    )
    {
        if (
            !Uri.TryCreate(corsOriginConfiguration.Origin, UriKind.Absolute, out Uri? origin) ||
            (origin.Scheme != Uri.UriSchemeHttp && origin.Scheme != Uri.UriSchemeHttps) ||
            origin.AbsolutePath != "/" ||
            !string.IsNullOrEmpty(origin.Query) ||
            !string.IsNullOrEmpty(origin.Fragment) ||
            corsOriginConfiguration.Origin.EndsWith('/')
        )
        {
            throw new InvalidOperationException($"Configuration value for key '{configurationKey}' contains invalid origin. An origin must contain only an HTTP or HTTPS scheme, host, and optional port, without a trailing slash.");
        }

        ValidateRequiredValues(
            corsOriginConfiguration.AllowedHeaders,
            configurationKey,
            corsOriginConfiguration.Origin,
            nameof(corsOriginConfiguration.AllowedHeaders)
        );
        ValidateRequiredValues(
            corsOriginConfiguration.AllowedMethods,
            configurationKey,
            corsOriginConfiguration.Origin,
            nameof(corsOriginConfiguration.AllowedMethods)
        );
    }

    private static void ValidateRequiredValues(
        string[] values,
        string configurationKey,
        string origin,
        string propertyName
    )
    {
        if (values.Length == 0 || values.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException($"Configuration value for key '{configurationKey}' requires non-empty '{propertyName}' values for origin '{origin}'.");
        }
    }
}
