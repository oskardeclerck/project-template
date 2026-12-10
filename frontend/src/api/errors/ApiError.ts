import type {CustomProblemDetails} from '@/api/contracts/errors/CustomProblemDetails'

export class ApiError extends Error {
  public readonly status: number
  public readonly customProblemDetails?: CustomProblemDetails

  constructor(status: number, customProblemDetails?: CustomProblemDetails) {
    super(`API request failed with status ${status}.`)
    this.name = 'Api error'
    this.status = status
    this.customProblemDetails = customProblemDetails
  }
}
