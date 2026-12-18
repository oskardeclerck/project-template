<script setup lang="ts">
import BaseButton from '@/presentation/shared/components/BaseButton.vue'

defineProps<{
  errorMessage: string
  retryLabel: string
}>()

const emit = defineEmits<{ retry: [] }>()
</script>

<template>
  <div class="panel">
    <p role="alert">{{ errorMessage }}</p>
    <BaseButton type="button" @click="emit('retry')">{{ retryLabel }}</BaseButton>
  </div>
</template>

<style scoped>
.panel {
  display: grid;
  justify-items: start;
  gap: 0.875rem;
  border-inline-start: 0.25rem solid var(--color-danger-border);
}

p {
  color: var(--color-danger);
  font-weight: 700;
}
</style>
