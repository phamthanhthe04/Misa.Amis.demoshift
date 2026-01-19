<template>
  <div class="shift-list">
    <!-- Page header -->
    <div class="shift-list__header">
      <h1 class="shift-list__title">Ca làm việc</h1>

      <div class="shift-list__actions">
        <MSButton size="sm" type="primary" icon="add" @click="handleAdd"> Thêm </MSButton>
      </div>
    </div>

    <!-- Toolbar -->
    <div class="shift-list__toolbar">
      <div class="shift-list__search">
        <MSInput
          icon="search"
          v-model="searchKeyword"
          placeholder="Tìm kiếm"
          prefix-icon="search"
          clearable
          @input="handleSearch"
        />
      </div>

      <!-- Bulk Actions - Show when rows selected -->
      <div class="shift-list__bulk-actions">
        <template v-if="selectedRows && selectedRows.length > 0">
          <span class="shift-list__selection-count">Đã chọn {{ selectedRows.length }}</span>
          <MSButton size="sm" variant="noneoutline" @click="handleBulkCancel">Bỏ chọn</MSButton>

          <!-- Show if any selected row has status = 0 (inactive) -->
          <MSButton
            v-if="hasInactiveRows"
            size="sm"
            variant="secondary"
            icon="using"
            @click="handleBulkActivate"
          >
            Sử dụng
          </MSButton>

          <!-- Show if any selected row has status = 1 (active) -->
          <MSButton
            v-if="hasActiveRows"
            size="sm"
            variant="danger"
            icon="stop-using"
            @click="handleBulkDeactivate"
          >
            Ngừng sử dụng
          </MSButton>

          <!-- Always show delete button when rows selected -->
          <MSButton size="sm" variant="danger" icon="delete" @click="handleBulkDelete">
            Xóa
          </MSButton>
        </template>
      </div>

      <div class="shift-list__toolbar-actions">
        <MSButton
          size="sm"
          variant="secondary"
          icon="refresh"
          type="button"
          @click="handleRefresh"
          title="Làm mới"
        />
      </div>
    </div>

    <!-- Table -->
    <div class="shift-list__table">
      <MSTableSkeleton v-if="showSkeleton || loading" :rows="10" :columns="13" />

      <MSTable
        v-else
        :data="tableData"
        :columns="tableColumns"
        :loading="false"
        :row-key="'id'"
        :selected-rows="selectedRows"
        :active-filters="activeFilters"
        selectable
        @selection-change="handleSelectionChange"
        @sort-change="handleSortChange"
        @filter-change="handleFilterChange"
      >
        <!-- Custom columns -->
        <template #shiftCode="{ row }">
          <span class="shift-list__code">{{ row.shiftCode }}</span>
        </template>

        <template #shiftName="{ row }">
          <span class="shift-list__name">{{ row.shiftName }}</span>
        </template>

        <template #startTime="{ row }">
          <span>{{ formatTime(row.startTime) }}</span>
        </template>

        <template #endTime="{ row }">
          <span>{{ formatTime(row.endTime) }}</span>
        </template>

        <template #breakStartTime="{ row }">
          <span>{{ row.breakStartTime ? formatTime(row.breakStartTime) : '-' }}</span>
        </template>

        <template #breakEndTime="{ row }">
          <span>{{ row.breakEndTime ? formatTime(row.breakEndTime) : '-' }}</span>
        </template>

        <template #workingHour="{ row }">
          <span>{{ formatNumber(row.workingHour || 0, 2) }}</span>
        </template>

        <template #breakHour="{ row }">
          <span>{{ formatNumber(row.breakHour || 0, 2) }}</span>
        </template>

        <template #status="{ row }">
          <span
            class="shift-list__status"
            :class="
              row.status === 1 ? 'shift-list__status--active' : 'shift-list__status--inactive'
            "
          >
            {{ row.status === 1 ? 'Đang sử dụng' : 'Ngừng sử dụng' }}
          </span>
        </template>

        <template #createdByName="{ row }">
          <span>{{ row.createdByName || row.createdBy || '-' }}</span>
        </template>

        <template #createdAt="{ row }">
          <span>{{ row.createdAt ? formatDate(row.createdAt) : '-' }}</span>
        </template>

        <template #updatedByName="{ row }">
          <span>{{ row.updatedByName || row.updatedBy || '-' }}</span>
        </template>

        <template #updatedAt="{ row }">
          <span>{{ row.updatedAt ? formatDate(row.updatedAt) : '-' }}</span>
        </template>

        <template #actions="{ row }">
          <div class="shift-list__row-actions">
            <MSButton
              variant="action"
              type="text"
              icon="ms-icon ms-icon-edit"
              size="sm"
              @click="handleEdit(row)"
              title="Sửa"
            />
            <MSButton
              variant="action"
              type="text"
              icon="ms-icon ms-icon-more-horizontal"
              size="sm"
              @click="toggleContextMenu(row, $event)"
              title="Thêm"
            />
          </div>
        </template>
      </MSTable>
    </div>

    <!-- Pagination -->
    <div class="shift-list__pagination">
      <MSPagination
        :current-page="currentPage"
        :page-size="pageSize"
        :total="total"
        :page-sizes="pageSizes"
        @current-change="handlePageChange"
        @size-change="handleSizeChange"
      />
    </div>

    <!-- Form Modal -->
    <ShiftForm
      v-if="showForm"
      :visible="showForm"
      :shift-data="selectedShift"
      @close="handleCloseForm"
      @success="handleFormSuccess"
    />

    <!-- Delete Confirmation -->
    <MSModal
      :show="showDeleteConfirm"
      title="Xác nhận xóa"
      size="small"
      @close="showDeleteConfirm = false"
      @confirm="handleConfirmDelete"
    >
      <p>
        Bạn có chắc chắn muốn xóa ca làm việc <strong>{{ deleteTarget?.shift_name }}</strong
        >?
      </p>
      <p class="shift-list__delete-warning">Thao tác này không thể hoàn tác.</p>
    </MSModal>

    <!-- Context Menu (Teleport to body) -->
    <Teleport to="body">
      <div
        v-if="contextMenuVisible"
        class="shift-list__context-menu"
        :style="contextMenuStyle"
        @click.stop
      >
        <div class="shift-list__context-item" @click="handleDuplicate(contextMenuRow)">
          <i class="ms-icon ms-icon-copy"></i>
          <span class="shift-list__context-menu-text">Nhân bản</span>
        </div>
        <div class="shift-list__context-item" @click="handleToggleStatus(contextMenuRow)">
          <i
            class="ms-icon"
            :class="contextMenuRow?.status === 1 ? 'ms-icon-stop-using' : 'ms-icon-using'"
          ></i>
          <span class="shift-list__context-menu-text">{{
            contextMenuRow?.status === 1 ? 'Ngừng sử dụng' : 'Sử dụng'
          }}</span>
        </div>
        <div
          class="shift-list__context-item shift-list__context-item--danger"
          @click="handleDelete(contextMenuRow)"
        >
          <i class="ms-icon ms-icon-delete"></i>
          <span class="shift-list__context-menu-text">Xóa</span>
        </div>
      </div>
    </Teleport>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onBeforeUnmount, watch } from 'vue'
