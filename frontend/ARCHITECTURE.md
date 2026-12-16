# Architecture

Movie App is a Vue single-page application. The [router](src/router/index.ts) maps catalog URLs to views for the list, film details, creation, and editing. Feature components and composables manage catalog interactions. Shared presentation components render form controls, pagination, loading, errors, and notifications.

## Searching for a movie

Submitting `spirited` in the [movie list](src/presentation/features/movies/components/MovieList.vue) resets pagination and loads the first page through the [list composable](src/presentation/features/movies/composables/useMovieList.ts). The [Movies API adapter](src/api/endpoints/moviesApi.ts) sends the request through the [HTTP client](src/api/http/httpClient.ts). The list shows matching titles, an empty state, or an error with a retry action.

The router uses browser history. In Azure, [Static Web Apps configuration](public/staticwebapp.config.json) rewrites browser routes to `index.html` and excludes API and asset paths from that fallback.

See the [frontend README](README.md) for setup, the [Movies API contract](../docs/research/other/technology-choices.md#movies-api-contract) for request and response behavior, and the [research sketches](../docs/research/research.md#frontend-sketches) for the film browsing and editing flows.
