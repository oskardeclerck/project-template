# Changelog

## v1.0.0

- Ship the first stable version of Movie App with title search, pagination, movie details, and catalog editing.
- Add an initial collection with *Arrival*, *Spirited Away*, and *The Grand Budapest Hotel*. The migration preserves entries that have already been edited or deleted.
- Return an empty page for out-of-range pagination and prevent updates from restoring movies deleted by another request.
- Document local setup, architecture, and release procedures. Pin GitHub Actions and Terraform providers to make delivery more reproducible.

## v0.2.0 [2026-12-15]

- Configure production on a dedicated project subdomain and redirect the short hostname to its `www` form.

## v0.1.0 [2026-12-10]

- Introduce the Vue movie catalog, ASP.NET Core API, and PostgreSQL database.
- Add backend tests, Docker Compose for local development, and GitHub Actions and Terraform for staging and production.
