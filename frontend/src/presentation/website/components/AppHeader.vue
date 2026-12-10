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
  border-block-end: 0.0625rem solid var(--color-border);
  background: var(--color-surface);
}

nav {
  inline-size: var(--content-width);
  margin-inline: auto;
}

ul {
  padding: 0;
  list-style: none;
}

a {
  display: inline-flex;
  align-items: center;
  min-block-size: 4.25rem;
  padding-block: 0.75rem;
  font-family: var(--font-heading);
  font-size: 1.375rem;
  text-decoration: none;
}

a:hover,
a[aria-current='page'] {
  text-decoration: underline;
}
</style>
