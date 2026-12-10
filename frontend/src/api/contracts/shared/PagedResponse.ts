import type {PaginationResponse} from '@/api/contracts/shared/PaginationResponse'

export interface PagedResponse<T> {
  data: T[]
  pagination: PaginationResponse
}
