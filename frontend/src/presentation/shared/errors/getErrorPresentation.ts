import type {ErrorPresentation} from '@/presentation/shared/errors/ErrorPresentation'
import {ApiError} from '@/api/errors/ApiError'

export function getErrorPresentation(
  error: unknown,
  backendToFrontendFields: Readonly<Record<string, string>> = {},
): ErrorPresentation {
  const errorPresentation: ErrorPresentation = {
    title: 'Something went wrong',
    message: 'The request could not be completed. Please try again.',
    fieldErrors: Object.create(null) as Record<string, string[]>,
    generalErrors: [],
  }

  if (!(error instanceof ApiError)) {
    return errorPresentation
  }

  const customProblemDetails = error.customProblemDetails

  if (!customProblemDetails) {
    return errorPresentation
  }

  errorPresentation.title = customProblemDetails.title
  errorPresentation.message = customProblemDetails.detail
  errorPresentation.traceId = customProblemDetails.traceId

  for (const [backendField, messages] of Object.entries(customProblemDetails.errors)) {
    let matchingFrontendField: string | undefined

    if (Object.hasOwn(backendToFrontendFields, backendField)) {
      matchingFrontendField = backendToFrontendFields[backendField]
    }

    if (matchingFrontendField) {
      let existingFieldMessages = errorPresentation.fieldErrors[matchingFrontendField]

      if (existingFieldMessages === undefined) {
        existingFieldMessages = []
        errorPresentation.fieldErrors[matchingFrontendField] = existingFieldMessages
      }

      existingFieldMessages.push(...messages)
    } else {
      errorPresentation.generalErrors.push(...messages)
    }
  }

  return errorPresentation
}
