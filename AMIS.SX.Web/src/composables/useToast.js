let toastInstance = null

/**
 * Composable for toast notifications
 */
export function useToast() {
  const setInstance = (instance) => {
    toastInstance = instance
  }

  const show = (message, type = 'info', duration = 3000) => {
    if (!toastInstance) {
      console.warn('Toast instance not set. Please add MSToast component to your app.')
      return
    }
    return toastInstance.show(message, type, duration)
  }

  const success = (message, duration = 3000) => {
    return show(message, 'success', duration)
  }

  const error = (message, duration = 3000) => {
    return show(message, 'error', duration)
  }

  const warning = (message, duration = 3000) => {
    return show(message, 'warning', duration)
  }

  const info = (message, duration = 3000) => {
    return show(message, 'info', duration)
  }

  const remove = (id) => {
    if (toastInstance) {
      toastInstance.remove(id)
    }
  }

  return {
    setInstance,
    show,
    success,
    error,
    warning,
    info,
    remove,
  }
}
