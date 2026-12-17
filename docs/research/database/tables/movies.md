# Movies table

Movie App stores its catalog in PostgreSQL 18. This is the data model of the example application; a new project should design its own tables for its requirements. The [Movies schema](../schema.svg) represents the table from the [EF Core migration](../../../../backend/src/Infrastructure/Persistence/EntityFramework/Migrations/PostgreSQL/20260613141538_CreateMoviesTable.cs).

## Film metadata

| Field | Role in the catalog |
| --- | --- |
| ID | Stable identifier used to open, edit, or delete a movie. |
| Title | Display name and title-search input. Different films can share a title. |
| Description | Short synopsis shown on the details page. |
| Genre | Single text label describing the film. |
| Duration | Running time in whole minutes. |
| Release date | One recorded calendar date for the film. Release dates can vary by market. |

## Integrity and access patterns

- The application generates a `MovieId` based on a UUID (a unique identifier). PostgreSQL stores it as text and enforces a primary key: every row must have a unique identifier that cannot be null (missing). A separate ID lets the application identify a movie even when its title changes or several films have the same title. Each movie record is independent.
- Every column is required. PostgreSQL enforces field types and declared text limits. The [Movie domain model](../../../../backend/src/Domain/Movies/Movie.cs) also rejects blank text and durations outside 1–600 minutes. Application-level validation gives useful feedback before saving. The database enforces its declared types, required values, primary key and lengths even for direct SQL writes; the example does not have database check constraints for nonblank values or the duration range.
- The write context saves new rows, changes and deletions. The read context retrieves movie list and detail data from the same table. See [backend architecture](../../../../backend/ARCHITECTURE.md) for how those operations reach the database.
- The list filters by a case-insensitive title substring and orders by title, then ID. It counts and retrieves rows in separate queries, so a concurrent write can affect the count or page between reads.

## Initial collection

The [collection migration](../../../../backend/src/Infrastructure/Persistence/EntityFramework/Migrations/PostgreSQL/20261216173000_UpdateInitialFilmCollection.cs) updates only untouched initial entries in an existing database. A fresh database includes *Arrival*, *Spirited Away*, and *The Grand Budapest Hotel*. Dates are the US release for *Arrival* and *The Grand Budapest Hotel* and the Japanese release for *Spirited Away*. Runtime and release references are [Paramount](https://www.paramount.com/movies/arrival), [Studio Ghibli](https://www.ghibli.jp/works/chihiro/), and [Criterion](https://www.criterion.com/films/29601-the-grand-budapest-hotel). US release dates are documented by [The Numbers for Arrival](https://www.the-numbers.com/movie/Arrival-(2016)) and [Box Office Mojo for The Grand Budapest Hotel](https://www.boxofficemojo.com/release/rl475497985/).

## Representative check

Search for `spirited` and open *Spirited Away* using the ID returned by the list. Add a movie with complete metadata and open it by its generated ID. Setting its duration to zero minutes leaves the stored row unchanged. Deleting the movie makes subsequent detail requests for that ID return `404`.

## Legend

EF Core means Entity Framework Core, ID means identifier, and UUID means universally unique identifier. Types and lengths in the schema use PostgreSQL notation.
