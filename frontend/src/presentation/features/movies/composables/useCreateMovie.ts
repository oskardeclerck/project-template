import { onScopeDispose, readonly, ref } from 'vue'
import { createMovie as createMovieFromApi } from '@/api/endpoints/moviesApi'
import type { CreateMovieRequest } from '@/api/contracts/movies/createMovie/CreateMovieRequest'
import type { MovieFormValues } from '@/presentation/features/movies/models/MovieFormValues'
import { movieFormValidation } from '@/presentation/features/movies/constants/movieFormValidation.ts'
import { movieFormBackendToFrontendFields } from '@/presentation/features/movies/errors/movieFormBackendToFrontendFields'
import { getErrorPresentation } from '@/presentation/shared/errors/getErrorPresentation'
import type { ErrorPresentation } from '@/presentation/shared/errors/ErrorPresentation'
import {
  showErrorToastNotification,
  showSuccessToastNotification,
} from '@/presentation/shared/toastNotifications/showToastNotification.ts'

export function useCreateMovie() {
  const movieFormValues = ref<MovieFormValues>({
    title: '',
    description: '',
    genre: '',
    duration: movieFormValidation.minDuration,
    releaseDate: '',
  })
  const isCreatingMovie = ref<boolean>(false)
  const createMovieErrorPresentation = ref<ErrorPresentation | null>(null)
  let createMovieController: AbortController | undefined = undefined

  async function createMovie(): Promise<string | undefined> {
    if (isCreatingMovie.value) {
      return
    }

    const newController = new AbortController()
    createMovieController = newController

    isCreatingMovie.value = true
    createMovieErrorPresentation.value = null

    try {
      const createMovieRequest: CreateMovieRequest = {
        title: movieFormValues.value.title.trim(),
        description: movieFormValues.value.description.trim(),
        genre: movieFormValues.value.genre.trim(),
        duration: movieFormValues.value.duration,
        releaseDate: movieFormValues.value.releaseDate,
      }

      const response = await createMovieFromApi(createMovieRequest, newController.signal)

      if (!newController.signal.aborted) {
        showSuccessToastNotification('Movie created', 'The movie was created successfully.')
        return response.data.id
      }
    } catch (error) {
      if (!newController.signal.aborted) {
        createMovieErrorPresentation.value = getErrorPresentation(
          error,
          movieFormBackendToFrontendFields,
        )
        showErrorToastNotification(createMovieErrorPresentation.value)
      }
    } finally {
      isCreatingMovie.value = false
    }
  }

  onScopeDispose(() => createMovieController?.abort())

  return {
    movieFormValues,
    isCreatingMovie: readonly(isCreatingMovie),
    createMovieErrorPresentation: readonly(createMovieErrorPresentation),
    createMovie,
  }
}
