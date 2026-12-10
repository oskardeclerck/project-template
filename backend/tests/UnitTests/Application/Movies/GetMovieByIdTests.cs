using System.ComponentModel.DataAnnotations;
using Application.Movies;
using Application.Movies.Contracts.Data;
using Application.Shared.Exceptions;
using Domain.Movies;
using UnitTests.Application.Movies.Fakes.Queries;

namespace UnitTests.Application.Movies;

public class GetMovieByIdTests
{
    private readonly FakeGetMovieByIdQuery _getMovieByIdQuery = new();
    private readonly GetMovieById _useCase;
    
    private const string ValidTitle = "Title";
    private const string ValidDescription = "Description";
    private const string ValidGenre = "Genra";
    private const int ValidDuration = 120;
    private static readonly DateOnly ValidReleaseDate = new(2026, 1, 1);
    private readonly MovieData _existingMovie;
    
    public GetMovieByIdTests()
    {
        _existingMovie = new()
        {
            Id = new MovieId().Value,
            Title = ValidTitle,
            Description = ValidDescription,
            Genre = ValidGenre,
            Duration = ValidDuration,
            ReleaseDate = ValidReleaseDate
        };

        _getMovieByIdQuery.Movies.Add(_existingMovie);

        _useCase = new(_getMovieByIdQuery);
    }

    [Fact]
    public async Task Execute_WithValidInput_ShouldGetMovie()
    {
        // Arrange
        GetMovieByIdInput input = new(_existingMovie.Id);

        // Act
        MovieData result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        
        Assert.Equal(_existingMovie.Id, result.Id);
        Assert.Equal(_existingMovie.Title, result.Title);
        Assert.Equal(_existingMovie.Description, result.Description);
        Assert.Equal(_existingMovie.Genre, result.Genre);
        Assert.Equal(_existingMovie.Duration, result.Duration);
        Assert.Equal(_existingMovie.ReleaseDate, result.ReleaseDate);
    }

    [Fact]
    public async Task Execute_WithInvalidInput_ShouldThrowValidationException()
    {
        // Arrange
        GetMovieByIdInput input = new("invalid-id" );

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(async () => await _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithInvalidInput_ShouldThrowNotFoundException()
    {
        // Arrange
        MovieId nonExistentId = new MovieId();
        GetMovieByIdInput input = new(nonExistentId.Value);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(async () => await _useCase.Execute(input));
    }
    
    [Fact]
    public async Task Execute_WithValidInputAndRepositoryException_ShouldThrowException()
    {
        // Arrange
        GetMovieByIdInput input = new(_existingMovie.Id);

        _getMovieByIdQuery.Exception = new Exception("Database Error");

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(async () => await _useCase.Execute(input));
    }
}