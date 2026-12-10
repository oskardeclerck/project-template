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
  <form class="movie-search panel" role="search" aria-label="Movies" @submit.prevent="searchMovies">
    <FormField class="search-field" id="search" label="Search movies" v-slot="{ inputAttributes }">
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
        {{ movie.title }}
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
</template>

<style scoped>
.movie-search {
  display: flex;
  flex-wrap: wrap;
  align-items: end;
  gap: 0.75rem;
  margin-block-start: 0.5rem;
}

.search-field {
  flex: 1 1 18rem;
}

.movie-list {
  inline-size: 100%;
  padding: 0;
  border-block: 0.0625rem solid var(--color-border);
  list-style: none;
}

.movie-list li + li {
  border-block-start: 0.0625rem solid var(--color-border);
}

.movie-list a {
  display: block;
  padding: 0.875rem 1rem;
  color: var(--color-text);
  background: var(--color-surface);
  font-family: var(--font-heading);
  font-size: clamp(1.25rem, 1.1rem + 0.5vw, 1.625rem);
  text-decoration-color: var(--color-accent);
  text-decoration-thickness: 0.0625rem;
}

.movie-list a:hover,
.movie-list a:focus-visible {
  color: var(--color-accent-hover);
  background: var(--color-surface-hover);
}

.empty-results {
  color: var(--color-muted);
}
</style>
