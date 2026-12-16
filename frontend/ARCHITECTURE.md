# Architecture

Movie App is a Vue single-page application. The [router](src/router/index.ts) maps catalog URLs to views for the list, film details, creation, and editing. Feature components and composables manage catalog interactions. Shared presentation components render form controls, pagination, loading, errors, and notifications.

## Searching for a movie

The [list component](src/presentation/features/movies/components/MovieList.vue) takes the search input. The [list composable](src/presentation/features/movies/composables/useMovieList.ts) applies the search, resets pagination, and loads results through the [Movies API adapter](src/api/endpoints/moviesApi.ts). The [HTTP client](src/api/http/httpClient.ts) makes the request and parses the response. The list shows the matching titles, an empty state, or an error with a retry action.

The router uses browser history. In Azure, [Static Web Apps configuration](public/staticwebapp.config.json) rewrites browser routes to `index.html` and excludes API and asset paths from that fallback.

See the [frontend README](README.md) for setup and the [research sketches](../docs/research/research.md#frontend-sketches) for the film browsing and editing flows.
