<script setup lang="ts">
import BaseButton from '@/presentation/shared/components/BaseButton.vue'

defineProps<{
  errorMessage: string
  retryLabel: string
}>()

const emit = defineEmits<{ retry: [] }>()
</script>

<template>
  <div class="panel error-message">
    <p role="alert">{{ errorMessage }}</p>
    <BaseButton type="button" @click="emit('retry')">{{ retryLabel }}</BaseButton>
  </div>
</template>

<style scoped>
.error-message {
  display: grid;
  justify-items: start;
  gap: 0.85rem;
  padding: var(--panel-inset);
  border-inline-start: 0.25rem solid var(--danger);
}

p {
  color: var(--danger);
  font-weight: 700;
}
</style>
