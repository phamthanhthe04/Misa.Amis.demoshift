<script setup>
import { computed, ref } from 'vue'
import MSTableFilter from '../MSTableFilter/MSTableFilter.vue'

const props = defineProps({
  columns: {
    type: Array,
    required: true,
    default: () => [],
    validator: (value) => {
      return value.every((col) => {
        // Actions column doesn't need prop, only label
        if (col.prop === 'actions' || !col.prop) {
          return col.label !== undefined
        }
        return col.prop && col.label !== undefined
      })
    },
  },
  data: {
    type: Array,
    required: true,
    default: () => [],
  },
  loading: {
    type: Boolean,
    default: false,
  },
  selectable: {
    type: Boolean,
    default: false,
  },
  selectedRows: {
    type: Array,
    default: () => [],
  },
  rowKey: {
    type: String,
    default: 'id',
  },
  emptyText: {
    type: String,
    default: 'Không có dữ liệu',
  },
  striped: {
    type: Boolean,
    default: false,
  },
  bordered: {
    type: Boolean,
    default: true,
  },
  hover: {
    type: Boolean,
    default: true,
  },
  showActions: {
    type: Boolean,
    default: false,
  },
  stickyHeader: {
    type: Boolean,
    default: true,
  },
  activeFilters: {
    type: Object,
    default: () => ({}),
  },
})

const emit = defineEmits(['row-click', 'selection-change', 'sort-change', 'filter-change'])

const isAllSelected = computed(() => {
  if (props.data.length === 0) return false
  return props.data.every((row) =>
    props.selectedRows.some((selected) => selected[props.rowKey] === row[props.rowKey]),
  )
})

const isIndeterminate = computed(() => {
  // Không hiện indeterminate nữa - chỉ hiện checked hoặc không
  return false
})

const tableClasses = computed(() => [
  'ms-table',
  {
    'ms-table--striped': props.striped,
    'ms-table--bordered': props.bordered,
    'ms-table--hover': props.hover,
    'ms-table--sticky-header': props.stickyHeader,
  },
])

const handleSelectAll = (event) => {
  const checked = event.target.checked
  if (checked) {
    emit('selection-change', [...props.data])
  } else {
    emit('selection-change', [])
  }
}

const handleSelectRow = (row) => {
  const index = props.selectedRows.findIndex(
    (selected) => selected[props.rowKey] === row[props.rowKey],
  )
  let newSelection = [...props.selectedRows]

  if (index > -1) {
    newSelection.splice(index, 1)
  } else {
    newSelection.push(row)
  }

  emit('selection-change', newSelection)
}

const isRowSelected = (row) => {
  return props.selectedRows.some((selected) => selected[props.rowKey] === row[props.rowKey])
}

const handleRowClick = (row) => {
  emit('row-click', row)
}

// Sort popup state
const showSortPopup = ref(false)
const sortPopupColumn = ref(null)
const sortPopupPosition = ref({ top: 0, left: 0 })

// Filter popup state
const showFilterPopup = ref(false)
const filterPopupColumn = ref(null)
const filterPopupPosition = ref({ top: 0, left: 0 })
const hoveredColumn = ref(null)

const handleSort = (column, event) => {
  if (column.sortable) {
    const rect = event.currentTarget.getBoundingClientRect()
    sortPopupColumn.value = column
    sortPopupPosition.value = {
      top: rect.bottom + window.scrollY,
      left: rect.left + window.scrollX,
    }
    showSortPopup.value = true
  }
}

const handleSortOption = (option) => {
  emit('sort-change', { column: sortPopupColumn.value, order: option })
  showSortPopup.value = false
}

const closeSortPopup = () => {
  showSortPopup.value = false
}

const getCellValue = (row, column) => {
  if (column.formatter && typeof column.formatter === 'function') {
    return column.formatter(row[column.prop], row)
  }
  return row[column.prop]
}