import {
  MSInput,
  MSButton,
  MSTable,
  MSTableSkeleton,
  MSPagination,
  MSModal,
} from '@/components/base'
import { useTable } from '@/composables/useTable'
import { useSkeleton } from '@/composables/useLoading'
import { useToast } from '@/composables/useToast'
import { useShiftExport } from '@/composables/useShiftExport'
import { formatDate, formatTime, formatNumber } from '@/utils/formatter'
import ShiftService from '@/services/modules/ShiftService'
import ShiftForm from './ShiftForm.vue'

// Composables
const { showSkeleton, showFor } = useSkeleton()
const toast = useToast()
const { setShiftParams } = useShiftExport()

// Table setup
const {
  loading,
  data: tableData,
  total,
  currentPage,
  pageSize,
  pageSizes,
  selectedRows,
  searchKeyword,
  sortBy,
  sortOrder,
  loadData,
  handlePageChange,
  handleSizeChange,
  handleSearch: onSearch,
  handleSelectionChange,
  handleSort,
  updateFilters,
  refresh,
} = useTable({
  fetchData: async (params) => {
    // Check if there are active filters, use filter endpoint
    if (Object.keys(activeFilters.value).length > 0) {
      // Build filters array for POST /api/Shifts/filter
      const filtersArray = Object.keys(activeFilters.value).map((key) => {
        const f = activeFilters.value[key]
        const fieldMap = {
          shiftCode: 'ShiftCode',
          shiftName: 'ShiftName',
          workingHour: 'WorkingHour',
          breakHour: 'BreakHour',
          status: 'Status',
        }
        return {
          field: fieldMap[f.field] || f.field,
          operator: f.operator,
          value: f.value,
        }
      })

      const response = await ShiftService.filterShifts({
        pageIndex: params.pageIndex || 1,
        pageSize: params.pageSize || 20,
        filters: filtersArray,
        sortBy: params.sortBy,
        sortDir: params.sortDir,
      })
      return response
    }

    // Normal getPaged with simple query params
    const response = await ShiftService.getPaged(params)
    return response
  },
  pageSize: 20,
})

