# Research

This research covers Movie App, the working reference implementation included in the Project Template.

## Concept description

Movie App provides a shared film catalog. The main workflow starts with a title search in the paginated movie list and leads to a details page with the movie’s synopsis, genre, running time, and release date. The catalog supports adding, editing, and deleting movies. Browsing and editing are available without signing in.

## User stories

| Story | Acceptance example |
| --- | --- |
| As a catalog visitor, I want to search by part of a title so I can find a movie even when I remember only a few words. | Searching for `SPIRITED` returns *Spirited Away*. A search with zero matches displays an empty-results message. **Clear search** restores the full list. |
| As a catalog visitor, I want to open a movie’s details so I can check its synopsis, genre, running time, and release date. | Selecting *Spirited Away* opens its synopsis, genre, running time, and release date. If loading fails, the page offers a retry action and a link back to the list. |
| As a catalog maintainer, I want to add movies and correct their details so I can keep the collection accurate. | A valid save opens the movie details. A duration of zero minutes triggers validation feedback and leaves the catalog unchanged. |
| As a catalog maintainer, I want to remove a movie entered by mistake so I can keep the catalog accurate. | **Delete movie** removes the entry and returns to the list. |

## Technology choices

The frontend sends catalog requests to the ASP.NET Core API, which reads and writes movie records in PostgreSQL. The [technology choices](other/technology-choices.md) explain the stack and API contract. The [Movies table](database/tables/movies.md) documents stored fields and validation rules.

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
