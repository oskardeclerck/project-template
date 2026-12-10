using System.ComponentModel.DataAnnotations;
using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Queries;
using Application.Shared.Exceptions;
using Domain.Movies;
using Domaincrafters.Application;

namespace Application.Movies;

public sealed record GetMovieByIdInput(string Id);

public sealed class GetMovieById(
    IGetMovieByIdQuery getMovieByIdQuery
) : IUseCase<GetMovieByIdInput, Task<MovieData>>
{
    public async Task<MovieData> Execute(GetMovieByIdInput input)
    {
        if (!Guid.TryParse(input.Id, out Guid parsedGuid))
        {
            throw new ValidationException($"{input.Id} is not a valid guid.");
        }

        MovieId movieId = new(parsedGuid.ToString());

        MovieData movie = (await getMovieByIdQuery.ById(movieId.Value))
            .OrElseThrow(()
                => new NotFoundException($"Movie with id {movieId.Value} not found."));

        return movie;
    }
}