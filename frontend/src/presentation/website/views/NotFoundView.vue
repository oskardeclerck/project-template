<script setup lang="ts">
import { routeNames } from '@/router/routeNames'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import PageTitle from '@/presentation/shared/components/PageTitle.vue'
</script>

<template>
  <section class="interior panel not-found">
    <PageTitle>Page not found</PageTitle>
    <BaseLink class="back-link" :to="{ name: routeNames.movies }">
      <span aria-hidden="true">←</span> Back to movies
    </BaseLink>
  </section>
</template>

<style scoped>
.not-found {
  justify-items: start;
  padding: var(--panel-inset);
  padding-block: clamp(2rem, 8vw, 6rem);
  border-block-start: 0.25rem solid var(--accent);
}
</style>
