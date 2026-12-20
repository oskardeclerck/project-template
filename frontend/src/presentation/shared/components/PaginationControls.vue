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
.pagination,
.page-navigation,
.page-size {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
}

.pagination {
  justify-content: space-between;
  gap: 0.85rem 1.5rem;
  padding-block-start: 1rem;
}

.page-navigation,
.page-size {
  gap: 0.5rem 0.75rem;
}

.page-navigation p,
.page-size label {
  color: var(--ink-secondary);
  font-size: 0.875rem;
  font-variant-numeric: tabular-nums;
  font-weight: 650;
}

.page-button {
  padding-inline: 0.7rem;
  font-size: 0.875rem;
}
</style>
