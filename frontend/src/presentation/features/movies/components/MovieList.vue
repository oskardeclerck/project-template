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

      <p v-else-if="movies.length === 0" class="empty-results" role="status">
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
  grid-template-columns: minmax(0, 1fr);
  align-items: start;
  gap: clamp(1.25rem, 3vw, 3rem);
  inline-size: 100%;
}

.movie-search {
  display: flex;
  align-items: end;
  flex-wrap: wrap;
  gap: 0.75rem;
  padding: 1.125rem;
  border-block-start: 0.1875rem solid var(--color-text);
}

.search-field {
  flex: 1 1 10rem;
  min-inline-size: 0;
}

.catalog-results {
  display: grid;
  min-inline-size: 0;
  gap: 1rem;
}

.movie-list {
  padding: 0;
  border-block-start: var(--rule) solid var(--color-text);
  list-style: none;
}

.movie-list li {
  border-block-end: var(--rule) solid var(--color-border);
}

.movie-list a {
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  align-items: center;
  gap: clamp(0.625rem, 2vw, 1.75rem);
  min-block-size: 4.125rem;
  padding: 0.65rem 0.75rem 0.65rem 0;
  color: var(--color-text);
  font-family: var(--font-heading), serif;
  font-size: clamp(1.4rem, 1.1rem + 1vw, 2.125rem);
  line-height: 1.15;
  text-decoration: none;
}

.movie-list a::before {
  content: '';
  align-self: stretch;
  inline-size: 0.375rem;
  background: repeating-linear-gradient(var(--color-border) 0 0.25rem, transparent 0.25rem 0.5rem);
}

.movie-arrow {
  display: grid;
  place-items: center;
  inline-size: 2rem;
  aspect-ratio: 1;
  border: var(--rule) solid var(--color-border);
  border-radius: 50%;
  color: var(--color-accent);
  font:
    1rem var(--font-body),
    sans-serif;
}

.movie-list a:hover,
.movie-list a:focus-visible {
  background: var(--color-surface);
}

.movie-list a:hover span:first-of-type,
.movie-list a:focus-visible span:first-of-type {
  text-decoration: underline;
  text-decoration-thickness: var(--rule);
}

.movie-list a:hover .movie-arrow,
.movie-list a:focus-visible .movie-arrow {
  border-color: var(--color-accent);
  color: var(--color-on-accent);
  background: var(--color-accent);
}

.empty-results {
  padding: 1.25rem;
  border-block: var(--rule) solid var(--color-border);
  color: var(--color-muted);
  background: var(--color-surface);
}

@media (prefers-reduced-motion: no-preference) {
  .movie-arrow {
    transition: transform 160ms ease;
  }

  .movie-list a:hover .movie-arrow,
  .movie-list a:focus-visible .movie-arrow {
    transform: translateX(0.2rem);
  }
}
</style>
