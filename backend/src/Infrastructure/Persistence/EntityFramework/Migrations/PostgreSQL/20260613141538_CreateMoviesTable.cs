#nullable disable

using Microsoft.EntityFrameworkCore.Migrations;

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.EntityFramework.Migrations.PostgreSQL
{
    /// <inheritdoc />
    public partial class CreateMoviesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Genre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Duration = table.Column<int>(type: "integer", nullable: false),
                    ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Description", "Duration", "Genre", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { "3ddfdfd5-c608-48b7-b74f-926a1a6bcf4a", "Description of movie 2", 120, "Genre of movie 2", new DateOnly(2026, 1, 1), "Movie 2" },
                    { "6a2d695e-f606-43de-b583-4196a1c60d75", "Description of movie 3", 120, "Genre of movie 3", new DateOnly(2026, 1, 1), "Movie 3" },
                    { "ade4a1d1-0450-44ac-a04f-9c1f4a2a6b4d", "Description of movie 1", 120, "Genre of movie 1", new DateOnly(2026, 1, 1), "Movie 1" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}