const handleFilterClick = (column, event) => {
  event.stopPropagation()
  if (column.filterable) {
    const rect = event.currentTarget.getBoundingClientRect()
    filterPopupColumn.value = column
    filterPopupPosition.value = {
      top: rect.bottom + window.scrollY,
      left: rect.left + window.scrollX,
    }
    showFilterPopup.value = true
  }
}

const handleFilterApply = (filter) => {
  emit('filter-change', { action: 'apply', filter })
}

const handleFilterClear = (field) => {
  emit('filter-change', { action: 'clear', field })
}

const closeFilterPopup = () => {
  showFilterPopup.value = false
}

const hasActiveFilter = (column) => {
  return props.activeFilters && props.activeFilters[column.prop]
}
</script>

<template>
  <div class="ms-table-wrapper">
    <div class="ms-table-container">
      <table :class="tableClasses">
        <thead>
          <tr>
            <th v-if="selectable" class="ms-table__cell ms-table__cell--checkbox">
              <input
                type="checkbox"
                :checked="isAllSelected"
                :indeterminate="isIndeterminate"
                @change="handleSelectAll"
              />
            </th>
            <th
              v-for="column in columns"
              :key="column.prop"
              :class="[
                'ms-table__cell',
                `ms-table__cell--${column.align || 'left'}`,
                { 'ms-table__cell--sortable': column.sortable },
                { 'ms-table__cell--filterable': column.filterable },
                { 'ms-table__cell--sticky-right': column.fixed === 'right' },
              ]"
              :style="{ width: column.width }"
              @mouseenter="hoveredColumn = column.prop"
              @mouseleave="hoveredColumn = null"
              @click="handleSort(column, $event)"
            >
              <div class="ms-table__cell-content">
                {{ column.label }}
                <span
                  v-if="
                    column.filterable && (hoveredColumn === column.prop || hasActiveFilter(column))
                  "
                  class="ms-table__filter-icon"
                  :class="{ 'ms-table__filter-icon--active': hasActiveFilter(column) }"
                  @click="handleFilterClick(column, $event)"
                >
                  <i class="ms-icon ms-icon-filter"></i>
                </span>
              </div>
            </th>
            <th v-if="showActions" class="ms-table__cell ms-table__cell--actions">Thao tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="loading" class="ms-table__loading">
            <td
              :colspan="columns.length + (selectable ? 1 : 0) + (showActions ? 1 : 0)"
              class="ms-table__cell"
            >
              <div class="ms-table__loading-content">
                <span class="ms-table__spinner"></span>
                <span>Đang tải dữ liệu...</span>
              </div>
            </td>
          </tr>
          <tr v-else-if="data.length === 0" class="ms-table__empty">
            <td
              :colspan="columns.length + (selectable ? 1 : 0) + (showActions ? 1 : 0)"
              class="ms-table__cell"
            >
              {{ emptyText }}
            </td>
          </tr>
          <tr
            v-else
            v-for="(row, index) in data"
            :key="row[rowKey] || index"
            :class="['ms-table__row', { 'ms-table__row--selected': isRowSelected(row) }]"
            @click="handleRowClick(row)"
          >
            <td v-if="selectable" class="ms-table__cell ms-table__cell--checkbox">
              <input
                type="checkbox"
                :checked="isRowSelected(row)"
                @click.stop
                @change="handleSelectRow(row)"
              />
            </td>
            <td
              v-for="column in columns"
              :key="column.prop"
              :class="[
                'ms-table__cell',
                `ms-table__cell--${column.align || 'left'}`,
                { 'ms-table__cell--sticky-right': column.fixed === 'right' },
              ]"
            >
              <slot :name="column.prop" :row="row" :column="column">
                {{ getCellValue(row, column) }}
              </slot>
            </td>
            <td v-if="showActions" class="ms-table__cell ms-table__cell--actions">
              <div class="ms-table__actions">
                <slot name="actions" :row="row"></slot>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Sort Popup -->
    <Teleport to="body">
      <div v-if="showSortPopup" class="ms-table__sort-popup-backdrop" @click="closeSortPopup">
        <div
          class="ms-table__sort-popup"
          :style="{ top: sortPopupPosition.top + 'px', left: sortPopupPosition.left + 'px' }"
          @click.stop
        >
          <div class="ms-table__sort-popup-content">
            <button class="ms-table__sort-option" @click="handleSortOption('none')">
              <i class="ms-icon ms-icon-sort-none"></i>
              <span>Không sắp xếp</span>
            </button>
            <button class="ms-table__sort-option" @click="handleSortOption('asc')">
              <i class="ms-icon ms-icon-sort-ascending"></i>
              <span>Tăng dần</span>
            </button>
            <button class="ms-table__sort-option" @click="handleSortOption('desc')">
              <i class="ms-icon ms-icon-sort-descending"></i>
              <span>Giảm dần</span>
            </button>
            <button class="ms-table__sort-option" @click="handleSortOption('pin-column')">
              <i class="ms-icon ms-icon-pin-column"></i>
              <span>Ghim cột</span>
            </button>
            <button class="ms-table__sort-option" @click="handleSortOption('unpin-column')">
              <i class="ms-icon ms-icon-unpin-column"></i>
              <span>Bỏ ghim cột</span>
            </button>
          </div>
        </div>
      </div>
    </Teleport>

    <!-- Filter Popup -->
    <MSTableFilter
      :show="showFilterPopup"
      :column="filterPopupColumn"
      :position="filterPopupPosition"
      :current-filter="filterPopupColumn ? activeFilters[filterPopupColumn.prop] : null"
      @close="closeFilterPopup"
      @apply="handleFilterApply"
      @clear="handleFilterClear"
    />
  </div>
