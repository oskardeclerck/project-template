using System.ComponentModel.DataAnnotations;
using Domain.Movies;
using Infrastructure.WebApi.Shared.Attributes;

namespace Infrastructure.WebApi.Controllers.Movies.CreateMovie;

public sealed record CreateMovieRequest
{
    [NotBlank(ErrorMessage = "{0} must not be blank.")]
    [MaxLength(Movie.MaxTitleLength,  ErrorMessage = "{0} must be at most {1} characters long.")]
    public required string Title { get; init; }
    
    [NotBlank(ErrorMessage = "{0} must not be blank.")]
    [MaxLength(Movie.MaxDescriptionLength, ErrorMessage = "{0} must be at most {1} characters long.")]
    public required string Description { get; init; }
    
    [NotBlank(ErrorMessage = "{0} must not be blank.")]
    [MaxLength(Movie.MaxGenreLength, ErrorMessage = "{0} must be at most {1} characters long.")]
    public required string Genre { get; init; }
    
    [Range(Movie.MinDuration, Movie.MaxDuration, ErrorMessage = "{0} must be between {1} and {2} minutes.")]
    public required int Duration { get; init; }
    
    public required DateOnly ReleaseDate { get; init; }
}