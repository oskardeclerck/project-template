<script setup lang="ts">
import { onMounted, onScopeDispose } from 'vue'
import BaseButton from '@/presentation/shared/components/BaseButton.vue'
import type { ToastNotification } from '@/presentation/shared/toastNotifications/ToastNotification'
import { toastMessageTypes } from '@/presentation/shared/toastNotifications/toastMessageTypes'

const props = defineProps<{ toastNotification: ToastNotification }>()

const emit = defineEmits<{ remove: [] }>()

const successToastNotificationDurationMs = 5000
let autoRemoveTimeout: ReturnType<typeof setTimeout> | undefined = undefined

onMounted(() => {
  if (props.toastNotification.type === toastMessageTypes.success) {
    autoRemoveTimeout = setTimeout(() => emit('remove'), successToastNotificationDurationMs)
  }
})

onScopeDispose(() => clearTimeout(autoRemoveTimeout))
</script>

<template>
  <div class="notification">
    <p>{{ toastNotification.title }}</p>
    <p>{{ toastNotification.body }}</p>
    <BaseButton
      type="button"
      :aria-label="`Remove notification: ${toastNotification.title}`"
      @click="emit('remove')"
    >
      Remove
    </BaseButton>
  </div>
</template>

<style scoped>
.notification {
  display: grid;
  gap: 0.5rem;
  padding: 1rem;
  border: 0.0625rem solid var(--color-border);
  border-inline-start: 0.1875rem solid var(--color-accent);
  border-radius: var(--radius);
  background: var(--color-surface);
  overflow-wrap: anywhere;
}

.notification > p:first-child {
  font-weight: 700;
}

.notification > p + p {
  color: var(--color-muted);
  white-space: pre-line;
}

.notification .button {
  justify-self: start;
}
</style>
