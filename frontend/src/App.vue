<script setup lang="ts">
import { RouterView } from 'vue-router'
import AppHeader from '@/presentation/website/components/AppHeader.vue'
import AppFooter from '@/presentation/website/components/AppFooter.vue'
import ToastNotificationContainer from '@/presentation/shared/components/ToastNotificationContainer.vue'
</script>

<template>
  <a class="skip-link" href="#main-content">Skip to main content</a>
  <AppHeader />
  <ToastNotificationContainer />

  <main id="main-content" tabindex="-1">
    <RouterView />
  </main>

  <AppFooter />
</template>

<style scoped>
main {
  flex: 1;
  inline-size: var(--shell);
  margin-inline: auto;
  padding-block: clamp(1.5rem, 4vw, 3.5rem) clamp(3rem, 7vw, 6rem);
}

.skip-link {
  position: fixed;
  z-index: 3;
  inset-block-start: 0.75rem;
  inset-inline-start: var(--gutter);
  padding: 0.7rem 1rem;
  border-radius: var(--corner-control);
  background: var(--surface-raised);
  clip-path: inset(50%);
}

.skip-link:focus {
  clip-path: none;
}
</style>
