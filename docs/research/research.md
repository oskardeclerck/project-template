# Research

## Concept description

Movie App is a film catalog for keeping track of movies and looking up the details of a title. Its main workflow starts with a title search and leads to a film page with its synopsis, genre, runtime, and release date. A person maintaining the collection can add new films, correct existing entries, and remove entries that no longer belong in the catalog.

The current scope covers a shared catalog with title search, pagination, film details, and catalog editing. Browsing and editing are available in the same session without signing in.

## User stories

| Story | Acceptance example |
| --- | --- |
| As a catalog visitor, I want to search by part of a title so I can find a film even when I remember only a few words. | Searching for `BUDAPEST` returns *The Grand Budapest Hotel*. A search with zero matches displays an empty-results message, and **Clear search** restores the full list. |
| As a catalog visitor, I want to open a film’s details so I can check its genre, runtime, and release date. | Select *Spirited Away* from the list to see its synopsis and metadata. If the details cannot load, use the retry action or return to the movies list. |
| As a catalog maintainer, I want to add a film and correct its details so I can keep the collection accurate. | Enter a title, synopsis, genre, runtime in minutes, and release date. A valid save opens the details page. A runtime of 0 shows validation feedback and leaves the record unchanged. |
| As a catalog maintainer, I want to remove a film that was entered by mistake so the catalog stays accurate. | Choose **Delete movie** from the film’s details. A successful deletion returns to the list, where the entry is no longer present. |

## Technology choices

Vue, TypeScript, and Vite provide the browser application. ASP.NET Core on .NET 10 handles catalog requests and validation. PostgreSQL stores the collection, with EF Core and Npgsql handling reads and writes. GitHub Actions and Terraform support the staging and production environments on Azure.

The [technology and architecture decisions](other/technology-choices.md) describe the application boundaries, API contract, and release path. The [data model](database/tables/movies.md) explains how film metadata is stored and validated.

## C4 diagrams

### Context diagram

[The context diagram](c4/context-diagram.svg) shows the visitor, Movie App, and the external services it depends on.

### Container diagram

[The container diagram](c4/container-diagram.svg) shows how the Vue browser application, ASP.NET Core API, and PostgreSQL database work together.

## Frontend sketches

### Movies

- [Movie list](frontend-sketches/movies/movie-list.svg) shows title search, pagination, and opening a film.
- [Movie details](frontend-sketches/movies/movie-details.svg) shows film metadata and the update and delete actions.
- [Create and update a movie](frontend-sketches/movies/movie-form.svg) shows the shared form and what happens on save.
