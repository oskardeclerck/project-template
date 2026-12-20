<script setup lang="ts">
import { onMounted } from 'vue'
import { routeNames } from '@/router/routeNames'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import { useMovieList } from '@/presentation/features/movies/composables/useMovieList'
import LoadingIndicator from '@/presentation/shared/components/LoadingIndicator.vue'
import ErrorMessageWithRetry from '@/presentation/shared/components/ErrorMessageWithRetry.vue'
import PaginationControls from '@/presentation/shared/components/PaginationControls.vue'
import BaseButton from '@/presentation/shared/components/BaseButton.vue'
import FormField from '@/presentation/shared/components/FormField.vue'
import { paginationSettings } from '@/presentation/shared/constants/paginationSettings'

const {
  movies,
  pagination,
  search,
  appliedSearch,
  pageNumber,
  pageSize,
  isGettingMovies,
  getMoviesErrorPresentation,
  getMovies,
  searchMovies,
  clearSearch,
  changePageNumber,
  changePageSize,
} = useMovieList()

onMounted(getMovies)
</script>

<template>
  <div class="catalog">
    <form
      class="movie-search panel"
      role="search"
      aria-label="Movies"
      @submit.prevent="searchMovies"
    >
      <FormField
        class="search-field"
        id="search"
        label="Search movies"
        v-slot="{ inputAttributes }"
      >
        <input
          v-bind="inputAttributes"
          v-model="search"
          name="search"
          :disabled="isGettingMovies"
          type="search"
        />
      </FormField>
      <BaseButton type="submit" :disabled="isGettingMovies" disabled-label="Searching…">
        Search
      </BaseButton>
      <BaseButton
        v-if="search || appliedSearch"
        type="button"
        :disabled="isGettingMovies"
        disabled-label="Clear search"
        @click="clearSearch"
      >
        Clear search
      </BaseButton>
    </form>

    <div class="catalog-results">
      <LoadingIndicator v-if="isGettingMovies" />

      <ErrorMessageWithRetry
        v-else-if="getMoviesErrorPresentation"
        error-message="Failed to load movies."
        retry-label="Try loading movies again"
        @retry="getMovies"
      />

      <p v-else-if="movies.length === 0" class="empty-results panel" role="status">
        <template v-if="appliedSearch">No movies found for "{{ appliedSearch }}".</template>
        <template v-else>There are no movies yet.</template>
      </p>

      <ul v-else class="movie-list" role="list">
        <li v-for="movie in movies" :key="movie.id">
          <BaseLink :to="{ name: routeNames.movieDetails, params: { id: movie.id } }">
            <span>{{ movie.title }}</span>
            <span class="movie-arrow" aria-hidden="true">↗</span>
          </BaseLink>
        </li>
      </ul>

      <PaginationControls
        v-if="pagination && pagination.totalPages > 0"
        :page-number="pageNumber"
        :page-size="pageSize"
        :total-pages="pagination.totalPages"
        :page-size-options="paginationSettings.pageSizeOptions"
        :is-loading="isGettingMovies"
        @page-number-changed="changePageNumber"
        @page-size-changed="changePageSize"
      />
    </div>
  </div>
</template>

<style scoped>
.catalog {
  display: grid;
  gap: clamp(1.25rem, 3vw, 2.75rem);
  align-items: start;
}

.movie-search {
  display: flex;
  flex-wrap: wrap;
  align-items: end;
  gap: 0.65rem;
  padding: clamp(0.85rem, 2.2vw, 1.5rem);
}

.search-field {
  flex: 1 1 12rem;
}

.search-field input {
  inline-size: 100%;
}

.catalog-results {
  min-inline-size: 0;
  min-block-size: min(22rem, 42svh);
}

.movie-list {
  padding: 0 1rem;
  border: var(--stroke) solid var(--line);
  border-radius: var(--corner-panel);
  background: var(--surface);
  list-style: none;
}

.movie-list li + li {
  border-block-start: var(--stroke) solid var(--line);
}

.movie-list a {
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  align-items: center;
  gap: 1rem;
  min-block-size: 3.75rem;
  padding: 0.55rem clamp(0.1rem, 1vw, 0.75rem);
  color: var(--ink);
  font-family: var(--type-display), system-ui, sans-serif;
  font-size: clamp(1.125rem, 1.03rem + 0.5vw, 1.5rem);
  font-weight: 650;
  letter-spacing: -0.026em;
  line-height: 1.2;
  text-decoration: none;
}

.movie-list a:is(:hover, :focus-visible) {
  color: var(--accent);
  text-decoration: underline;
  text-decoration-thickness: var(--stroke);
}

.movie-arrow {
  display: grid;
  inline-size: 2rem;
  aspect-ratio: 1;
  place-items: center;
  border: var(--stroke) solid var(--line);
  border-radius: 50%;
  color: var(--accent);
  font-family: var(--type-body), system-ui, sans-serif;
  font-size: 1rem;
  line-height: 1;
  transition:
    transform var(--feedback-time) var(--ease-out),
    background-color var(--feedback-time) var(--ease-out);
}

.movie-list a:is(:hover, :focus-visible) .movie-arrow {
  background: var(--surface-selected);
}

@media (prefers-reduced-motion: no-preference) {
  .movie-list a:is(:hover, :focus-visible) .movie-arrow {
    transform: translateX(0.18rem);
  }
}

.empty-results {
  padding: var(--panel-inset);
  color: var(--ink-secondary);
}

@media (min-width: 56rem) {
  .catalog {
    grid-template-columns: minmax(14rem, 0.35fr) minmax(0, 1fr);
  }

  .search-field {
    flex-basis: 100%;
  }
}
</style>
