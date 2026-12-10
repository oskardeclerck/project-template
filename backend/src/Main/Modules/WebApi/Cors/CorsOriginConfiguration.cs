namespace Main.Modules.WebApi.Cors;

public sealed record CorsOriginConfiguration
{
    public required string Origin { get; init; }

    public required string[] AllowedHeaders { get; init; }

    public required string[] AllowedMethods { get; init; }
}
