# Changelog

## v1.0.0

- Browse the movie catalog with title search and pagination. Open a movie to view its synopsis, genre, duration, and release date.
- Add, edit, and delete movies. The API validates submitted data and keeps a concurrent edit from restoring a deleted movie.
- Include *Arrival*, *Spirited Away*, and *The Grand Budapest Hotel* in the initial catalog.
- Run the Vue frontend, ASP.NET Core API, and PostgreSQL database locally using the setup guides and Docker Compose.
- Verify changes with backend unit tests and frontend linting and build checks. Use GitHub Actions and Terraform to deploy to temporary staging and to production on Azure.
- Document the catalog workflows, architecture, database schema, environment setup, and release procedures.
