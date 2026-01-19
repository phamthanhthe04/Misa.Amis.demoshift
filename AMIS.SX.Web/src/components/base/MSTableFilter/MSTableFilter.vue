<!-- 
///<summary>
/// MSTableFilter.vue
/// MISA design system - Table column filter component
///</summary>
///Created by PTThe (18/01/2026) -->

<template>
  <Teleport to="body">
    <div v-if="show" class="ms-table-filter-backdrop" @click="handleClose"></div>
    <div
      v-if="show"
      class="ms-table-filter"
      :style="{ top: position.top + 'px', left: position.left + 'px' }"
      @click.stop
    >
      <!-- Header -->
      <div class="ms-table-filter__header">
        <span class="ms-table-filter__title">Lọc {{ column?.label || 'dữ liệu' }}</span>
        <button class="ms-table-filter__close" @click="handleClose">
          <i class="ms-icon ms-icon-close"></i>
        </button>
      </div>

      <!-- Content -->
      <div class="ms-table-filter__content">
        <!-- Operator Dropdown -->
        <div class="ms-table-filter__field">
          <select v-model="filterOperator" class="ms-table-filter__select">
            <option v-for="op in operators" :key="op.value" :value="op.value">
              {{ op.label }}
            </option>
          </select>
        </div>

        <!-- Value Input -->
        <div class="ms-table-filter__field">
          <input
            v-if="columnType === 'text'"
            v-model="filterValue"
            type="text"
            class="ms-table-filter__input"
            placeholder="Nhập giá trị lọc"
            @keydown.enter="handleApply"
          />

          <input
            v-else-if="columnType === 'number'"
            v-model="filterValue"
            type="number"
            step="0.01"
            class="ms-table-filter__input"
            placeholder="Nhập số"
            @keydown.enter="handleApply"
          />

          <select
            v-else-if="columnType === 'status'"
            v-model="filterValue"
            class="ms-table-filter__select"
          >
            <option value="">Chọn trạng thái</option>
            <option value="1">Đang sử dụng</option>
            <option value="0">Ngừng sử dụng</option>
          </select>
        </div>
      </div>

      <!-- Footer -->
      <div class="ms-table-filter__footer">
        <button class="ms-table-filter__btn ms-table-filter__btn--secondary" @click="handleClear">
          Bỏ lọc
        </button>
        <button class="ms-table-filter__btn ms-table-filter__btn--primary" @click="handleApply">
          Áp dụng
        </button>
      </div>
    </div>
  </Teleport>
</template>

<script setup>
import { ref, computed, watch } from 'vue'

const props = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
  column: {
    type: Object,
    default: null,
  },
  position: {
    type: Object,
    default: () => ({ top: 0, left: 0 }),
  },
  currentFilter: {
    type: Object,
    default: null,
  },
})

const emit = defineEmits(['close', 'apply', 'clear'])

// Operator enum mapping (string name to enum number)
const OPERATOR_ENUM = {
  Contains: 0,
  NotContains: 1,
  StartsWith: 2,
  EndsWith: 3,
  Equals: 4,
  NotEquals: 5,
  GreaterThan: 6,
  GreaterThanOrEqual: 7,
  LessThan: 8,
  LessThanOrEqual: 9,
  In: 10,
  NotIn: 11,
  IsNull: 12,
  IsNotNull: 13,
}

// Determine column type based on prop name
const columnType = computed(() => {
  if (!props.column) return 'text'

  const prop = props.column.prop
  if (prop === 'status') return 'status'
  if (prop === 'workingHour' || prop === 'breakHour') return 'number'
  return 'text'
})

