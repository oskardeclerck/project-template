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
p {
  margin-block-end: 0.875rem;
  color: var(--color-danger);
}
</style>
