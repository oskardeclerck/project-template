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
  --notification-color: var(--color-success);

  display: grid;
  justify-items: start;
  gap: 0.5rem;
  padding: 1rem;
  border: var(--rule) solid var(--color-text);
  border-block-start: 0.25rem solid var(--notification-color);
  background: var(--color-field);
  box-shadow: 0.275rem 0.275rem var(--color-text);
  overflow-wrap: anywhere;
}

.notification[data-type='error'] {
  --notification-color: var(--color-danger);
}

p:first-child {
  color: var(--notification-color);
  font-family: var(--font-heading), serif;
  font-size: 1.25rem;
  font-weight: 700;
  line-height: 1.15;
}

p + p {
  color: var(--color-muted);
  white-space: pre-line;
}
</style>
