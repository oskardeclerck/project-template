using System.ComponentModel.DataAnnotations;
using Application.Shared.Exceptions;
using Domain.Movies;
using Domain.Movies.Contracts.Repositories;
using Domaincrafters.Application;
using Microsoft.Extensions.Logging;

namespace Application.Movies;

public sealed record DeleteMovieInput(string Id);

public sealed class DeleteMovie(
    IMovieRepository movieRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeleteMovie> logger
) : IUseCase<DeleteMovieInput, Task>
{
    public async Task Execute(DeleteMovieInput input)
    {
        if (!Guid.TryParse(input.Id, out Guid parsedGuid))
        {
            throw new ValidationException($"{input.Id} is not a valid guid.");
        }

        MovieId movieId = new(parsedGuid.ToString());

        Movie movie = (await movieRepository.ById(movieId))
            .OrElseThrow(()
                => new NotFoundException($"Movie with id {movieId.Value} not found."));

        await movieRepository.Remove(movie);

        await unitOfWork.Do();
        
        logger.LogInformation("Movie {MovieId} deleted", movieId.Value);
    }
}
