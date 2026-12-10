import { onScopeDispose, readonly, ref } from 'vue'
import { updateMovie as updateMovieFromApi } from '@/api/endpoints/moviesApi'
import type { UpdateMovieRequest } from '@/api/contracts/movies/updateMovie/UpdateMovieRequest'
import type { GetMovieByIdResponse } from '@/api/contracts/movies/getMovieById/GetMovieByIdResponse'
import type { MovieFormValues } from '@/presentation/features/movies/models/MovieFormValues'
import { movieFormBackendToFrontendFields } from '@/presentation/features/movies/errors/movieFormBackendToFrontendFields'
import { getErrorPresentation } from '@/presentation/shared/errors/getErrorPresentation'
import type { ErrorPresentation } from '@/presentation/shared/errors/ErrorPresentation'
import {
  showErrorToastNotification,
  showSuccessToastNotification,
} from '@/presentation/shared/toastNotifications/showToastNotification.ts'

export function useUpdateMovie() {
  const movieFormValues = ref<MovieFormValues | null>(null)
  const isUpdatingMovie = ref<boolean>(false)
  const updateMovieErrorPresentation = ref<ErrorPresentation | null>(null)
  let updateMovieController: AbortController | undefined = undefined

  function setMovieFormValues(movie: GetMovieByIdResponse | null): void {
    updateMovieController?.abort()

    movieFormValues.value = null
    updateMovieErrorPresentation.value = null

    if (movie) {
      movieFormValues.value = {
        title: movie.title,
        description: movie.description,
        genre: movie.genre,
        duration: movie.duration,
        releaseDate: movie.releaseDate,
      }
    }
  }

  async function updateMovie(id: string): Promise<boolean> {
    if (isUpdatingMovie.value || !movieFormValues.value) {
      return false
    }

    const newController = new AbortController()
    updateMovieController = newController

    isUpdatingMovie.value = true
    updateMovieErrorPresentation.value = null

    try {
      const updateMovieRequest: UpdateMovieRequest = {
        title: movieFormValues.value.title.trim(),
        description: movieFormValues.value.description.trim(),
        genre: movieFormValues.value.genre.trim(),
        duration: movieFormValues.value.duration,
        releaseDate: movieFormValues.value.releaseDate,
      }

      await updateMovieFromApi(id, updateMovieRequest, newController.signal)

      if (!newController.signal.aborted) {
        showSuccessToastNotification('Movie updated', 'The movie was updated successfully.')
        return true
      }
    } catch (error) {
      if (!newController.signal.aborted) {
        updateMovieErrorPresentation.value = getErrorPresentation(
          error,
          movieFormBackendToFrontendFields,
        )
        showErrorToastNotification(updateMovieErrorPresentation.value)
      }
    } finally {
      isUpdatingMovie.value = false
    }

    return false
  }

  onScopeDispose(() => updateMovieController?.abort())

  return {
    movieFormValues,
    isUpdatingMovie: readonly(isUpdatingMovie),
    updateMovieErrorPresentation: readonly(updateMovieErrorPresentation),
    setMovieFormValues,
    updateMovie,
  }
}
