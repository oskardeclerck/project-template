<script setup lang="ts">
import { routeNames } from '@/router/routeNames'
import UpdateMovie from '@/presentation/features/movies/components/UpdateMovie.vue'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import PageTitle from '@/presentation/shared/components/PageTitle.vue'

defineProps<{ id: string }>()
</script>

<template>
  <div class="interior">
    <BaseLink class="back-link" :to="{ name: routeNames.movieDetails, params: { id: id } }">
      <span aria-hidden="true">←</span> Back to movie details
    </BaseLink>
    <PageTitle>Update movie</PageTitle>
    <UpdateMovie :id="id" />
  </div>
</template>
