import { mediaTypes } from '@/api/http/mediaTypes'
import { httpHeaders } from '@/api/http/httpHeaders'
import type { HttpMethod } from '@/api/http/httpMethods'
import { httpMethods } from '@/api/http/httpMethods'
import { isCustomProblemDetails } from '@/api/errors/isCustomProblemDetails'
import type { CustomProblemDetails } from '@/api/contracts/errors/CustomProblemDetails'
import { ApiError } from '@/api/errors/ApiError'

const baseUrl = import.meta.env.VITE_API_BASE_URL

export async function postRequest<T>(
  path: string,
  signal: AbortSignal,
  body?: unknown,
): Promise<T> {
  const response = await sendRequest(path, httpMethods.post, signal, body)
  return (await response.json()) as T
}

export async function getRequest<T>(path: string, signal: AbortSignal): Promise<T> {
  const response = await sendRequest(path, httpMethods.get, signal)
  return (await response.json()) as T
}

export async function putRequest(path: string, signal: AbortSignal, body?: unknown): Promise<void> {
  await sendRequest(path, httpMethods.put, signal, body)
}

export async function deleteRequest(path: string, signal: AbortSignal): Promise<void> {
  await sendRequest(path, httpMethods.delete, signal)
}

async function sendRequest(
  path: string,
  method: HttpMethod,
  signal: AbortSignal,
  body?: unknown,
): Promise<Response> {
  const response = await fetch(`${baseUrl}/${path}`, {
    method: method,
    headers: {
      [httpHeaders.accept]: `${mediaTypes.json}, ${mediaTypes.problemJson}`,
      ...(body !== undefined ? { [httpHeaders.contentType]: mediaTypes.json } : {}),
    },
    body: body !== undefined ? JSON.stringify(body) : undefined,
    signal: signal,
  })

  if (!response.ok) {
    let customProblemDetails: CustomProblemDetails | undefined

    const contentType = response.headers
      .get(httpHeaders.contentType)
      ?.split(';')[0]
      ?.trim()
      .toLowerCase()

    if (contentType === mediaTypes.problemJson) {
      try {
        const responseBody: unknown = await response.json()

        if (isCustomProblemDetails(responseBody) && responseBody.status === response.status) {
          customProblemDetails = responseBody
        }
      } catch {
        customProblemDetails = undefined
      }
    }

    throw new ApiError(response.status, customProblemDetails)
  }

  return response
}
