<script setup lang="ts">
import { routeNames } from '@/router/routeNames'
import CreateMovie from '@/presentation/features/movies/components/CreateMovie.vue'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import PageTitle from '@/presentation/shared/components/PageTitle.vue'
</script>

<template>
  <div class="interior">
    <BaseLink class="back-link" :to="{ name: routeNames.movies }"
      ><span aria-hidden="true">←</span> Back to movies</BaseLink
    >
    <PageTitle>Create movie</PageTitle>
    <CreateMovie />
  </div>
</template>
