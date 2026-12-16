using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.EntityFramework.Migrations.PostgreSQL;

public partial class UpdateInitialFilmCollection : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        UpdateCollection(migrationBuilder, source: "original", target: "revised");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        UpdateCollection(migrationBuilder, source: "revised", target: "original");
    }

    private static void UpdateCollection(MigrationBuilder migrationBuilder, string source, string target)
    {
        // Match every original value so edits and deletions made through the catalog survive.
        migrationBuilder.Sql($"""
            WITH revised AS (
                SELECT *
                FROM (VALUES
                    ('ade4a1d1-0450-44ac-a04f-9c1f4a2a6b4d', 1,
                     'Arrival',
                     'A linguist is recruited to communicate with visitors whose spacecraft have appeared around the world.',
                     'Science fiction', 116, DATE '2016-11-11'),
                    ('3ddfdfd5-c608-48b7-b74f-926a1a6bcf4a', 2,
                     'Spirited Away',
                     'A young girl takes a job in a bathhouse for spirits while looking for a way to free her parents.',
                     'Animation', 125, DATE '2001-07-20'),
                    ('6a2d695e-f606-43de-b583-4196a1c60d75', 3,
                     'The Grand Budapest Hotel',
                     'A hotel concierge and his lobby boy become entangled in a dispute over a valuable painting.',
                     'Comedy', 100, DATE '2014-03-07')
                ) AS films(id, entry_number, title, description, genre, duration, release_date)
            ),
            original AS (
                SELECT id, 'Movie ' || entry_number AS title,
                       'Description of movie ' || entry_number AS description,
                       'Genre of movie ' || entry_number AS genre,
                       120 AS duration, DATE '2026-01-01' AS release_date
                FROM revised
            )
            UPDATE "Movies" AS movie
            SET "Title" = target.title,
                "Description" = target.description,
                "Genre" = target.genre,
                "Duration" = target.duration,
                "ReleaseDate" = target.release_date
            FROM {source} AS source
            JOIN {target} AS target USING (id)
            WHERE movie."Id" = source.id
              AND movie."Title" = source.title
              AND movie."Description" = source.description
              AND movie."Genre" = source.genre
              AND movie."Duration" = source.duration
              AND movie."ReleaseDate" = source.release_date;
            """);
    }
}
