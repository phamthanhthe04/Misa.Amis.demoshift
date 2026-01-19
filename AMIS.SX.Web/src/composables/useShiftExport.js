import { ref } from 'vue'

// Shared state for current shift list params
const currentShiftParams = ref({
  pageIndex: 1,
  pageSize: 20,
  q: '',
  status: null,
})

/**
 * Composable for managing shift export functionality
 * Shares current list params between ShiftList and Header
 */
export function useShiftExport() {
  /**
   * Update current shift list params
   * @param {Object} params - Current list params
   */
  const setShiftParams = (params) => {
    currentShiftParams.value = { ...params }
  }

  /**
   * Get current shift list params for export
   * @returns {Object} - Current params
   */
  const getShiftParams = () => {
    return { ...currentShiftParams.value }
  }

  return {
    currentShiftParams,
    setShiftParams,
    getShiftParams,
  }
}
