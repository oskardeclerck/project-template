<script setup lang="ts">
import ToastNotification from '@/presentation/shared/components/ToastNotification.vue'
import { useToastNotifications } from '@/presentation/shared/composables/useToastNotifications'

const { toastNotifications, removeToastNotification } = useToastNotifications()
</script>

<template>
  <div class="notifications" aria-live="polite" aria-relevant="additions">
    <ToastNotification
      v-for="toastNotification in toastNotifications"
      :key="toastNotification.id"
      :toast-notification="toastNotification"
      @remove="removeToastNotification(toastNotification.id)"
    />
  </div>
</template>

<style scoped>
.notifications {
  display: grid;
  gap: 0.5rem;
  inline-size: var(--shell);
  margin-inline: auto;
}

.notifications:not(:empty) {
  margin-block-start: 0.75rem;
}

@media (min-width: 62rem) {
  .notifications {
    position: fixed;
    z-index: 2;
    inset-inline-end: var(--gutter);
    inset-block-end: 1rem;
    inline-size: min(24rem, 100% - 2 * var(--gutter));
    max-block-size: calc(100vh - 2rem);
    overflow: auto;
    overscroll-behavior: contain;
  }
}
</style>
