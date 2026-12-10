using System.ComponentModel.DataAnnotations;
using Application.Movies;
using Application.Shared.Exceptions;
using Domain.Movies;
using UnitTests.Application.Movies.Fakes.Repositories;
using UnitTests.Application.Shared.Fakes;

namespace UnitTests.Application.Movies;

public class DeleteMovieTests
{
    private readonly FakeMovieRepository _movieRepository = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeLogger<DeleteMovie> _logger = new();
    private readonly DeleteMovie _useCase;

    private const string ValidTitle = "Title";
    private const string ValidDescription = "Description";
    private const string ValidGenre = "Genra";
    private const int ValidDuration = 120;
    private static readonly DateOnly ValidReleaseDate = new(2026, 1, 1);
    private readonly Movie _existingMovie;
    
    public DeleteMovieTests()
    {
        _existingMovie = Movie.Create(
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );
        
        _movieRepository.Movies.Add(_existingMovie);
        
        _useCase = new(_movieRepository, _unitOfWork, _logger);
    }

    [Fact]
    public async Task Execute_WithValidInput_ShouldDeleteMovie()
    {
        // Arrange
        DeleteMovieInput input = new(_existingMovie.Id.Value);
        
        // Act
        await _useCase.Execute(input);
        
        // Assert
        Assert.Empty(_movieRepository.Movies);
        Assert.Single(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithInvalidInput_ShouldThrowValidationException()
    {
        // Arrange
        DeleteMovieInput input = new("invalid-id");

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(async () => await _useCase.Execute(input));
        Assert.Single(_movieRepository.Movies);
        Assert.Empty(_logger.LoggedMessages);
    }
    
    [Fact]
    public async Task Execute_WithInvalidInput_ShouldThrowNotFoundException()
    {
        // Arrange
        MovieId nonExistentId = new MovieId();
        DeleteMovieInput input = new(nonExistentId.Value);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(async () => await _useCase.Execute(input));
        Assert.Single(_movieRepository.Movies);
        Assert.Empty(_logger.LoggedMessages);
    }
    
    [Fact]
    public async Task Execute_WithValidInputAndRepositoryException_ShouldThrowException()
    {
        // Arrange
        DeleteMovieInput input = new(_existingMovie.Id.Value);
        
        _movieRepository.Exception = new Exception("Database Error");
        
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(async () => await _useCase.Execute(input));
        Assert.Single(_movieRepository.Movies);
        Assert.Empty(_logger.LoggedMessages);
    }
}