</template>

<style scoped>
.ms-table-wrapper {
  display: flex;
  flex-direction: column;
  height: 100%;
  border: 1px solid #e5e7eb;
  background: #ffffff;
  overflow: hidden;
  min-height: 0; /* Quan trọng cho flex scrolling */
}

.ms-table-container {
  flex: 1;
  overflow: auto; /* Scroll cả 2 chiều */
  position: relative;
  min-height: 0; /* Quan trọng cho flex scrolling */
}

.ms-table {
  width: 100%;
  min-width: max-content; /* Đảm bảo table không bị nén khi có nhiều cột */
  border-collapse: separate;
  border-spacing: 0;
  background: #ffffff;
}

.ms-table--bordered .ms-table__cell:last-child {
  border-right: none;
}

.ms-table--sticky-header thead th {
  position: sticky;
  top: 0;
  z-index: 10;
}

.ms-table thead {
  background: #f3f4f6;
}

.ms-table thead th {
  background: #f9fafb;
}

.ms-table__cell {
  text-align: left;
  border-bottom: 1px solid #e5e7eb;
}

.ms-table__cell--left {
  text-align: left;
}

.ms-table__cell--center {
  text-align: center;
}

.ms-table__cell--right {
  text-align: right;
  padding-right: 16px;
}

.ms-table__cell--checkbox {
  width: 48px;
  text-align: center;
}

.ms-table__cell--sticky-right {
  position: sticky;
  right: 0;
  background: #ffffff;
  z-index: 5;
}

.ms-table thead .ms-table__cell--sticky-right {
  background: #f9fafb;
  z-index: 11;
}

/* Shadow cho sticky right column */
.ms-table__cell--sticky-right::before {
  content: '';
  position: absolute;
  left: 0;
  top: 0;
  bottom: 0;
  width: 1px;
  box-shadow: -2px 0 4px rgba(0, 0, 0, 0.08);
  pointer-events: none;
}

.ms-table--hover .ms-table__row:hover .ms-table__cell--sticky-right {
  background: #e5e7eb;
}

.ms-table--striped tbody .ms-table__row:nth-child(even) .ms-table__cell--sticky-right {
  background: #f9fafb;
}

.ms-table__row--selected .ms-table__cell--sticky-right {
  background: #a4f6d3 !important;
}

