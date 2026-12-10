import { onScopeDispose, readonly, ref } from 'vue'
import { getMovieById as getMovieByIdFromApi } from '@/api/endpoints/moviesApi'
import type { GetMovieByIdResponse } from '@/api/contracts/movies/getMovieById/GetMovieByIdResponse'
import { getErrorPresentation } from '@/presentation/shared/errors/getErrorPresentation'
import type { ErrorPresentation } from '@/presentation/shared/errors/ErrorPresentation'
import { showErrorToastNotification } from '@/presentation/shared/toastNotifications/showToastNotification.ts'

export function useMovieDetails() {
  const movie = ref<GetMovieByIdResponse | null>(null)
  const isGettingMovie = ref<boolean>(false)
  const getMovieErrorPresentation = ref<ErrorPresentation | null>(null)
  let getMovieController: AbortController | undefined = undefined

  async function getMovieById(id: string): Promise<void> {
    getMovieController?.abort()

    const newController = new AbortController()
    getMovieController = newController

    isGettingMovie.value = true
    movie.value = null
    getMovieErrorPresentation.value = null

    try {
      const response = await getMovieByIdFromApi(id, newController.signal)

      if (!newController.signal.aborted) {
        movie.value = response.data
      }
    } catch (error) {
      if (!newController.signal.aborted) {
        getMovieErrorPresentation.value = getErrorPresentation(error)
        showErrorToastNotification(getMovieErrorPresentation.value)
      }
    } finally {
      if (getMovieController === newController) {
        isGettingMovie.value = false
      }
    }
  }

  onScopeDispose(() => getMovieController?.abort())

  return {
    movie: readonly(movie),
    isGettingMovie: readonly(isGettingMovie),
    getMovieErrorPresentation: readonly(getMovieErrorPresentation),
    getMovieById,
  }
}
