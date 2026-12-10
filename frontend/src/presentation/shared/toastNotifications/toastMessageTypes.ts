export const toastMessageTypes = {
  success: 'success',
  error: 'error',
} as const

export type ToastMessageType = (typeof toastMessageTypes)[keyof typeof toastMessageTypes]
