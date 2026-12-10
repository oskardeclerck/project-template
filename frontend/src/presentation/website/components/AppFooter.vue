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
  padding-block: 1.5rem;
  border-block-start: 0.0625rem solid var(--color-border);
  background: var(--color-surface);
  color: var(--color-muted);
  font-size: 0.875rem;
  text-align: center;
  overflow-wrap: anywhere;
}

p {
  inline-size: var(--content-width);
  margin-inline: auto;
}
</style>
