export const httpMethods = {
  post: 'POST',
  get: 'GET',
  put: 'PUT',
  delete: 'DELETE',
} as const

export type HttpMethod = (typeof httpMethods)[keyof typeof httpMethods]
