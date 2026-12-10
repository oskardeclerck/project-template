<script setup lang="ts">
  import { routeNames } from '@/router/routeNames'
  import CreateMovie from '@/presentation/features/movies/components/CreateMovie.vue'
  import BaseLink from '@/presentation/shared/components/BaseLink.vue'
  import PageTitle from '@/presentation/shared/components/PageTitle.vue'
</script>

<template>
  <BaseLink :to="{ name: routeNames.movies }">Back to movies</BaseLink>
  <PageTitle>Create movie</PageTitle>
  <CreateMovie />
</template>
