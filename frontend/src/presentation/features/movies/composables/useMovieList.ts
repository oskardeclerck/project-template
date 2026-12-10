import { onScopeDispose, readonly, ref } from 'vue'
import { getMovies as getMoviesFromApi } from '@/api/endpoints/moviesApi'
import type { GetMoviesItemResponse } from '@/api/contracts/movies/getMovies/GetMoviesItemResponse'
import type { GetMoviesRequest } from '@/api/contracts/movies/getMovies/GetMoviesRequest'
import type { PaginationResponse } from '@/api/contracts/shared/PaginationResponse'
import { paginationSettings } from '@/presentation/shared/constants/paginationSettings'
import { getErrorPresentation } from '@/presentation/shared/errors/getErrorPresentation'
import type { ErrorPresentation } from '@/presentation/shared/errors/ErrorPresentation'
import { showErrorToastNotification } from '@/presentation/shared/toastNotifications/showToastNotification.ts'

export function useMovieList() {
  const movies = ref<GetMoviesItemResponse[]>([])
  const pagination = ref<PaginationResponse | null>(null)
  const search = ref<string>('')
  const appliedSearch = ref<string>('')
  const pageNumber = ref<number>(paginationSettings.firstPageNumber)
  const pageSize = ref<number>(paginationSettings.defaultPageSize)
  const isGettingMovies = ref<boolean>(false)
  const getMoviesErrorPresentation = ref<ErrorPresentation | null>(null)
  let getMoviesController: AbortController | undefined = undefined

  async function getMovies(): Promise<void> {
    getMoviesController?.abort()

    const newController = new AbortController()
    getMoviesController = newController

    isGettingMovies.value = true
    movies.value = []
    pagination.value = null
    getMoviesErrorPresentation.value = null

    const getMoviesRequest: GetMoviesRequest = {
      search: appliedSearch.value,
      pageNumber: pageNumber.value,
      pageSize: pageSize.value,
    }

    try {
      const response = await getMoviesFromApi(getMoviesRequest, newController.signal)

      if (!newController.signal.aborted) {
        const maxPageNumber = Math.max(
          paginationSettings.firstPageNumber,
          response.pagination.totalPages,
        )

        if (response.pagination.pageNumber > maxPageNumber) {
          pageNumber.value = maxPageNumber
          await getMovies()
          return
        }

        movies.value = response.data
        pagination.value = response.pagination
        pageNumber.value = response.pagination.pageNumber
        pageSize.value = response.pagination.pageSize
      }
    } catch (error) {
      if (!newController.signal.aborted) {
        getMoviesErrorPresentation.value = getErrorPresentation(error)
        showErrorToastNotification(getMoviesErrorPresentation.value)
      }
    } finally {
      if (getMoviesController === newController) {
        isGettingMovies.value = false
      }
    }
  }

  async function searchMovies(): Promise<void> {
    appliedSearch.value = search.value.trim()
    pageNumber.value = paginationSettings.firstPageNumber
    await getMovies()
  }

  async function clearSearch(): Promise<void> {
    search.value = ''
    await searchMovies()
  }

  async function changePageNumber(newPageNumber: number): Promise<void> {
    if (
      !pagination.value ||
      !Number.isInteger(newPageNumber) ||
      newPageNumber < paginationSettings.minPageNumber ||
      newPageNumber > pagination.value.totalPages ||
      newPageNumber === pageNumber.value
    ) {
      return
    }

    pageNumber.value = newPageNumber
    await getMovies()
  }

  async function changePageSize(newPageSize: number): Promise<void> {
    if (
      !Number.isInteger(newPageSize) ||
      newPageSize < paginationSettings.minPageSize ||
      newPageSize > paginationSettings.maxPageSize ||
      newPageSize === pageSize.value
    ) {
      return
    }

    pageSize.value = newPageSize
    pageNumber.value = paginationSettings.firstPageNumber
    await getMovies()
  }

  onScopeDispose(() => getMoviesController?.abort())

  return {
    movies: readonly(movies),
    pagination: readonly(pagination),
    search,
    appliedSearch: readonly(appliedSearch),
    pageNumber: readonly(pageNumber),
    pageSize: readonly(pageSize),
    isGettingMovies: readonly(isGettingMovies),
    getMoviesErrorPresentation: readonly(getMoviesErrorPresentation),
    getMovies,
    searchMovies,
    clearSearch,
    changePageNumber,
    changePageSize,
  }
}