.ms-table__cell--actions {
  width: 120px;
  text-align: center;
  position: sticky;
  right: 0;
  background: #ffffff;
  z-index: 5;
}

.ms-table thead .ms-table__cell--actions {
  background: #f9fafb;
  z-index: 11;
}

/* Shadow cho sticky actions column */
.ms-table__cell--actions::before {
  content: '';
  position: absolute;
  left: 0;
  top: 0;
  bottom: 0;
  width: 1px;
  box-shadow: -2px 0 4px rgba(0, 0, 0, 0.08);
  pointer-events: none;
}

.ms-table__cell--sortable {
  cursor: pointer;
  user-select: none;
}

.ms-table__cell--sortable:hover {
  background: #f3f4f6;
}

.ms-table__cell-content {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 13px;
  font-weight: 600;
  color: #374151;
  height: 33px;
}

.ms-table__sort-icon {
  color: #9ca3af;
  font-size: 12px;
}

.ms-table__filter-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 20px;
  height: 20px;
  color: #9ca3af;
  font-size: 12px;
  border-radius: 3px;
  transition: all 0.2s;
}

.ms-table__filter-icon:hover {
  background: #e5e7eb;
  color: #374151;
}

.ms-table__filter-icon--active {
  color: #059669;
  background: #d1fae5;
}

.ms-table__filter-icon--active:hover {
  background: #a7f3d0;
}

.ms-table__cell--filterable {
  cursor: pointer;
  user-select: none;
}

.ms-table__cell--filterable:hover {
  background: #f3f4f6;
}

.ms-table__row {
  cursor: pointer;
}

.ms-table--hover .ms-table__row:hover {
  background: #e5e7eb;
}

.ms-table--hover .ms-table__row:hover .ms-table__cell--actions {
  background: #e5e7eb;
}

.ms-table--striped tbody .ms-table__row:nth-child(even) {
  background: #f9fafb;
}

.ms-table--striped tbody .ms-table__row:nth-child(even) .ms-table__cell--actions {
  background: #f9fafb;
}

.ms-table__row--selected {
  background: #a4f6d3 !important;
}

.ms-table__row--selected .ms-table__cell--actions {
  background: #eff6ff !important;
}

.ms-table tbody .ms-table__cell {
  font-size: 13px;
  color: #1f2937;
  height: 32px;
}

.ms-table__actions {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}

.ms-table__loading,
.ms-table__empty {
  text-align: center;
}

.ms-table__loading-content {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  padding: 40px 0;
  color: #6b7280;
}

.ms-table__spinner {
  width: 20px;
  height: 20px;
  border: 2px solid #e5e7eb;
  border-top-color: #3b82f6;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

input[type='checkbox'] {
  width: 16px;
  height: 16px;
  cursor: pointer;
  accent-color: #3b82f6;
}

/* Sort Popup */
.ms-table__sort-popup-backdrop {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  z-index: 1000;
  background: transparent;
}

.ms-table__sort-popup {
  position: absolute;
  background: #ffffff;
  border: 1px solid #e5e7eb;
  border-radius: 4px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  min-width: 240px;
  z-index: 1001;
}

.ms-table__sort-popup-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  border-bottom: 1px solid #e5e7eb;
  font-size: 13px;
  font-weight: 600;
  color: #374151;
}

.ms-table__sort-popup-close {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
  border: none;
  background: transparent;
  cursor: pointer;
  color: #6b7280;
  border-radius: 4px;
  transition: all 0.2s;
}

.ms-table__sort-popup-close:hover {
  background: #f3f4f6;
  color: #374151;
}

.ms-table__sort-popup-content {
  padding: 8px;
}

.ms-table__sort-option {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;
  padding: 8px 12px;
  border: none;
  background: transparent;
  text-align: left;
  font-size: 13px;
  color: #374151;
  cursor: pointer;
  border-radius: 4px;
  transition: all 0.2s;
}

.ms-table__sort-option:hover {
  background: #f3f4f6;
}

.ms-table__sort-option i {
  font-size: 16px;
  color: #6b7280;
}
</style>
