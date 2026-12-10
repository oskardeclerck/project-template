using Domain.Movies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityFramework.Configurations.Movies;

public sealed class MovieDomainConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder
            .ToTable("Movies");

        builder
            .HasKey(movie => movie.Id);

        builder
            .Property(movie => movie.Id)
            .HasConversion(
                id => id.Value,
                value => new MovieId(value))
            .ValueGeneratedNever();

        builder
            .Property(movie => movie.Title)
            .IsRequired()
            .HasMaxLength(Movie.MaxTitleLength);

        builder.Property(movie => movie.Description)
            .IsRequired()
            .HasMaxLength(Movie.MaxDescriptionLength);

        builder.Property(movie => movie.Genre)
            .IsRequired()
            .HasMaxLength(Movie.MaxGenreLength);

        builder.Property(movie => movie.Duration)
            .IsRequired();

        builder.Property(movie => movie.ReleaseDate)
            .IsRequired();
    }
}