using System.ComponentModel.DataAnnotations;
using Application.Movies;
using Application.Shared.Exceptions;
using Domain.Movies;
using Domain.Shared.Exceptions;
using UnitTests.Application.Movies.Fakes.Repositories;
using UnitTests.Application.Shared.Fakes;

namespace UnitTests.Application.Movies;

public class UpdateMovieTests
{
    private readonly FakeMovieRepository _movieRepository = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeLogger<UpdateMovie> _logger = new();
    private readonly UpdateMovie _useCase;

    private const string ValidTitle = "Title";
    private const string ValidDescription = "Description";
    private const string ValidGenre = "Genra";
    private const int ValidDuration = 120;
    private static readonly DateOnly ValidReleaseDate = new(2026, 1, 1);
    private readonly Movie _existingMovie;

    public UpdateMovieTests()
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
    public async Task Execute_WithValidInput_ShouldUpdateMovie()
    {
        // Arrange
        UpdateMovieInput input = new(
            _existingMovie.Id.Value,
            "Updated Title",
            "Updated Description",
            "Updated Genre",
            150,
            new DateOnly(2026, 2, 1)
        );

        // Act
        await _useCase.Execute(input);

        // Assert
        Movie movie = Assert.Single(_movieRepository.Movies);

        Assert.Equal(input.Id, movie.Id.Value);
        Assert.Equal(input.Title, movie.Title);
        Assert.Equal(input.Description, movie.Description);
        Assert.Equal(input.Genre, movie.Genre);
        Assert.Equal(input.Duration, movie.Duration);
        Assert.Equal(input.ReleaseDate, movie.ReleaseDate);

        Assert.Single(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithInvalidInput_ShouldThrowValidationException()
    {
        // Arrange
        UpdateMovieInput input = new(
            "invalid-id",
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );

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
        UpdateMovieInput input = new(
            nonExistentId.Value,
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(async () => await _useCase.Execute(input));
        Assert.Single(_movieRepository.Movies);
        Assert.Empty(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithInvalidInput_ShouldThrowDomainRuleViolationException()
    {
        // Arrange
        UpdateMovieInput input = new(
            _existingMovie.Id.Value,
            "",
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );

        // Act & Assert
        await Assert.ThrowsAsync<DomainRuleViolationException>(async () => await _useCase.Execute(input));
        Movie movie = Assert.Single(_movieRepository.Movies);
        Assert.Equal(ValidTitle, movie.Title);
        Assert.Empty(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithValidInputAndRepositoryException_ShouldThrowException()
    {
        // Arrange
        UpdateMovieInput input = new(
            _existingMovie.Id.Value,
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );

        _movieRepository.Exception = new Exception("Database Error");

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(async () => await _useCase.Execute(input));
        Assert.Single(_movieRepository.Movies);
        Assert.Empty(_logger.LoggedMessages);
    }
}
