<script setup lang="ts">
import { watch } from 'vue'
import { useRouter } from 'vue-router'
import { routeNames } from '@/router/routeNames'
import { useMovieDetails } from '@/presentation/features/movies/composables/useMovieDetails'
import DeleteMovieButton from '@/presentation/features/movies/components/DeleteMovieButton.vue'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import LoadingIndicator from '@/presentation/shared/components/LoadingIndicator.vue'
import ErrorMessageWithRetry from '@/presentation/shared/components/ErrorMessageWithRetry.vue'

const props = defineProps<{ id: string }>()

const router = useRouter()

const { movie, isGettingMovie, getMovieErrorPresentation, getMovieById } = useMovieDetails()

async function returnToMovies() {
  await router.push({ name: routeNames.movies })
}

watch(() => props.id, getMovieById, { immediate: true })
</script>

<template>
  <LoadingIndicator v-if="isGettingMovie" />
  <ErrorMessageWithRetry
    v-else-if="getMovieErrorPresentation"
    error-message="Failed to load movie details."
    retry-label="Try loading movie details again"
    @retry="getMovieById(id)"
  />

  <article v-else-if="movie" class="movie-details panel">
    <h2>{{ movie.title }}</h2>
    <p>{{ movie.description }}</p>
    <dl>
      <dt>Genre</dt>
      <dd>{{ movie.genre }}</dd>
      <dt>Duration</dt>
      <dd>{{ movie.duration }} minutes</dd>
      <dt>Release date</dt>
      <dd>
        <time :datetime="movie.releaseDate">{{ movie.releaseDate }}</time>
      </dd>
    </dl>
    <BaseLink
      class="button button--primary"
      :to="{ name: routeNames.updateMovie, params: { id: movie.id } }"
    >
      Update movie
    </BaseLink>
    <DeleteMovieButton :id="movie.id" @is-deleted="returnToMovies" />
  </article>
</template>

<style scoped>
.movie-details {
  border-block-start: 0.1875rem solid var(--color-accent);
}

.movie-details > p {
  max-inline-size: 65ch;
  margin-block-start: 1rem;
  color: var(--color-muted);
  white-space: pre-line;
}

.movie-details dl {
  display: grid;
  grid-template-columns: max-content minmax(0, 1fr);
  gap: 0.625rem 1.25rem;
  margin-block: 1.5rem;
  padding-block: 1.25rem;
  border-block: 0.0625rem solid var(--color-border);
}

.movie-details dt {
  color: var(--color-muted);
}

.movie-details .button {
  margin-block-end: 0.5rem;
}

.movie-details .button + .button {
  margin-inline-start: 0.375rem;
}

@media (max-width: 28rem) {
  .movie-details .button {
    display: flex;
    inline-size: fit-content;
  }

  .movie-details .button + .button {
    margin-inline-start: 0;
  }
}
</style>
