<script setup lang="ts">
import { routeNames } from '@/router/routeNames'
import BaseLink from '@/presentation/shared/components/BaseLink.vue'
import { applicationSettings } from '@/presentation/shared/constants/applicationSettings'
</script>

<template>
  <header class="site-header">
    <nav aria-label="Main navigation">
      <ul>
        <li>
          <BaseLink :to="{ name: routeNames.movies }">{{ applicationSettings.name }}</BaseLink>
        </li>
      </ul>
    </nav>
  </header>
</template>

<style scoped>
.site-header {
  background: var(--color-page);
}

nav {
  display: flex;
  align-items: center;
  min-block-size: 4.25rem;
  inline-size: var(--content-width);
  margin-inline: auto;
  border-block-end: var(--rule) solid var(--color-text);
}

ul {
  padding: 0;
  list-style: none;
}

a {
  display: inline-flex;
  align-items: center;
  gap: 0.625rem;
  min-block-size: var(--control-height);
  color: var(--color-text);
  font-size: 1rem;
  font-weight: 800;
  letter-spacing: -0.035em;
  text-decoration: none;
}

a::before {
  content: '';
  inline-size: 1.5rem;
  block-size: 0.95rem;
  border: 0.125rem solid var(--color-accent);
  background: repeating-linear-gradient(
      90deg,
      var(--color-accent) 0 0.15625rem,
      transparent 0.15625rem 0.3125rem
    )
    center / 100% 0.25rem no-repeat;
  transform: skewX(-12deg);
}

a:hover {
  color: var(--color-accent);
  text-decoration: underline;
}
</style>
