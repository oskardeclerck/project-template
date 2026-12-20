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
          <BaseLink class="brand" :to="{ name: routeNames.movies }">
            <span class="brand-mark" aria-hidden="true"></span>
            {{ applicationSettings.name }}
          </BaseLink>
        </li>
      </ul>
    </nav>
  </header>
</template>

<style scoped>
.site-header {
  background: var(--surface);
  border-block-end: var(--stroke) solid var(--line);
}

nav {
  inline-size: var(--shell);
  margin-inline: auto;
}

ul {
  display: flex;
  padding: 0;
  list-style: none;
}

.brand {
  display: inline-flex;
  min-block-size: 4.25rem;
  align-items: center;
  gap: 0.625rem;
  color: var(--ink);
  font-family: var(--type-display), system-ui, sans-serif;
  font-size: 1.25rem;
  font-weight: 750;
  letter-spacing: -0.035em;
  text-decoration: none;
}

.brand:hover {
  color: var(--accent);
}

.brand-mark {
  display: grid;
  inline-size: 1.875rem;
  aspect-ratio: 1;
  place-items: center;
  border: var(--stroke) solid var(--accent);
  border-radius: 0.5rem;
  background: var(--surface-selected);
  color: var(--accent);
}

.brand-mark::before {
  inline-size: 0;
  block-size: 0;
  margin-inline-start: 0.14rem;
  border-block: 0.325rem solid transparent;
  border-inline-start: 0.53rem solid currentColor;
  content: '';
}
</style>
