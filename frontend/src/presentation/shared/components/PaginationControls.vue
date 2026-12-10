<script setup lang="ts">
import BaseButton from '@/presentation/shared/components/BaseButton.vue'
import { paginationSettings } from '@/presentation/shared/constants/paginationSettings'

defineProps<{
  pageNumber: number
  pageSize: number
  totalPages: number
  pageSizeOptions: readonly number[]
  isLoading: boolean
}>()

const emit = defineEmits<{
  pageNumberChanged: [newPageNumber: number]
  pageSizeChanged: [newPageSize: number]
}>()

function changePageSize(event: Event) {
  const selectedOption = event.target as HTMLSelectElement
  emit('pageSizeChanged', Number(selectedOption.value))
}
</script>

<template>
  <nav class="pagination" aria-label="Movie pagination">
    <BaseButton
      type="button"
      :disabled="isLoading || pageNumber <= paginationSettings.minPageNumber"
      disabled-label="Previous"
      @click="emit('pageNumberChanged', pageNumber - 1)"
    >
      Previous
    </BaseButton>
    <p role="status">Page {{ pageNumber }} of {{ totalPages }}</p>
    <BaseButton
      type="button"
      :disabled="isLoading || pageNumber >= totalPages"
      disabled-label="Next"
      @click="emit('pageNumberChanged', pageNumber + 1)"
    >
      Next
    </BaseButton>
    <p><label for="movie-page-size">Items per page</label></p>
    <select id="movie-page-size" :value="pageSize" :disabled="isLoading" @change="changePageSize">
      <option v-for="option in pageSizeOptions" :key="option" :value="option">
        {{ option }}
      </option>
    </select>
  </nav>
</template>

<style scoped>
.pagination {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: center;
  justify-self: stretch;
  gap: 0.625rem;
  color: var(--color-muted);
}

label {
  color: var(--color-text);
}
</style>