// Table columns - Match API response field names (camelCase)
const tableColumns = [
  { prop: 'shiftCode', label: 'Mã ca', width: '120px', sortable: true, filterable: true },
  { prop: 'shiftName', label: 'Tên ca', width: '150px', sortable: true, filterable: true },
  { prop: 'startTime', label: 'Giờ vào ca', width: '100px', sortable: true },
  { prop: 'endTime', label: 'Giờ hết ca', width: '100px', sortable: true },
  { prop: 'breakStartTime', label: 'Bắt đầu nghỉ giữa ca', width: '150px' },
  { prop: 'breakEndTime', label: 'Kết thúc nghỉ giữa ca', width: '150px' },
  {
    prop: 'workingHour',
    label: 'Thời gian làm việc (giờ)',
    width: '180px',
    align: 'right',
    filterable: true,
  },
  {
    prop: 'breakHour',
    label: 'Thời gian nghỉ giữa ca (giờ)',
    width: '200px',
    align: 'right',
    filterable: true,
  },
  { prop: 'status', label: 'Trạng thái', width: '140px', filterable: true },
  { prop: 'createdByName', label: 'Người tạo', width: '150px' },
  { prop: 'createdAt', label: 'Ngày tạo', width: '120px', sortable: true },
  { prop: 'updatedByName', label: 'Người sửa', width: '150px' },
  { prop: 'updatedAt', label: 'Ngày sửa', width: '120px' },
  { prop: 'actions', label: '', width: '100px', fixed: 'right' },
]

// Form state
const showForm = ref(false)
const selectedShift = ref(null)

// Delete state
const showDeleteConfirm = ref(false)
const deleteTarget = ref(null)

// Context menu state
const contextMenuVisible = ref(false)
const contextMenuRow = ref(null)
const contextMenuStyle = ref({})

// Filter state
const activeFilters = ref({})

// Search debounce
let searchTimeout = null

// Computed properties for bulk actions
const hasActiveRows = computed(() => {
  return selectedRows.value.some((row) => row.status === 1)
})

const hasInactiveRows = computed(() => {
  return selectedRows.value.some((row) => row.status === 0)
})

// Close context menu when clicking outside
const closeContextMenu = () => {
  contextMenuVisible.value = false
  contextMenuRow.value = null
}

// Handlers
const handleSearch = () => {
  // Clear previous timeout
  if (searchTimeout) {
    clearTimeout(searchTimeout)
  }

  // Set new timeout - wait 500ms before searching
  searchTimeout = setTimeout(() => {
    onSearch(searchKeyword.value)
  }, 500)
}

const handleRefresh = () => {
  refresh()
}

const handleAdd = () => {
  selectedShift.value = null
  showForm.value = true
}

const toggleContextMenu = (row, event) => {
  event.stopPropagation()

  if (contextMenuVisible.value && contextMenuRow.value?.id === row.id) {
    closeContextMenu()
    return
  }

  const button = event.currentTarget
  const rect = button.getBoundingClientRect()

  contextMenuRow.value = row
  contextMenuStyle.value = {
    top: `${rect.bottom + 4}px`,
    right: `${window.innerWidth - rect.right}px`,
  }
  contextMenuVisible.value = true
}

const handleDuplicate = (row) => {
  // Copy all data from selected row but clear shift_code for new record
  selectedShift.value = {
    shift_id: null, // No ID - this is a new record
    shift_code: '', // Clear code - user must enter new code
    shift_name: row.shiftName,
    start_time: row.startTime,
    end_time: row.endTime,
    break_start_time: row.breakStartTime || null,
    break_end_time: row.breakEndTime || null,
    description: row.description || '',
    status: row.status,
  }
  showForm.value = true
  closeContextMenu()
}

const handleToggleStatus = async (row) => {
  try {
    const newStatus = row.status === 1 ? 0 : 1
    await ShiftService.updateShift(row.id, {
      shiftCode: row.shiftCode,
      shiftName: row.shiftName,
      startTime: row.startTime,
      endTime: row.endTime,
      breakStartTime: row.breakStartTime,
      breakEndTime: row.breakEndTime,
      description: row.description,
      status: newStatus,
    })
    toast.success(`${newStatus === 1 ? 'Kích hoạt' : 'Ngừng sử dụng'} ca làm việc thành công`)
    refresh()
    closeContextMenu()
  } catch (error) {
    toast.error(error.message || 'Cập nhật trạng thái thất bại')
  }
}

