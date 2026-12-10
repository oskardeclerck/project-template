import { onScopeDispose, readonly, ref } from 'vue'
import { deleteMovie as deleteMovieFromApi } from '@/api/endpoints/moviesApi'
import { getErrorPresentation } from '@/presentation/shared/errors/getErrorPresentation'
import type { ErrorPresentation } from '@/presentation/shared/errors/ErrorPresentation'
import {
  showErrorToastNotification,
  showSuccessToastNotification,
} from '@/presentation/shared/toastNotifications/showToastNotification.ts'

export function useDeleteMovie() {
  const isDeletingMovie = ref<boolean>(false)
  const deleteMovieErrorPresentation = ref<ErrorPresentation | null>(null)
  let deleteMovieController: AbortController | undefined = undefined

  async function deleteMovie(id: string): Promise<boolean> {
    if (isDeletingMovie.value) {
      return false
    }

    const newController = new AbortController()
    deleteMovieController = newController

    isDeletingMovie.value = true
    deleteMovieErrorPresentation.value = null

    try {
      await deleteMovieFromApi(id, newController.signal)

      if (!newController.signal.aborted) {
        showSuccessToastNotification('Movie deleted', 'The movie was deleted successfully.')
        return true
      }
    } catch (error) {
      if (!newController.signal.aborted) {
        deleteMovieErrorPresentation.value = getErrorPresentation(error)
        showErrorToastNotification(deleteMovieErrorPresentation.value)
      }
    } finally {
      isDeletingMovie.value = false
    }

    return false
  }

  onScopeDispose(() => deleteMovieController?.abort())

  return {
    isDeletingMovie: readonly(isDeletingMovie),
    deleteMovieErrorPresentation: readonly(deleteMovieErrorPresentation),
    deleteMovie,
  }
}
