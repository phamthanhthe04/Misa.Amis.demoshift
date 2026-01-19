import { ref } from 'vue'

const loadingCount = ref(0)
const isLoading = ref(false)
const skeletonCount = ref(0)
const showSkeleton = ref(false)

/**
 * Composable for global loading state (spinner)
 */
export function useLoading() {
  const show = () => {
    loadingCount.value++
    isLoading.value = true
  }

  const hide = () => {
    loadingCount.value = Math.max(0, loadingCount.value - 1)
    if (loadingCount.value === 0) {
      isLoading.value = false
    }
  }

  const showFor = async (promise) => {
    show()
    try {
      const result = await promise
      return result
    } finally {
      hide()
    }
  }

  return {
    isLoading,
    show,
    hide,
    showFor,
  }
}

/**
 * Composable for skeleton loading state
 */
export function useSkeleton() {
  const show = () => {
    skeletonCount.value++
    showSkeleton.value = true
  }

  const hide = () => {
    skeletonCount.value = Math.max(0, skeletonCount.value - 1)
    if (skeletonCount.value === 0) {
      showSkeleton.value = false
    }
  }

  const showFor = async (promise) => {
    show()
    try {
      const result = await promise
      return result
    } finally {
      hide()
    }
  }

  return {
    showSkeleton,
    show,
    hide,
    showFor,
  }
}
