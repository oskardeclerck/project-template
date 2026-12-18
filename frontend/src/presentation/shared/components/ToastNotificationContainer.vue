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
  inset-inline-end: var(--page-gutter);
  inset-block-end: 1rem;
  z-index: 2;
  display: grid;
  gap: 0.85rem;
  inline-size: min(23rem, var(--content-width));
  max-block-size: 65vh;
  overflow: auto;
  padding: 0.35rem;
}

.notifications:empty {
  display: none;
}
</style>
