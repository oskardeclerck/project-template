# Architecture

Movie App is a Vue single-page application: the browser loads the web app once, and the router changes the displayed page. The [router](src/router/index.ts) maps catalog URLs to views for the list, film details, creation, and editing. Feature components display and manage movie-specific interactions. Composables are reusable functions that manage application state and behavior. Shared presentation components render form controls, pagination, loading, errors and notifications.

Keeping API calls in adapters and state changes in composables lets a view focus on what it displays. Shared controls and notifications keep common interactions consistent instead of implementing them separately in each feature.

## Searching for a movie

1. A visitor submits `spirited` in the [movie list](src/presentation/features/movies/components/MovieList.vue).
2. The [list composable](src/presentation/features/movies/composables/useMovieList.ts) resets pagination and loads the first page. The [Movies API adapter](src/api/endpoints/moviesApi.ts) sends the request through the [HTTP client](src/api/http/httpClient.ts).
3. When the API responds, the list shows matching titles, an empty state, or an error with a retry action.

The router uses browser history so URLs can be shared and opened directly. In Azure, [Static Web Apps configuration](public/staticwebapp.config.json) rewrites browser routes to `index.html` and excludes API and asset paths from that fallback. This lets a direct link to a movie load the router while preserving normal API responses and missing-file errors.

See the [frontend README](README.md) for setup, the [Movies API contract](../docs/research/other/technology-choices.md#movies-api-contract) for request and response behavior, and the [research sketches](../docs/research/research.md#frontend-sketches) for the film browsing and editing flows.
