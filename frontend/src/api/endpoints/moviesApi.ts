import { deleteRequest, getRequest, postRequest, putRequest } from '@/api/http/httpClient'
import { apiPaths } from '@/api/endpoints/apiPaths'
import type { GetMoviesRequest } from '@/api/contracts/movies/getMovies/GetMoviesRequest'
import type { GetMoviesItemResponse } from '@/api/contracts/movies/getMovies/GetMoviesItemResponse'
import type { PagedResponse } from '@/api/contracts/shared/PagedResponse'
import type { SingleResponse } from '@/api/contracts/shared/SingleResponse'
import type { GetMovieByIdResponse } from '@/api/contracts/movies/getMovieById/GetMovieByIdResponse'
import type { CreateMovieRequest } from '@/api/contracts/movies/createMovie/CreateMovieRequest'
import type { CreateMovieResponse } from '@/api/contracts/movies/createMovie/CreateMovieResponse'
import type { UpdateMovieRequest } from '@/api/contracts/movies/updateMovie/UpdateMovieRequest'

export function createMovie(
  request: CreateMovieRequest,
  signal: AbortSignal,
): Promise<SingleResponse<CreateMovieResponse>> {
  return postRequest(apiPaths.movies.createMovie(), signal, request)
}

export function getMovies(
  request: GetMoviesRequest,
  signal: AbortSignal,
): Promise<PagedResponse<GetMoviesItemResponse>> {
  return getRequest(apiPaths.movies.getMovies(request), signal)
}

export function getMovieById(
  id: string,
  signal: AbortSignal,
): Promise<SingleResponse<GetMovieByIdResponse>> {
  return getRequest(apiPaths.movies.getMovieById(id), signal)
}

export function updateMovie(
  id: string,
  request: UpdateMovieRequest,
  signal: AbortSignal,
): Promise<void> {
  return putRequest(apiPaths.movies.updateMovie(id), signal, request)
}

export function deleteMovie(id: string, signal: AbortSignal): Promise<void> {
  return deleteRequest(apiPaths.movies.deleteMovie(id), signal)
}
