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
  position: fixed;
  inset-block-start: 0.75rem;
  inset-inline-end: var(--page-gutter);
  z-index: 1;
  display: grid;
  align-content: start;
  inline-size: min(26rem, 100% - 2 * var(--page-gutter));
  max-block-size: 50vh;
  max-block-size: 50dvh;
  gap: 0.75rem;
  overflow-y: auto;
}

.notifications:not(:empty) {
  padding: 0.375rem;
}

@media (max-width: 28rem) {
  .notifications {
    inset-block-start: min(4.75rem, 22vh);
  }
}
</style>
