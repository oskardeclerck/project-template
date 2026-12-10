using Domain.Movies;
using Domain.Shared.Exceptions;

namespace UnitTests.Domain.Movies;

public class MovieTests
{
    private const string ValidTitle = "Title";
    private const string ValidDescription = "Description";
    private const string ValidGenre = "Genra";
    private const int ValidDuration = 120;
    private static readonly DateOnly ValidReleaseDate = new(2026, 1, 1);

    [Fact]
    public void Create_WithValidValuesWithoutId_CreatesMovie()
    {
        // Arrange
        
        // Act
        Movie movie = Movie.Create(
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate
        );

        // Assert
        Assert.NotNull(movie.Id);
        Assert.Equal(ValidTitle, movie.Title);
        Assert.Equal(ValidDescription, movie.Description);
        Assert.Equal(ValidGenre, movie.Genre);
        Assert.Equal(ValidDuration, movie.Duration);
        Assert.Equal(ValidReleaseDate, movie.ReleaseDate);
    }

    [Fact]
    public void Create_WithValidValuesWithId_CreatesMovie()
    {
        // Arrange
        MovieId id = new MovieId();
        
        // Act
        Movie movie = Movie.Create(
            ValidTitle,
            ValidDescription,
            ValidGenre,
            ValidDuration,
            ValidReleaseDate,
            id
        );

        // Assert
        Assert.Same(id, movie.Id);
        Assert.Equal(ValidTitle, movie.Title);
        Assert.Equal(ValidDescription, movie.Description);
        Assert.Equal(ValidGenre, movie.Genre);
        Assert.Equal(ValidDuration, movie.Duration);
        Assert.Equal(ValidReleaseDate, movie.ReleaseDate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankTitle_ThrowsDomainRuleViolationException(string? title)
    {
        // Arrange

        // Act & Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            Movie.Create(
                title!,
                ValidDescription,
                ValidGenre,
                ValidDuration,
                ValidReleaseDate)
            );
    }

    [Fact]
    public void Create_WithTitleExceedingMaximumLength_ThrowsDomainRuleViolationException()
    {
        // Arrange
        string titleWithExceedingMaximumLength = new('T', Movie.MaxTitleLength + 1);

        // Act & Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            Movie.Create(
                titleWithExceedingMaximumLength,
                ValidDescription,
                ValidGenre,
                ValidDuration,
                ValidReleaseDate)
            );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankDescription_ThrowsDomainRuleViolationException(string? description)
    {
        // Arrange

        // Act & Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            Movie.Create(
                ValidTitle,
                description!,
                ValidGenre,
                ValidDuration,
                ValidReleaseDate)
            );
    }

    [Fact]
    public void Create_WithDescriptionExceedingMaximumLength_ThrowsDomainRuleViolationException()
    {
        // Arrange
        string descriptionWithExceedingMaximumLength = new('D', Movie.MaxDescriptionLength + 1);

        // Act & Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            Movie.Create(
                ValidTitle,
                descriptionWithExceedingMaximumLength,
                ValidGenre,
                ValidDuration,
                ValidReleaseDate));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankGenre_ThrowsDomainRuleViolationException(string? genre)
    {
        // Arrange

        // Act & Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            Movie.Create(
                ValidTitle,
                ValidDescription,
                genre!,
                ValidDuration,
                ValidReleaseDate));
    }

    [Fact]
    public void Create_WithGenreExceedingMaximumLength_ThrowsDomainRuleViolationException()
    {
        // Arrange
        string genreWithExceedingMaximumLength = new('G', Movie.MaxGenreLength + 1);

        // Act & Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            Movie.Create(
                ValidTitle,
                ValidDescription,
                genreWithExceedingMaximumLength,
                ValidDuration,
                ValidReleaseDate));
    }

    [Theory]
    [InlineData(Movie.MinDuration - 1)]
    [InlineData(Movie.MaxDuration + 1)]
    public void Create_WithDurationOutsideAllowedRange_ThrowsDomainRuleViolationException(int duration)
    {
        // Arrange
        
        // Act & Assert
        Assert.Throws<DomainRuleViolationException>(() =>
            Movie.Create(
                ValidTitle,
                ValidDescription,
                ValidGenre,
                duration,
                ValidReleaseDate));
    }
    
    [Fact]
    public void Update_WithValidValues_UpdatesMovie()
    {
        Movie movie = Movie.Create(
            ValidTitle,
            ValidDescription, 
            ValidGenre, 
            ValidDuration, 
            ValidReleaseDate
        );
        
        int updatedDuration = movie.Duration + 1;
        DateOnly updatedReleaseDate = movie.ReleaseDate.AddDays(1);

        movie.Update("Updated title", "Updated description", "Drama", updatedDuration, updatedReleaseDate);

        Assert.Equal("Updated title", movie.Title);
        Assert.Equal("Updated description", movie.Description);
        Assert.Equal("Drama", movie.Genre);
        Assert.Equal(updatedDuration, movie.Duration);
        Assert.Equal(updatedReleaseDate, movie.ReleaseDate);
    }

    [Theory]
    [InlineData("", "Updated description", "Drama", ValidDuration + 1)]
    [InlineData("Updated title", "", "Drama", ValidDuration + 1)]
    [InlineData("Updated title", "Updated description", "", ValidDuration + 1)]
    [InlineData("Updated title", "Updated description", "Drama", Movie.MinDuration - 1)]
    public void Update_WithInvalidValues_ThrowsDomainRuleViolationException(
        string title,
        string description,
        string genre, 
        int duration
    )
    {
        Movie movie = Movie.Create(
            ValidTitle, 
            ValidDescription, 
            ValidGenre, 
            ValidDuration, 
            ValidReleaseDate
        );

        DateOnly updatedReleaseDate = movie.ReleaseDate.AddDays(1);

        Assert.Throws<DomainRuleViolationException>(() =>
            movie.Update(title, description, genre, duration, updatedReleaseDate));

        Assert.Equal(ValidTitle, movie.Title);
        Assert.Equal(ValidDescription, movie.Description);
        Assert.Equal(ValidGenre, movie.Genre);
        Assert.Equal(ValidDuration, movie.Duration);
        Assert.Equal(ValidReleaseDate, movie.ReleaseDate);
    }
}
