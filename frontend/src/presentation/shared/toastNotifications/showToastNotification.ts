import type { ToastMessage } from '@/presentation/shared/toastNotifications/ToastMessage'
import { useToastNotifications } from '@/presentation/shared/composables/useToastNotifications.ts'
import type { ErrorPresentation } from '@/presentation/shared/errors/ErrorPresentation'
import { toastMessageTypes } from '@/presentation/shared/toastNotifications/toastMessageTypes.ts'

export function showToastNotification(toastMessage: ToastMessage): void {
  const { addToastNotification } = useToastNotifications()

  addToastNotification(toastMessage)
}

export function showErrorToastNotification(errorPresentation: ErrorPresentation): void {
  let body = errorPresentation.message

  if (errorPresentation.generalErrors.length > 0) {
    body = errorPresentation.generalErrors.join('\n')
  }

  const toastMessage: ToastMessage = {
    type: toastMessageTypes.error,
    title: errorPresentation.title,
    body: body,
  }

  showToastNotification(toastMessage)
}

export function showSuccessToastNotification(title: string, body: string): void {
  const toastMessage: ToastMessage = {
    type: toastMessageTypes.success,
    title: title,
    body: body,
  }

  showToastNotification(toastMessage)
}