const handleEdit = (row) => {
  // Convert camelCase to snake_case for form
  selectedShift.value = {
    shift_id: row.id, // API returns 'id' field
    shift_code: row.shiftCode,
    shift_name: row.shiftName,
    start_time: row.startTime,
    end_time: row.endTime,
    break_start_time: row.breakStartTime,
    break_end_time: row.breakEndTime,
    description: row.description,
    status: row.status,
  }
  showForm.value = true
}

const handleDelete = (row) => {
  deleteTarget.value = row
  showDeleteConfirm.value = true
}

const handleConfirmDelete = async () => {
  try {
    if (deleteTarget.value.isBulk) {
      // Bulk delete
      await Promise.all(selectedRows.value.map((row) => ShiftService.deleteShift(row.id)))
      toast.success(`Đã xóa ${selectedRows.value.length} ca làm việc`)
      handleSelectionChange([])
    } else {
      // Single delete
      await ShiftService.deleteShift(deleteTarget.value.shift_id || deleteTarget.value.id)
      toast.success('Xóa ca làm việc thành công')
    }

    showDeleteConfirm.value = false
    deleteTarget.value = null
    refresh()
  } catch (error) {
    toast.error(error.message || 'Xóa ca làm việc thất bại')
  }
}

// Bulk action handlers
const handleBulkCancel = () => {
  handleSelectionChange([])
}

const handleBulkActivate = async () => {
  try {
    // Filter rows with status = 0 (inactive)
    const inactiveRows = selectedRows.value.filter((row) => row.status === 0)

    if (inactiveRows.length === 0) {
      toast.warning('Không có ca làm việc nào cần kích hoạt')
      return
    }

    // Update each inactive row to active
    await Promise.all(
      inactiveRows.map((row) =>
        ShiftService.updateShift(row.id, {
          shiftCode: row.shiftCode,
          shiftName: row.shiftName,
          startTime: row.startTime,
          endTime: row.endTime,
          breakStartTime: row.breakStartTime,
          breakEndTime: row.breakEndTime,
          description: row.description,
          status: 1,
        }),
      ),
    )

    toast.success(`Đã kích hoạt ${inactiveRows.length} ca làm việc`)
    handleSelectionChange([])
    refresh()
  } catch (error) {
    toast.error(error.message || 'Cập nhật trạng thái thất bại')
  }
}

const handleBulkDeactivate = async () => {
  try {
    // Filter rows with status = 1 (active)
    const activeRows = selectedRows.value.filter((row) => row.status === 1)

    if (activeRows.length === 0) {
      toast.warning('Không có ca làm việc nào cần ngừng sử dụng')
      return
    }

    // Update each active row to inactive
    await Promise.all(
      activeRows.map((row) =>
        ShiftService.updateShift(row.id, {
          shiftCode: row.shiftCode,
          shiftName: row.shiftName,
          startTime: row.startTime,
          endTime: row.endTime,
          breakStartTime: row.breakStartTime,
          breakEndTime: row.breakEndTime,
          description: row.description,
          status: 0,
        }),
      ),
    )

    toast.success(`Đã ngừng sử dụng ${activeRows.length} ca làm việc`)
    handleSelectionChange([])
    refresh()
  } catch (error) {
    toast.error(error.message || 'Cập nhật trạng thái thất bại')
  }
}

const handleBulkDelete = () => {
  if (selectedRows.value.length === 0) return

  deleteTarget.value = {
    shift_name: `${selectedRows.value.length} ca làm việc`,
    isBulk: true,
  }
  showDeleteConfirm.value = true
}
const handleCloseForm = () => {
  showForm.value = false
  selectedShift.value = null
}

const handleFormSuccess = () => {
  showForm.value = false
  selectedShift.value = null
  refresh()
}

// Handle filter change
const handleFilterChange = ({ action, filter, field }) => {
  if (action === 'apply') {
    activeFilters.value[filter.field] = filter
  } else if (action === 'clear') {
    delete activeFilters.value[field]
  }

  // Just reload data - fetchData will handle filter logic
  loadData()
}

