import type { GetMoviesRequest } from '@/api/contracts/movies/getMovies/GetMoviesRequest'

const moviesPath = 'movies'

export const apiPaths = {
  movies: {
    createMovie(): string {
      return moviesPath
    },
    getMovies(request: GetMoviesRequest): string {
      const query = new URLSearchParams()

      if (request.search !== undefined) {
        query.set('search', request.search)
      }

      if (request.pageNumber !== undefined) {
        query.set('pageNumber', String(request.pageNumber))
      }

      if (request.pageSize !== undefined) {
        query.set('pageSize', String(request.pageSize))
      }

      const queryString = query.toString()

      return queryString ? `${moviesPath}?${queryString}` : moviesPath
    },
    getMovieById(id: string): string {
      return `${moviesPath}/${id}`
    },
    updateMovie(id: string): string {
      return `${moviesPath}/${id}`
    },
    deleteMovie(id: string): string {
      return `${moviesPath}/${id}`
    },
  },
} as const
