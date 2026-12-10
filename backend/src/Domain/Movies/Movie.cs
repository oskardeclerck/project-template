using Domain.Shared.Exceptions;
using Domaincrafters.Domain;

namespace Domain.Movies;

public sealed class MovieId(string? id = "") : UuidEntityId(id)
{
}

public sealed class Movie : Entity<MovieId>
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 1000;
    public const int MaxGenreLength = 50;
    public const int MinDuration = 1;
    public const int MaxDuration = 600;

    public string Title { get; private set; }
    public string Description { get; private set; }
    public string Genre { get; private set; }
    public int Duration { get; private set; }
    public DateOnly ReleaseDate { get; private set; }

    public static Movie Create(
        string title, 
        string description, 
        string genre, 
        int duration, 
        DateOnly releaseDate,
        MovieId? id = null
    )
    {
        id ??= new MovieId();

        Movie movie = new(id, title, description, genre, duration, releaseDate);

        movie.ValidateState();

        return movie;
    }

    private Movie(
        MovieId id, 
        string title, 
        string description, 
        string genre, 
        int duration, 
        DateOnly releaseDate
    ) : base(id)
    {
        Title = title;
        Description = description;
        Genre = genre;
        Duration = duration;
        ReleaseDate = releaseDate;
    }

    public void Update(
        string title,
        string description,
        string genre,
        int duration,
        DateOnly releaseDate
    )
    {
        EnsureValidTitle(title);
        EnsureValidDescription(description);
        EnsureValidGenre(genre);
        EnsureValidDuration(duration);

        Title = title;
        Description = description;
        Genre = genre;
        Duration = duration;
        ReleaseDate = releaseDate;
    }

    public override void ValidateState()
    {
        EnsureValidTitle(Title);
        EnsureValidDescription(Description);
        EnsureValidGenre(Genre);
        EnsureValidDuration(Duration);
    }

    private void EnsureValidTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainRuleViolationException($"{nameof(Title)} must not be blank.");
        }

        if (title.Length > MaxTitleLength)
        {
            throw new DomainRuleViolationException(
                $"{nameof(Title)} must be at most {MaxTitleLength} characters long.");
        }
    }

    private void EnsureValidDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainRuleViolationException($"{nameof(Description)} must not be blank.");
        }

        if (description.Length > MaxDescriptionLength)
        {
            throw new DomainRuleViolationException(
                $"{nameof(Description)} must be at most {MaxDescriptionLength} characters long.");
        }
    }

    private void EnsureValidGenre(string genre)
    {
        if (string.IsNullOrWhiteSpace(genre))
        {
            throw new DomainRuleViolationException($"{nameof(Genre)} must not be blank.");
        }

        if (genre.Length > MaxGenreLength)
        {
            throw new DomainRuleViolationException(
                $"{nameof(Genre)} must be at most {MaxGenreLength} characters long.");
        }
    }

    private void EnsureValidDuration(int duration)
    {
        if (duration is < MinDuration or > MaxDuration)
        {
            throw new DomainRuleViolationException(
                $"{nameof(Duration)} must be between {MinDuration} and {MaxDuration} minutes.");
        }
    }
}
