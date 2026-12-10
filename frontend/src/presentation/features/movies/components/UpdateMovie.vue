<script setup lang="ts">
import { watch } from 'vue'
import { useRouter } from 'vue-router'
import { routeNames } from '@/router/routeNames'
import MovieForm from '@/presentation/features/movies/components/MovieForm.vue'
import { useUpdateMovie } from '@/presentation/features/movies/composables/useUpdateMovie'
import { useMovieDetails } from '@/presentation/features/movies/composables/useMovieDetails'
import LoadingIndicator from '@/presentation/shared/components/LoadingIndicator.vue'
import ErrorMessageWithRetry from '@/presentation/shared/components/ErrorMessageWithRetry.vue'

const props = defineProps<{ id: string }>()

const router = useRouter()

const { movie, isGettingMovie, getMovieErrorPresentation, getMovieById } = useMovieDetails()
const {
  movieFormValues,
  isUpdatingMovie,
  updateMovieErrorPresentation,
  setMovieFormValues,
  updateMovie,
} = useUpdateMovie()

async function submitForm() {
  const id = props.id
  const isUpdated = await updateMovie(id)

  if (isUpdated && props.id === id) {
    await router.push({ name: routeNames.movieDetails, params: { id: id } })
  }
}

watch(movie, setMovieFormValues, { immediate: true })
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

  <MovieForm
    v-else-if="movieFormValues"
    v-model="movieFormValues"
    :field-errors="updateMovieErrorPresentation?.fieldErrors"
    :is-submitting="isUpdatingMovie"
    submit-label="Update movie"
    is-submitting-label="Updating movie…"
    @submit="submitForm"
  />
</template>
