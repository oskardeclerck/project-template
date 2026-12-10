import type {CustomProblemDetails} from '@/api/contracts/errors/CustomProblemDetails'

export function isCustomProblemDetails(responseBody: unknown): responseBody is CustomProblemDetails {
  if (typeof responseBody !== 'object' || responseBody === null || Array.isArray(responseBody)) {
    return false
  }

  const customProblemDetailsCandidate = responseBody as Record<string, unknown>

  if (typeof customProblemDetailsCandidate.type !== 'string') {
    return false
  }

  if (typeof customProblemDetailsCandidate.title !== 'string') {
    return false
  }

  if (typeof customProblemDetailsCandidate.status !== 'number') {
    return false
  }

  if (typeof customProblemDetailsCandidate.detail !== 'string') {
    return false
  }

  if (typeof customProblemDetailsCandidate.instance !== 'string') {
    return false
  }

  if (typeof customProblemDetailsCandidate.traceId !== 'string') {
    return false
  }

  const errors = customProblemDetailsCandidate.errors

  if (typeof errors !== 'object' || errors === null || Array.isArray(errors)) {
    return false
  }

  for (const messageArray of Object.values(errors)) {
    if (!Array.isArray(messageArray)) {
      return false
    }

    for (const item of messageArray) {
      if (typeof item !== 'string') {
        return false
      }
    }
  }

  return true
}
