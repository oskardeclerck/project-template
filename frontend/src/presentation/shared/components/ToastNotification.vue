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
  <div class="notification" :data-type="toastNotification.type">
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
  --signal: var(--success);

  display: grid;
  justify-items: start;
  gap: 0.55rem;
  padding: 1rem;
  border: var(--stroke) solid var(--line-control);
  border-inline-start: 0.25rem solid var(--signal);
  border-radius: var(--corner-control);
  background: var(--surface-raised);
  animation: notification-arrival var(--arrival-time) var(--ease-out);
}

.notification[data-type='error'] {
  --signal: var(--danger);
}

p:first-child {
  color: var(--signal);
  font-weight: 750;
}

p + p {
  color: var(--ink-secondary);
  white-space: pre-line;
}

@keyframes notification-arrival {
  from {
    transform: translateY(0.6rem);
  }
}
</style>
