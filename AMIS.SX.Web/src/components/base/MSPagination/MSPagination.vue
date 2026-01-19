<script setup>
import { computed } from 'vue'

const props = defineProps({
  currentPage: {
    type: Number,
    required: true,
    default: 1,
  },
  pageSize: {
    type: Number,
    required: true,
    default: 20,
  },
  total: {
    type: Number,
    required: true,
    default: 0,
  },
  pageSizes: {
    type: Array,
    default: () => [10, 20, 30, 50, 100],
  },
})

const emit = defineEmits(['update:currentPage', 'update:pageSize', 'size-change', 'current-change'])

const totalPages = computed(() => Math.ceil(props.total / props.pageSize))

const startRecord = computed(() => {
  if (props.total === 0) return 0
  return (props.currentPage - 1) * props.pageSize + 1
})

const endRecord = computed(() => {
  const end = props.currentPage * props.pageSize
  return end > props.total ? props.total : end
})

const handlePageChange = (page) => {
  if (page < 1 || page > totalPages.value) return
  if (page === props.currentPage) return

  emit('update:currentPage', page)
  emit('current-change', page)
}

const handleFirst = () => {
  handlePageChange(1)
}

const handlePrev = () => {
  handlePageChange(props.currentPage - 1)
}

const handleNext = () => {
  handlePageChange(props.currentPage + 1)
}

const handleLast = () => {
  handlePageChange(totalPages.value)
}

const handleSizeChange = (event) => {
  const newSize = parseInt(event.target.value)
  emit('update:pageSize', newSize)
  emit('size-change', newSize)
  // Reset to page 1 when changing page size
  emit('update:currentPage', 1)
  emit('current-change', 1)
}
</script>

<template>
  <div class="ms-pagination">
    <!-- Left: Total count -->
    <div class="ms-pagination__total">
      Tổng số: <span class="ms-pagination__total-item">{{ total }}</span>
    </div>

    <!-- Right: Controls -->
    <div class="ms-pagination__controls">
      <!-- Page size selector -->
      <div>Số dòng/trang</div>
      <div class="ms-pagination__sizes">
        <select :value="pageSize" class="ms-pagination__select" @change="handleSizeChange">
          <option v-for="size in pageSizes" :key="size" :value="size">{{ size }}</option>
        </select>
      </div>

      <!-- Range display -->
      <div class="ms-pagination__range">{{ startRecord }} - {{ endRecord }}</div>

      <!-- Navigation buttons -->
      <div class="ms-pagination__nav">
        <button
          class="ms-pagination__btn"
          :disabled="currentPage === 1"
          title="Trang đầu"
          @click="handleFirst"
        >
          <i class="ms-icon ms-icon-first-page"></i>
        </button>
        <button
          class="ms-pagination__btn"
          :disabled="currentPage === 1"
          title="Trang trước"
          @click="handlePrev"
        >
          <i class="ms-icon ms-icon-prev-page"></i>
        </button>
        <button
          class="ms-pagination__btn"
          :disabled="currentPage === totalPages"
          title="Trang sau"
          @click="handleNext"
        >
          <i class="ms-icon ms-icon-next-page"></i>
        </button>
        <button
          class="ms-pagination__btn"
          :disabled="currentPage === totalPages"
          title="Trang cuối"
          @click="handleLast"
        >
          <i class="ms-icon ms-icon-last-page"></i>
        </button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.ms-pagination {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  font-size: 13px;
  width: 100%;
}

.ms-pagination__total {
  font-size: 13px;
  color: #374151;
  font-weight: 500;
}

.ms-pagination__total-item {
  font-weight: 700;
}

.ms-pagination__controls {
  display: flex;
  align-items: center;
  gap: 16px;
}

.ms-pagination__sizes {
  display: flex;
  align-items: center;
}

.ms-pagination__select {
  padding: 6px 32px 6px 12px;
  font-size: 13px;
  color: #374151;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  background: #ffffff;
  cursor: pointer;
  outline: none;
  transition: all 0.2s;
  appearance: none;
  background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='12' height='12' viewBox='0 0 12 12'%3E%3Cpath fill='%236b7280' d='M6 8L2 4h8z'/%3E%3C/svg%3E");
  background-repeat: no-repeat;
  background-position: right 8px center;
}

.ms-pagination__select:hover {
  border-color: #9ca3af;
}

.ms-pagination__select:focus {
  border-color: #059669;
  box-shadow: 0 0 0 3px rgba(5, 150, 105, 0.1);
}

.ms-pagination__range {
  font-size: 13px;
  color: #6b7280;
  min-width: 80px;
  text-align: center;
}

.ms-pagination__nav {
  display: flex;
  align-items: center;
  gap: 4px;
}

.ms-pagination__btn {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  background: #ffffff;
  cursor: pointer;
  transition: all 0.2s;
  color: #374151;
}

.ms-pagination__btn:hover:not(:disabled) {
  background: #f3f4f6;
  border-color: #9ca3af;
}

.ms-pagination__btn:active:not(:disabled) {
  background: #e5e7eb;
}

.ms-pagination__btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.ms-pagination__btn i {
  font-size: 16px;
}
</style>
