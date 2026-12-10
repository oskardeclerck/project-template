import { readonly, ref } from 'vue'
import type { ToastMessage } from '@/presentation/shared/toastNotifications/ToastMessage.ts'
import type { ToastNotification } from '@/presentation/shared/toastNotifications/ToastNotification.ts'

const toastNotifications = ref<ToastNotification[]>([])
let nextToastNotificationId = 1

export function useToastNotifications() {
  function addToastNotification(toastMessage: ToastMessage): void {
    const newToastNotification: ToastNotification = {
      id: nextToastNotificationId,
      type: toastMessage.type,
      title: toastMessage.title,
      body: toastMessage.body,
    }

    toastNotifications.value.push(newToastNotification)

    nextToastNotificationId++
  }

  function removeToastNotification(id: number): void {
    toastNotifications.value = toastNotifications.value.filter(
      (toastNotification) => toastNotification.id !== id,
    )
  }

  return {
    toastNotifications: readonly(toastNotifications),
    addToastNotification,
    removeToastNotification,
  }
}
