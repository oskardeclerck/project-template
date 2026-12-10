import type { ToastMessage } from '@/presentation/shared/toastNotifications/ToastMessage'

export interface ToastNotification extends ToastMessage {
  id: number
}
