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
    <div class="movie-introduction">
      <h2>{{ movie.title }}</h2>
      <p>{{ movie.description }}</p>
    </div>
    <dl>
      <div>
        <dt>Genre</dt>
        <dd>{{ movie.genre }}</dd>
      </div>
      <div>
        <dt>Duration</dt>
        <dd>{{ movie.duration }} minutes</dd>
      </div>
      <div>
        <dt>Release date</dt>
        <dd>
          <time :datetime="movie.releaseDate">{{ movie.releaseDate }}</time>
        </dd>
      </div>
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
  overflow: clip;
}

.movie-introduction {
  padding: var(--panel-inset);
  background: var(--surface-selected);
}

h2 {
  max-inline-size: 22ch;
  font-family: var(--type-display), system-ui, sans-serif;
  font-size: clamp(2rem, 1.45rem + 2.7vw, 4.5rem);
  font-weight: 750;
  letter-spacing: -0.055em;
  line-height: 1.03;
}

.movie-introduction p {
  max-inline-size: 65ch;
  margin-block-start: 1rem;
  color: var(--ink-secondary);
  white-space: pre-line;
}

dl {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(min(100%, 10rem), 1fr));
  gap: 1.1rem;
  padding: var(--panel-inset);
  border-block-start: var(--stroke) solid var(--line);
}

dt {
  margin-block-end: 0.2rem;
  color: var(--ink-secondary);
  font-size: 0.875rem;
  font-weight: 650;
}

dd {
  font-size: clamp(1rem, 0.95rem + 0.35vw, 1.25rem);
  font-weight: 700;
}

.movie-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.75rem;
  padding: var(--panel-inset);
  border-block-start: var(--stroke) solid var(--line);
}
</style>
