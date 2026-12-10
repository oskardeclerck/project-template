<script setup lang="ts">
import { RouterView } from 'vue-router'
import AppHeader from '@/presentation/website/components/AppHeader.vue'
import AppFooter from '@/presentation/website/components/AppFooter.vue'
import ToastNotificationContainer from '@/presentation/shared/components/ToastNotificationContainer.vue'
</script>

<template>
  <a class="skip-link" href="#main-content">Skip to main content</a>
  <AppHeader />

  <main id="main-content" tabindex="-1">
    <RouterView />
  </main>

  <AppFooter />

  <ToastNotificationContainer />
</template>

<style scoped>
.skip-link {
  position: absolute;
  inset-block-start: 0.75rem;
  inset-inline-start: var(--page-gutter);
  z-index: 2;
  padding: 0.625rem 0.875rem;
  border-radius: var(--radius);
  background: var(--color-surface);
}

.skip-link:not(:focus) {
  clip-path: inset(50%);
}

main {
  inline-size: var(--content-width);
  margin-inline: auto;
  display: grid;
  align-content: start;
  justify-items: start;
  flex: 1;
  gap: 1.25rem;
  padding-block: clamp(2.25rem, 7vw, 5.5rem);
  overflow-wrap: anywhere;
}

main:focus {
  outline-offset: 0.375rem;
}
</style>
