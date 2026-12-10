<script setup lang="ts">
  import { routeNames } from '@/router/routeNames'
  import BaseLink from '@/presentation/shared/components/BaseLink.vue'
  import MovieList from '@/presentation/features/movies/components/MovieList.vue'
  import PageTitle from '@/presentation/shared/components/PageTitle.vue'
</script>

<template>
  <PageTitle>Movies</PageTitle>
  <BaseLink class="button button--primary" :to="{ name: routeNames.createMovie }">
    Create movie
  </BaseLink>
  <MovieList />
</template>
