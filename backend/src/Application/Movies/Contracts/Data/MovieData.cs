namespace Application.Movies.Contracts.Data;

public sealed record MovieData
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Genre { get; init; }
    public required int Duration { get; init; }
    public required DateOnly ReleaseDate { get; init; }
}