// Handle sort change from table popup
const handleSortChange = ({ column, order }) => {
  // Map Vue column prop to API sortBy field
  const sortByMap = {
    shiftCode: 'ShiftCode',
    shiftName: 'ShiftName',
    startTime: 'StartTime',
    endTime: 'EndTime',
    status: 'Status',
    createdByName: 'CreatedBy',
    createdAt: 'CreatedAt',
    updatedByName: 'UpdatedBy',
    updatedAt: 'UpdatedAt',
  }

  // Get the API field name
  const apiSortBy = sortByMap[column.prop]

  if (order === 'none') {
    // Clear sorting
    sortBy.value = ''
    sortOrder.value = ''
  } else {
    // Apply sorting
    sortBy.value = apiSortBy
    sortOrder.value = order
  }

  // Reload data with new sort
  loadData()
}

// Load data on mount
onMounted(async () => {
  await showFor(loadData())
  // Add global click listener to close context menu
  document.addEventListener('click', closeContextMenu)
})

// Watch for changes to update export params
watch(
  [currentPage, pageSize, searchKeyword, () => ({ ...activeFilters.value })],
  () => {
    // Update shared params for export
    setShiftParams({
      pageIndex: currentPage.value,
      pageSize: pageSize.value,
      q: searchKeyword.value,
      status: null, // Can be enhanced to track status filter
    })
  },
  { immediate: true, deep: true },
)

// Remove click listener on unmount
onBeforeUnmount(() => {
  document.removeEventListener('click', closeContextMenu)

  // Clear search timeout
  if (searchTimeout) {
    clearTimeout(searchTimeout)
  }
})
</script>

<style scoped>
.shift-list {
  display: flex;
  background-color: #e5e7eb;
  flex-direction: column;
  height: 100%;
}

.shift-list__header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-shrink: 0;
  padding-bottom: 10px;
  background-color: #e5e7eb;
}

.shift-list__title {
  font-size: 24px;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
}

.shift-list__actions {
  display: flex;
  gap: 12px;
}

.shift-list__toolbar {
  display: flex;
  padding: 8px 16px;
  gap: 12px;
  flex-shrink: 0;
  align-items: center;
  background-color: #fff;
  border-radius: 4px 4px 0 0;
}

.shift-list__search {
  max-width: 300px;
}

.shift-list__bulk-actions {
  display: flex;
  gap: 8px;
  align-items: center;
  flex: 1;
}

.shift-list__toolbar-actions {
  display: flex;
  gap: 8px;
  align-items: center;
}

.shift-list__selection-count {
  font-size: 13px;
  color: #374151;
  font-weight: 500;
  padding: 0 8px;
}

.shift-list__table {
  background: #fff;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  flex: 1;
  overflow: auto; /* Cho phép scroll cả 2 chiều */
  display: flex;
  flex-direction: column;
  min-height: 0; /* Quan trọng để flex child có thể scroll */
}

.shift-list__code {
  font-weight: 500;
  color: #1f2937;
}

.shift-list__name {
  color: #374151;
}

.shift-list__status {
  display: inline-block;
  padding: 4px 12px;
  border-radius: 12px;
  font-size: 13px;
  font-weight: 500;
}

.shift-list__status--active {
  background: #d1fae5;
  color: #065f46;
}

.shift-list__status--inactive {
  background: #fee2e2;
  color: #991b1b;
}

.shift-list__row-actions {
  display: flex;
  gap: 4px;
  justify-content: flex-end;
}

.shift-list__row-actions :deep(.ms-button) {
  width: 24px;
  height: 24px;
  padding: 0;
  border-radius: 50%;
  min-width: 24px;
}

.shift-list__row-actions :deep(.ms-button__icon) {
  font-size: 14px;
  margin: 0;
}

/* Context menu styles */
.shift-list__context-menu {
  position: fixed;
  z-index: 9999;
  background: #ffffff;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  min-width: 160px;
  padding: 4px 0;
}

.shift-list__context-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 12px;
  cursor: pointer;
  font-size: 14px;
  color: #1f2937;
  transition: background-color 0.2s;
}
.shift-list__context-menu-text {
  font-size: 13px;
}

.shift-list__context-item:hover {
  background-color: #f3f4f6;
}

.shift-list__context-item i {
  font-size: 16px;
  color: #6b7280;
}

.shift-list__context-item--danger {
  color: #ef4444;
}

.shift-list__context-item--danger i {
  color: #ef4444;
}

.shift-list__context-item--danger:hover {
  background-color: #fee;
}

.shift-list__pagination {
  display: flex;
  flex-shrink: 0;
  background-color: #f3f4f6;
  height: 44px;
  min-height: 44px;
}

.shift-list__delete-warning {
  color: #ef4444;
  font-size: 13px;
  margin-top: 8px;
}
.ms-button__icon {
  background-color: #ef4444;
}
</style>
