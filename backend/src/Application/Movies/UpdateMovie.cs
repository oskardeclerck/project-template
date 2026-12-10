using System.ComponentModel.DataAnnotations;
using Application.Shared.Exceptions;
using Domain.Movies;
using Domain.Movies.Contracts.Repositories;
using Domaincrafters.Application;
using Microsoft.Extensions.Logging;

namespace Application.Movies;

public sealed record UpdateMovieInput(
    string Id,
    string Title,
    string Description,
    string Genre,
    int Duration,
    DateOnly ReleaseDate
);

public sealed class UpdateMovie(
    IMovieRepository movieRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdateMovie> logger
    ) : IUseCase<UpdateMovieInput, Task>
{
    public async Task Execute(UpdateMovieInput input)
    {
        if (!Guid.TryParse(input.Id, out Guid parsedGuid))
        {
            throw new ValidationException($"{input.Id} is not a valid guid.");
        }

        MovieId movieId = new(parsedGuid.ToString());

        Movie movie = (await movieRepository.ById(movieId))
            .OrElseThrow(()
                => new NotFoundException($"Movie with id {movieId.Value} not found."));

        movie.Update(input.Title, input.Description, input.Genre, input.Duration, input.ReleaseDate);
        
        await movieRepository.Save(movie);
        
        await unitOfWork.Do();
        
        logger.LogInformation("Movie {MovieId} updated", movie.Id.Value);
    }
}