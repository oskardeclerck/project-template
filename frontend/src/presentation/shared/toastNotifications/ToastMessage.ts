import type { ToastMessageType } from '@/presentation/shared/toastNotifications/toastMessageTypes.ts'

export interface ToastMessage {
  type: ToastMessageType
  title: string
  body: string
}
