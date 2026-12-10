namespace Infrastructure.WebApi.Controllers.Movies.GetMovieById;

public sealed record GetMovieByIdResponse(
    string Id,
    string Title,
    string Description,
    string Genre,
    int Duration,
    DateOnly ReleaseDate
);