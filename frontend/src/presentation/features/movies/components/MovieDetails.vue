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

  <article v-else-if="movie" class="movie-details panel panel--film">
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
    <div class="movie-actions">
      <BaseLink
        class="button button--primary"
        :to="{ name: routeNames.updateMovie, params: { id: movie.id } }"
      >
        Update movie
      </BaseLink>
      <DeleteMovieButton :id="movie.id" @is-deleted="returnToMovies" />
    </div>
  </article>
</template>

<style scoped>
.movie-details {
  display: grid;
  align-items: start;
  gap: clamp(1.25rem, 3vw, 2.75rem);
}

h2 {
  max-inline-size: 19ch;
  font-family: var(--font-heading), serif;
  font-size: clamp(2.5rem, 1.65rem + 4.25vw, 6rem);
  font-weight: 400;
  line-height: 1;
  letter-spacing: -0.05em;
}

.movie-details > p {
  max-inline-size: 56ch;
  color: var(--color-muted);
  font-size: clamp(1rem, 0.9rem + 0.4vw, 1.25rem);
  white-space: pre-wrap;
}

dl {
  display: grid;
  grid-template-columns: minmax(0, 1fr) minmax(0, 1.4fr);
  border-block-start: var(--rule) solid var(--color-border);
}

dt,
dd {
  align-content: center;
  padding: 0.75rem 0.5rem;
  border-block-end: var(--rule) solid var(--color-border);
}

dt {
  color: var(--color-muted);
  font-family: var(--font-label), monospace;
  font-size: 0.8125rem;
  text-transform: uppercase;
}

dd {
  font-weight: 650;
}

.movie-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.75rem;
}

@media (min-width: 55rem) {
  .movie-details {
    grid-template-columns: minmax(0, 1.65fr) minmax(0, 1fr);
  }

  h2 {
    grid-column: 1 / -1;
  }

  .movie-actions {
    grid-column: 1 / -1;
  }
}
</style>
