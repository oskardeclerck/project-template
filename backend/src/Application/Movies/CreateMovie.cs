using Domain.Movies;
using Domain.Movies.Contracts.Repositories;
using Domaincrafters.Application;
using Microsoft.Extensions.Logging;

namespace Application.Movies;

public sealed record CreateMovieInput(
    string Title,
    string Description,
    string Genre,
    int Duration,
    DateOnly ReleaseDate
);

public sealed class CreateMovie(
    IMovieRepository movieRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateMovie> logger
) : IUseCase<CreateMovieInput, Task<string>>
{
    public async Task<string> Execute(CreateMovieInput input)
    {
        Movie newMovie = Movie.Create(
            input.Title,
            input.Description,
            input.Genre,
            input.Duration,
            input.ReleaseDate
        );
        
        await movieRepository.Save(newMovie);
        
        await unitOfWork.Do();
        
        logger.LogInformation("Movie {MovieId} created", newMovie.Id.Value);
        
        return newMovie.Id.Value;
    }
}
