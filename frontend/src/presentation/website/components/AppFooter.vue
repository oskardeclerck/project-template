<script setup lang="ts">
import { applicationSettings } from '@/presentation/shared/constants/applicationSettings'

const currentYear = new Date().getFullYear()
</script>

<template>
  <footer class="site-footer">
    <p>&copy; {{ currentYear }} {{ applicationSettings.name }}. All rights reserved.</p>
  </footer>
</template>

<style scoped>
.site-footer {
  inline-size: var(--content-width);
  margin-inline: auto;
  padding-block: 1.25rem 2rem;
  border-block-start: var(--rule) solid var(--color-text);
  color: var(--color-muted);
  font-family: var(--font-label), monospace;
  font-size: 0.8125rem;
  text-align: center;
}
</style>
