<script setup lang="ts">
import { useDeleteMovie } from '@/presentation/features/movies/composables/useDeleteMovie'
import BaseButton from '@/presentation/shared/components/BaseButton.vue'

const props = defineProps<{ id: string }>()

const emit = defineEmits<{ isDeleted: [] }>()

const { isDeletingMovie, deleteMovie } = useDeleteMovie()

async function handleDeleteMovie() {
  const isDeleted = await deleteMovie(props.id)

  if (isDeleted) {
    emit('isDeleted')
  }
}
</script>

<template>
  <BaseButton
    class="button--danger"
    type="button"
    :disabled="isDeletingMovie"
    disabled-label="Deleting movie ..."
    @click="handleDeleteMovie"
  >
    Delete movie
  </BaseButton>
</template>
