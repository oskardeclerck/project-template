<script setup lang="ts">
import { routeNames } from '@/router/routeNames'
import MovieDetails from '@/presentation/features/movies/components/MovieDetails.vue'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import PageTitle from '@/presentation/shared/components/PageTitle.vue'

defineProps<{ id: string }>()
</script>

<template>
  <div class="interior">
    <BaseLink class="back-link" :to="{ name: routeNames.movies }"
      ><span aria-hidden="true">←</span> Back to movies</BaseLink
    >
    <PageTitle>Movie details</PageTitle>
    <MovieDetails :id="id" />
  </div>
</template>
