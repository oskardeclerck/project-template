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
  border-block-start: var(--stroke) solid var(--line);
  background: var(--surface);
}

p {
  inline-size: var(--shell);
  margin-inline: auto;
  padding-block: 1.4rem;
  color: var(--ink-secondary);
  font-size: 0.875rem;
}
</style>