// Operators based on column type
const operators = computed(() => {
  if (columnType.value === 'number') {
    return [
      { value: 'Equals', label: 'Bằng' },
      { value: 'NotEquals', label: 'Khác' },
      { value: 'GreaterThan', label: 'Lớn hơn' },
      { value: 'GreaterThanOrEqual', label: 'Lớn hơn hoặc bằng' },
      { value: 'LessThan', label: 'Nhỏ hơn' },
      { value: 'LessThanOrEqual', label: 'Nhỏ hơn hoặc bằng' },
    ]
  }

  if (columnType.value === 'status') {
    return [{ value: 'Equals', label: 'Bằng' }]
  }

  // Text type
  return [
    { value: 'Contains', label: 'Chứa' },
    { value: 'NotContains', label: 'Không chứa' },
    { value: 'StartsWith', label: 'Bắt đầu với' },
    { value: 'EndsWith', label: 'Kết thúc với' },
    { value: 'Equals', label: 'Bằng' },
    { value: 'NotEquals', label: 'Khác' },
  ]
})

// Filter state
const filterOperator = ref('Contains')
const filterValue = ref('')

// Watch for current filter changes
watch(
  () => props.currentFilter,
  (newFilter) => {
    if (newFilter) {
      filterOperator.value = newFilter.operator || 'Contains'
      filterValue.value = newFilter.value || ''
    } else {
      filterOperator.value = operators.value[0].value
      filterValue.value = ''
    }
  },
  { immediate: true },
)

// Watch for column type changes
watch(columnType, () => {
  filterOperator.value = operators.value[0].value
})

const handleClose = () => {
  emit('close')
}

const handleApply = () => {
  if (!filterValue.value && columnType.value !== 'status') {
    return
  }

  // Convert value based on column type
  let value = filterValue.value
  if (columnType.value === 'number') {
    value = parseFloat(filterValue.value)
  } else if (columnType.value === 'status') {
    value = parseInt(filterValue.value)
  }

  // Convert operator string to enum number
  const operatorEnum = OPERATOR_ENUM[filterOperator.value]

  emit('apply', {
    field: props.column.prop,
    operator: operatorEnum, // Send enum number, not string
    value: value,
  })
  handleClose()
}

const handleClear = () => {
  filterValue.value = ''
  emit('clear', props.column.prop)
  handleClose()
}
</script>

<style scoped>
.ms-table-filter-backdrop {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  z-index: 1998;
  background: transparent;
}

.ms-table-filter {
  position: fixed;
  z-index: 1999;
  background: #ffffff;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  min-width: 280px;
}

.ms-table-filter__header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  border-bottom: 1px solid #e5e7eb;
}

.ms-table-filter__title {
  font-size: 14px;
  font-weight: 600;
  color: #1f2937;
}

.ms-table-filter__close {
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

.ms-table-filter__close:hover {
  background: #f3f4f6;
  color: #374151;
}

.ms-table-filter__content {
  padding: 16px;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.ms-table-filter__field {
  display: flex;
  flex-direction: column;
}

.ms-table-filter__select,
.ms-table-filter__input {
  width: 100%;
  padding: 8px 12px;
  font-size: 13px;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  outline: none;
  transition: all 0.2s;
}

.ms-table-filter__select:focus,
.ms-table-filter__input:focus {
  border-color: #059669;
  box-shadow: 0 0 0 3px rgba(5, 150, 105, 0.1);
}

.ms-table-filter__select {
  background: #ffffff;
  cursor: pointer;
}

.ms-table-filter__input::placeholder {
  color: #9ca3af;
}

.ms-table-filter__footer {
  display: flex;
  gap: 8px;
  padding: 12px 16px;
  border-top: 1px solid #e5e7eb;
}

.ms-table-filter__btn {
  flex: 1;
  padding: 8px 16px;
  font-size: 13px;
  font-weight: 500;
  border-radius: 4px;
  cursor: pointer;
  border: 1px solid transparent;
  transition: all 0.2s;
}

.ms-table-filter__btn--secondary {
  background: #ffffff;
  color: #374151;
  border-color: #d1d5db;
}

.ms-table-filter__btn--secondary:hover {
  background: #f3f4f6;
}

.ms-table-filter__btn--primary {
  background: #059669;
  color: #ffffff;
  border-color: #059669;
}

.ms-table-filter__btn--primary:hover {
  background: #047857;
}
</style>
