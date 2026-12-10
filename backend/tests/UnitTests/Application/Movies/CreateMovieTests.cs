using Application.Movies;
using Domain.Movies;
using Domain.Shared.Exceptions;
using UnitTests.Application.Movies.Fakes.Repositories;
using UnitTests.Application.Shared.Fakes;

namespace UnitTests.Application.Movies;

public class CreateMovieTests
{
    private readonly FakeMovieRepository _movieRepository = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeLogger<CreateMovie> _logger = new();
    private readonly CreateMovie _useCase;
    
    private const string ValidTitle = "Title";
    private const string ValidDescription = "Description";
    private const string ValidGenre = "Genra";
    private const int ValidDuration = 120;
    private static readonly DateOnly ValidReleaseDate = new(2026, 1, 1);

    public CreateMovieTests()
    {
        _useCase = new(_movieRepository, _unitOfWork, _logger);
    }

    [Fact]
    public async Task Execute_WithValidInput_ShouldCreateMovie()
    {
        // Arrange
        CreateMovieInput input = new(
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );
        
        // Act
        await _useCase.Execute(input);
        
        // Assert
        Movie movie = Assert.Single(_movieRepository.Movies);
        
        Assert.Equal(ValidTitle, movie.Title);
        Assert.Equal(ValidDescription, movie.Description);
        Assert.Equal(ValidGenre, movie.Genre);
        Assert.Equal(ValidDuration, movie.Duration);
        Assert.Equal(ValidReleaseDate, movie.ReleaseDate);
        
        Assert.Single(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithInvalidInput_ShouldThrowException()
    {
        // Arrange
        CreateMovieInput input = new(
            "",
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );
        
        // Act & Assert
        await Assert.ThrowsAsync<DomainRuleViolationException>(async () => await _useCase.Execute(input));
        Assert.Empty(_movieRepository.Movies);
        Assert.Empty(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithValidInputAndRepositoryException_ShouldThrowException()
    {
        // Arrange
        CreateMovieInput input = new(
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );
        
        _movieRepository.Exception = new Exception("Database Error");
        
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(async () => await _useCase.Execute(input));
        Assert.Empty(_movieRepository.Movies);
        Assert.Empty(_logger.LoggedMessages);
    }
}
