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
  inset-block-start: 0.625rem;
  inset-inline-start: var(--page-gutter);
  z-index: 3;
  padding: 0.625rem 0.875rem;
  background: var(--color-field);
}

.skip-link:not(:focus) {
  clip-path: inset(50%);
}

main {
  display: grid;
  align-content: start;
  justify-items: start;
  flex: 1;
  gap: clamp(1rem, 2.5vw, 2rem);
  inline-size: var(--content-width);
  margin-inline: auto;
  padding-block: clamp(1.25rem, 3.5vw, 3rem) clamp(3rem, 7vw, 7rem);
  overflow-wrap: anywhere;
}

main:focus-visible {
  outline-offset: 0.25rem;
}

main > a {
  display: inline-flex;
  align-items: center;
  min-block-size: var(--control-height);
  font-weight: 650;
}
</style>
