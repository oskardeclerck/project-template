namespace Infrastructure.WebApi.Controllers.Movies.GetMovies;

public sealed record GetMoviesItemResponse(
    string Id,
    string Title,
    string Description,
    string Genre,
    int Duration, 
    DateOnly ReleaseDate
);