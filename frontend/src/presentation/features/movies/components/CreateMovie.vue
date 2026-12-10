<script setup lang="ts">
import { useRouter } from 'vue-router'
import { routeNames } from '@/router/routeNames'
import MovieForm from '@/presentation/features/movies/components/MovieForm.vue'
import { useCreateMovie } from '@/presentation/features/movies/composables/useCreateMovie'

const router = useRouter()

const { movieFormValues, isCreatingMovie, createMovieErrorPresentation, createMovie } =
  useCreateMovie()

async function submitForm() {
  const id = await createMovie()

  if (id) {
    await router.push({ name: routeNames.movieDetails, params: { id: id } })
  }
}
</script>

<template>
  <MovieForm
    v-model="movieFormValues"
    :field-errors="createMovieErrorPresentation?.fieldErrors"
    :is-submitting="isCreatingMovie"
    submit-label="Create movie"
    is-submitting-label="Creating movie…"
    @submit="submitForm"
  />
</template>
