using System.ComponentModel.DataAnnotations;
using Application.Movies;
using Application.Movies.Contracts.Data;
using Application.Shared.Pagination;
using Domain.Movies;
using UnitTests.Application.Movies.Fakes.Queries;

namespace UnitTests.Application.Movies;

public class GetMoviesTests
{
    private readonly FakeGetMoviesQuery _getMoviesQuery = new();
    private readonly GetMovies _useCase;

    private const string ValidTitle = "Title";
    private const string ValidDescription = "Description";
    private const string ValidGenre = "Genre";
    private const int ValidDuration = 120;
    private static readonly DateOnly ValidReleaseDate = new(2026, 1, 1);
    private readonly MovieData _existingMovie;

    public GetMoviesTests()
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

        _getMoviesQuery.Movies.Add(_existingMovie);

        _useCase = new(_getMoviesQuery);
    }

    [Fact]
    public async Task Execute_WithValidInput_ShouldGetMovies()
    {
        // Arrange
        const int inputPageNumber = 1;
        const int inputPageSize = 1;
        GetMoviesInput input = new(ValidTitle, inputPageNumber, inputPageSize);
        
        const int expectedTotalRecords = 1;
        const int expectedTotalPages = 1;

        // Act
        PagedResult<MovieData> result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        MovieData movie = Assert.Single(result.Items);

        Assert.Equal(_existingMovie.Id, movie.Id);
        Assert.Equal(_existingMovie.Title, movie.Title);
        Assert.Equal(_existingMovie.Description, movie.Description);
        Assert.Equal(_existingMovie.Genre, movie.Genre);
        Assert.Equal(_existingMovie.Duration, movie.Duration);
        Assert.Equal(_existingMovie.ReleaseDate, movie.ReleaseDate);

        Assert.Equal(inputPageNumber, result.Pagination.PageNumber);
        Assert.Equal(inputPageSize, result.Pagination.PageSize);
        Assert.Equal(expectedTotalRecords, result.TotalRecords);
        Assert.Equal(expectedTotalPages, result.TotalPages);
    }

    [Fact]
    public async Task Execute_WithoutSearchAndPagination_ShouldGetMoviesWithDefaultPagination()
    {
        // Arrange
        GetMoviesInput input = new(null, null, null);

        const int expectedTotalRecords = 1;
        const int expectedTotalPages = 1;
        
        // Act
        PagedResult<MovieData> result = await _useCase.Execute(input);

        // Assert
        MovieData movie = Assert.Single(result.Items);
        Assert.Equal(_existingMovie.Id, movie.Id);
        Assert.Equal(Pagination.FirstPageNumber, result.Pagination.PageNumber);
        Assert.Equal(Pagination.DefaultPageSize, result.Pagination.PageSize);
        Assert.Equal(expectedTotalRecords, result.TotalRecords);
        Assert.Equal(expectedTotalPages, result.TotalPages);
    }

    [Fact]
    public async Task Execute_WithNonMatchingSearch_ShouldGetEmptyPage()
    {
        // Arrange
        const int inputPageNumber = 1;
        const int inputPageSize = 1;
        GetMoviesInput input = new("Nonexistent Movie", inputPageNumber, inputPageSize);

        const int expectedTotalRecords = 0;
        const int expectedTotalPages = 0;
        
        // Act
        PagedResult<MovieData> result = await _useCase.Execute(input);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(expectedTotalRecords, result.TotalRecords);
        Assert.Equal(expectedTotalPages, result.TotalPages);
    }

    [Fact]
    public async Task Execute_WithLargePageNumber_ShouldGetEmptyPage()
    {
        // Arrange
        const int inputPageNumber = 1_073_741_825;
        const int inputPageSize = 4;
        GetMoviesInput input = new(ValidTitle, inputPageNumber, inputPageSize);

        // Act
        PagedResult<MovieData> result = await _useCase.Execute(input);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(inputPageNumber, result.Pagination.PageNumber);
        Assert.Equal(1, result.TotalRecords);
        Assert.Equal(1, result.TotalPages);
    }

    [Fact]
    public async Task Execute_WithInvalidPageNumber_ShouldThrowValidationException()
    {
        // Arrange
        const int inputPageNumber = Pagination.MinPageNumber - 1;
        const int inputPageSize = 1;
        GetMoviesInput input = new(ValidTitle, inputPageNumber, inputPageSize);

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(async () => await _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithInvalidPageSize_ShouldThrowValidationException()
    {
        // Arrange
        const int inputPageNumber = 1;
        const int inputPageSize = Pagination.MinPageSize - 1;
        GetMoviesInput input = new(ValidTitle, inputPageNumber, inputPageSize);

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(async () => await _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithValidInputAndQueryException_ShouldThrowException()
    {
        // Arrange
        const int inputPageNumber = 1;
        const int inputPageSize = 1;
        GetMoviesInput input = new(ValidTitle, inputPageNumber, inputPageSize);

        _getMoviesQuery.Exception = new Exception("Database Error");

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(async () => await _useCase.Execute(input));
    }
}
