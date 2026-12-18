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
    <div class="page-navigation">
      <BaseButton
        class="page-button"
        type="button"
        :disabled="isLoading || pageNumber <= paginationSettings.minPageNumber"
        disabled-label="Previous"
        @click="emit('pageNumberChanged', pageNumber - 1)"
      >
        Previous
      </BaseButton>
      <p role="status">Page {{ pageNumber }} of {{ totalPages }}</p>
      <BaseButton
        class="page-button"
        type="button"
        :disabled="isLoading || pageNumber >= totalPages"
        disabled-label="Next"
        @click="emit('pageNumberChanged', pageNumber + 1)"
      >
        Next
      </BaseButton>
    </div>
    <div class="page-size">
      <label for="movie-page-size">Items per page</label>
      <select id="movie-page-size" :value="pageSize" :disabled="isLoading" @change="changePageSize">
        <option v-for="option in pageSizeOptions" :key="option" :value="option">
          {{ option }}
        </option>
      </select>
    </div>
  </nav>
</template>

<style scoped>
.pagination {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-wrap: wrap;
  gap: 0.625rem 0.875rem;
  padding-block: 0.375rem;
  color: var(--color-muted);
  font-family: var(--font-label), monospace;
  font-size: 0.8125rem;
}

.page-navigation,
.page-size {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-wrap: wrap;
  gap: 0.625rem 0.875rem;
  max-inline-size: 100%;
}

.page-button {
  font-family: var(--font-body), sans-serif;
}

.pagination select {
  min-inline-size: 4.5rem;
}
</style>
