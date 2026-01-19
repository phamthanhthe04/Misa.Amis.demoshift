import { ref, computed } from 'vue'

/**
 * Composable for table pagination, sorting, filtering
 */
export function useTable(options = {}) {
  const { fetchData, pageSize: defaultPageSize = 20, pageSizes = [10, 20, 50, 100] } = options

  // State
  const loading = ref(false)
  const data = ref([])
  const total = ref(0)
  const currentPage = ref(1)
  const pageSize = ref(defaultPageSize)
  const selectedRows = ref([])

  // Search & Filter
  const searchKeyword = ref('')
  const filters = ref({})

  // Sort
  const sortBy = ref('')
  const sortOrder = ref('') // 'asc' or 'desc'

  // Computed
  const totalPages = computed(() => Math.ceil(total.value / pageSize.value))

  const hasSelected = computed(() => selectedRows.value.length > 0)

  const selectedCount = computed(() => selectedRows.value.length)

  // Methods
  const loadData = async () => {
    if (!fetchData) {
      console.warn('useTable: fetchData function is not provided')
      return
    }

    loading.value = true
    try {
      const params = {
        pageIndex: currentPage.value,
        pageSize: pageSize.value,
        q: searchKeyword.value, // Fix: use 'q' param for search to match API
        ...filters.value,
      }

      if (sortBy.value) {
        params.sortBy = sortBy.value
        params.sortDir = sortOrder.value
      }

      const response = await fetchData(params)

      // Handle both formats:
      // 1. Direct format: { data: [...], total: 123 }
      // 2. API format: { items: [...], totalCount: 123 }
      if (response.items) {
        data.value = response.items || []
        total.value = response.totalCount || 0
      } else {
        data.value = response.data || []
        total.value = response.total || 0
      }
    } catch (error) {
      console.error('Error loading table data:', error)
      throw error
    } finally {
      loading.value = false
    }
  }

  const refresh = () => {
    return loadData()
  }

  const handlePageChange = (page) => {
    currentPage.value = page
    loadData()
  }

  const handleSizeChange = (size) => {
    pageSize.value = size
    currentPage.value = 1
    loadData()
  }

  const handleSearch = (keyword) => {
    searchKeyword.value = keyword
    currentPage.value = 1
    loadData()
  }

  const handleSort = (column) => {
    if (sortBy.value === column.prop) {
      // Toggle order
      if (sortOrder.value === 'asc') {
        sortOrder.value = 'desc'
      } else if (sortOrder.value === 'desc') {
        // Clear sort
        sortBy.value = ''
        sortOrder.value = ''
      } else {
        sortOrder.value = 'asc'
      }
    } else {
      sortBy.value = column.prop
      sortOrder.value = 'asc'
    }
    loadData()
  }

  const updateFilters = (newFilters) => {
    filters.value = { ...filters.value, ...newFilters }
    currentPage.value = 1
    loadData()
  }

  const resetFilters = () => {
    filters.value = {}
    searchKeyword.value = ''
    currentPage.value = 1
    loadData()
  }

  const handleSelectionChange = (rows) => {
    selectedRows.value = rows
  }

  const clearSelection = () => {
    selectedRows.value = []
  }

  return {
    // State
    loading,
    data,
    total,
    currentPage,
    pageSize,
    pageSizes,
    selectedRows,
    searchKeyword,
    filters,
    sortBy,
    sortOrder,

    // Computed
    totalPages,
    hasSelected,
    selectedCount,

    // Methods
    loadData,
    refresh,
    handlePageChange,
    handleSizeChange,
    handleSearch,
    handleSort,
    updateFilters,
    resetFilters,
    handleSelectionChange,
    clearSelection,
  }
}
