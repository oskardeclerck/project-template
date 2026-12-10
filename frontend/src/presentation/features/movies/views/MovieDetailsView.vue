<script setup lang="ts">
import { routeNames } from '@/router/routeNames'
import MovieDetails from '@/presentation/features/movies/components/MovieDetails.vue'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import PageTitle from '@/presentation/shared/components/PageTitle.vue'

defineProps<{ id: string }>()
</script>

<template>
  <BaseLink :to="{ name: routeNames.movies }">Back to movies</BaseLink>
  <PageTitle>Movie details</PageTitle>
  <MovieDetails :id="id" />
</template>
