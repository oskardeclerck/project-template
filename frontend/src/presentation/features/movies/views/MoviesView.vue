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
      <BaseLink class="button button--primary create-movie" :to="{ name: routeNames.createMovie }">
        <span aria-hidden="true">+</span>
        Create movie
      </BaseLink>
    </div>
    <div class="film-leader" aria-hidden="true">
      <div class="leader-disc"></div>
    </div>
  </div>
  <MovieList />
</template>

<style scoped>
.catalog-title {
  --page-title-size: clamp(3.75rem, 2.25rem + 8.5vw, 11rem);

  display: grid;
  grid-template-columns: minmax(0, 1.2fr) minmax(0, 1fr);
  inline-size: 100%;
  border: var(--rule) solid var(--color-projection);
  background: var(--color-projection);
  color: var(--color-projection-text);
}

.title-content {
  display: grid;
  align-content: center;
  justify-items: start;
  gap: clamp(1rem, 2.25vw, 2.25rem);
  padding: clamp(1.25rem, 4vw, 4.5rem);
}

.create-movie span {
  font-size: 1.25em;
  line-height: 1;
}

.create-movie:focus-visible {
  outline-color: var(--color-projection-text);
}

.film-leader {
  position: relative;
  display: grid;
  place-items: center;
  isolation: isolate;
  overflow: hidden;
  min-block-size: clamp(14rem, 27vw, 27rem);
  border-inline-start: var(--rule) solid #73564a;
  background:
    linear-gradient(#73564a, #73564a) center / 100% var(--rule) no-repeat,
    linear-gradient(#73564a, #73564a) center / var(--rule) 100% no-repeat,
    repeating-linear-gradient(90deg, transparent 0 0.23rem, #392d26 0.23rem 0.28rem);
}

.film-leader::before,
.film-leader::after {
  content: '';
  position: absolute;
  inset-inline: 0;
  z-index: 1;
  block-size: 1.25rem;
  border-block: var(--rule) solid #73564a;
  background:
    repeating-linear-gradient(90deg, #73564a 0 0.55rem, transparent 0.55rem 1.65rem) center / 100%
      0.35rem no-repeat,
    var(--color-projection);
}

.film-leader::before {
  inset-block-start: 0;
}

.film-leader::after {
  inset-block-end: 0;
}

.leader-disc {
  position: absolute;
  inline-size: min(78%, 24rem);
  aspect-ratio: 1;
  border: var(--rule) solid var(--color-projection-accent);
  border-radius: 50%;
  box-shadow:
    0 0 0 0.55rem var(--color-projection),
    0 0 0 0.61rem #73564a;
}

.leader-disc::before,
.leader-disc::after {
  content: '';
  position: absolute;
  inset: 0;
  border-radius: inherit;
}

.leader-disc::after {
  background:
    radial-gradient(
      circle,
      var(--color-projection) 0 2%,
      transparent 2.5% 31%,
      var(--color-projection) 31.5% 32%,
      transparent 32.5% 49%,
      var(--color-projection) 49.5% 50%,
      transparent 50.5% 64%,
      var(--color-projection) 64.5% 65%,
      transparent 65.5%
    ),
    linear-gradient(
      90deg,
      transparent calc(50% - var(--rule)),
      var(--color-projection) 50%,
      transparent calc(50% + var(--rule))
    ),
    linear-gradient(
      transparent calc(50% - var(--rule)),
      var(--color-projection) 50%,
      transparent calc(50% + var(--rule))
    );
}

.leader-disc::before {
  rotate: 76deg;
  background: conic-gradient(
    from -110deg,
    #9f332a 0deg 1deg,
    #c94431 1deg 110deg,
    var(--color-projection) 110deg 111deg,
    var(--color-projection-accent) 111deg 360deg
  );
}

@media (prefers-reduced-motion: no-preference) {
  .leader-disc::before {
    animation: leader-sweep 900ms ease-out;
  }

  @keyframes leader-sweep {
    from {
      rotate: -34deg;
    }
  }
}

@media (max-width: 47rem) {
  .catalog-title {
    --page-title-size: clamp(3.25rem, 1.7rem + 8vw, 6rem);
  }

  .film-leader {
    min-block-size: 12rem;
  }
}

@media (max-width: 34rem) {
  .catalog-title {
    grid-template-columns: minmax(0, 1fr);
  }

  .film-leader {
    min-block-size: 6rem;
    border-inline-start: 0;
  }

  .leader-disc {
    inset-inline-end: 8%;
    inline-size: 60%;
  }
}
</style>
