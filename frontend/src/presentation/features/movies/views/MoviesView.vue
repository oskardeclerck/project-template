<script setup lang="ts">
import { routeNames } from '@/router/routeNames'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import MovieList from '@/presentation/features/movies/components/MovieList.vue'
import PageTitle from '@/presentation/shared/components/PageTitle.vue'
</script>

<template>
  <div class="catalog-title">
    <div class="title-content">
      <PageTitle>Movies</PageTitle>
      <p>Browse, search, and manage movies.</p>
      <BaseLink class="button button--primary create-movie" :to="{ name: routeNames.createMovie }">
        <span aria-hidden="true">+</span>
        Create movie
      </BaseLink>
    </div>
    <img
      class="catalog-image"
      src="@/assets/images/celluloid.webp"
      srcset="@/assets/images/celluloid-768.webp 768w, @/assets/images/celluloid.webp 1200w"
      sizes="(min-width: 90rem) 45rem, (min-width: 46rem) 50vw, 90vw"
      alt=""
      width="1200"
      height="800"
      fetchpriority="high"
    />
  </div>
  <MovieList />
</template>

<style scoped>
.catalog-title {
  --title-size: clamp(3.4rem, 2.1rem + 5.6vw, 5rem);

  display: grid;
  overflow: clip;
  margin-block-end: var(--section-gap);
  border: var(--stroke) solid var(--line);
  border-radius: var(--corner-panel);
  background: var(--surface);
}

.title-content {
  display: grid;
  align-content: center;
  justify-items: start;
  gap: clamp(0.8rem, 2vw, 1.25rem);
  min-inline-size: 0;
  padding: clamp(1.35rem, 4.5vw, 4.5rem);
}

.title-content p {
  color: var(--ink-secondary);
  font-size: clamp(1rem, 0.9rem + 0.4vw, 1.2rem);
}

.create-movie span {
  font-size: 1.25em;
  font-weight: 500;
  line-height: 1;
}

.catalog-image {
  display: block;
  inline-size: 100%;
  block-size: clamp(8rem, 35vw, 14rem);
  background: #1b142c;
  object-fit: cover;
  object-position: 55% 52%;
}

@media (min-width: 46rem) {
  .catalog-title {
    --title-size: clamp(3.625rem, 0.25rem + 7.7vw, 8rem);

    grid-template-columns: minmax(0, 0.9fr) minmax(0, 1.1fr);
  }

  .catalog-image {
    block-size: 100%;
    min-block-size: clamp(17rem, 26vw, 25rem);
  }
}
</style>
