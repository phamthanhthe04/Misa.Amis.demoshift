<template>
  <MSModal
    :show="isVisible"
    :title="isEdit ? 'Sửa ca làm việc' : 'Thêm ca làm việc'"
    width="680px"
    :show-footer="false"
    @close="handleClose"
  >
    <MSFormSkeleton v-if="loading" :fields="8" />

    <form v-else class="shift-form" @submit.prevent="handleSubmit" @keydown="handleKeyDown">
      <!-- Mã ca -->
      <div class="shift-form__field">
        <label class="shift-form__label"> Mã ca <span class="shift-form__required">*</span> </label>
        <MSInput
          ref="firstInputRef"
          v-model="formData.shift_code"
          :error="errors.shift_code"
          tabindex="1"
          @blur="handleShiftCodeBlur"
        />
      </div>

      <!-- Tên ca -->
      <div class="shift-form__field">
        <label class="shift-form__label">
          Tên ca <span class="shift-form__required">*</span>
        </label>
        <MSInput
          v-model="formData.shift_name"
          :error="errors.shift_name"
          tabindex="2"
          @blur="() => validateField('shift_name')"
        />
      </div>

      <!-- Giờ vào ca + Giờ hết ca -->
      <div class="shift-form__row">
        <div class="shift-form__field shift-form__field--left">
          <label class="shift-form__label">
            Giờ vào ca <span class="shift-form__required">*</span>
          </label>
          <MSTimePicker
            v-model="formData.start_time"
            placeholder="HH:MM"
            :error="errors.start_time"
            tabindex="3"
            @blur="() => validateField('start_time')"
          />
        </div>

        <div class="shift-form__field shift-form__field--right">
          <label class="shift-form__label">
            Giờ hết ca <span class="shift-form__required">*</span>
          </label>
          <MSTimePicker
            v-model="formData.end_time"
            placeholder="HH:MM"
            :error="errors.end_time"
            tabindex="4"
            @blur="() => validateField('end_time')"
          />
        </div>
      </div>

      <!-- Bắt đầu nghỉ giữa ca + Kết thúc nghỉ giữa ca -->
      <div class="shift-form__row">
        <div class="shift-form__field shift-form__field--left">
          <label class="shift-form__label">Bắt đầu nghỉ giữa ca</label>
          <MSTimePicker
            v-model="formData.break_start_time"
            placeholder="HH:MM"
            :error="errors.break_start_time"
            tabindex="5"
          />
        </div>

        <div class="shift-form__field shift-form__field--right">
          <label class="shift-form__label">Kết thúc nghỉ giữa ca</label>
          <MSTimePicker
            v-model="formData.break_end_time"
            placeholder="HH:MM"
            :error="errors.break_end_time"
            tabindex="6"
          />
        </div>
      </div>

      <!-- Thời gian làm việc + Thời gian nghỉ giữa ca -->
      <div class="shift-form__row">
        <div class="shift-form__field shift-form__field--left">
          <label class="shift-form__label">Thời gian làm việc (giờ)</label>
          <MSInput :model-value="calculatedWorkHours" readonly tabindex="-1" />
        </div>

        <div class="shift-form__field shift-form__field--right">
          <label class="shift-form__label shift-form__label--break-hours"
            >Thời gian nghỉ giữa ca (giờ)</label
          >
          <MSInput :model-value="calculatedBreakHours" readonly tabindex="-1" />
        </div>
      </div>

      <!-- Ghi chú -->
      <div class="shift-form__field shift-form__field--full">
        <label class="shift-form__label">Ghi chú</label>
        <MSTextarea v-model="formData.description" :rows="3" tabindex="7" />
      </div>

      <!-- Trạng thái (chỉ hiện khi sửa) -->
      <div v-if="isEdit" class="shift-form__field shift-form__field--full">
        <label class="shift-form__label">Trạng thái</label>
        <div class="shift-form__radio-group">
          <label class="shift-form__radio">
            <input
              type="radio"
              name="status"
              :value="true"
              v-model="formData.status"
              class="shift-form__radio-input"
              tabindex="8"
            />
            <span class="shift-form__radio-label">Đang sử dụng</span>
          </label>
          <label class="shift-form__radio">
            <input
              type="radio"
              name="status"
              :value="false"
              v-model="formData.status"
              class="shift-form__radio-input"
              tabindex="8"
            />
            <span class="shift-form__radio-label">Ngừng sử dụng</span>
          </label>
        </div>
      </div>

      <!-- Footer buttons -->
      <div class="shift-form__footer">
        <MSButton
          type="button"
          size="sm"
          variant="secondary"
          title="Hủy"
          tabindex="11"
          @click="handleCancel"
          @keydown.tab="handleLastButtonTab"
        >
          Hủy
        </MSButton>
        <MSButton
          variant="secondary"
          size="sm"
          title="Lưu và Thêm (Ctrl+Shift+S)"
          :disabled="loading"
          tabindex="10"
          @click="handleSaveAndAdd"
        >
          Lưu và Thêm
        </MSButton>
        <MSButton
          type="submit"
          size="sm"
          variant="primary"
          title="Lưu (Ctrl+S)"
          :disabled="loading"
          tabindex="9"
        >
          Lưu
        </MSButton>
      </div>
    </form>
  </MSModal>

  <!-- Alert for validation errors -->
  <MSAlert
    :show="showAlert"
    :title="alertTitle"
    :message="alertMessage"
    :type="alertType"
    @close="showAlert = false"
    @confirm="showAlert = false"
  />
</template>

<script setup>
import { ref, computed, watch, onMounted, onBeforeUnmount, nextTick } from 'vue'
import {
  MSModal,
  MSInput,
  MSTimePicker,
  MSTextarea,
  MSCheckbox,
  MSFormSkeleton,
  MSAlert,
} from '@/components/base'
import { useForm } from '@/composables/useForm'
import { useToast } from '@/composables/useToast'
import { required, time } from '@/utils/validator'
import { compareIgnoreDiacritics } from '@/utils/string'
import ShiftService from '@/services/modules/ShiftService'
import Shift from '@/models/Shift'
import MSButton from '@/components/base/MSButton/MSButton.vue'

const props = defineProps({
  visible: {
    type: Boolean,
    default: false,
  },
  shiftData: {
    type: Object,
    default: null,
  },
})

const emit = defineEmits(['close', 'success'])

// Ref for first input
const firstInputRef = ref(null)

// Alert state
const showAlert = ref(false)
const alertTitle = ref('Cảnh báo!')
const alertMessage = ref('')
const alertType = ref('warning')

const toast = useToast()
const loading = ref(false)
const isVisible = ref(props.visible)
// Fix: Check shift_id instead of shiftData to determine if it's edit or create
// This allows duplicate feature to work correctly (shiftData exists but shift_id is null)
const isEdit = computed(() => !!props.shiftData?.shift_id)

// Form setup
const initialData = {
  shift_code: '',
  shift_name: '',
  start_time: '',
  end_time: '',
  break_start_time: '',
  break_end_time: '',
  description: '',
  status: true,
}

const validationRules = {
  shift_code: [required('Mã ca là bắt buộc')],
  shift_name: [required('Tên ca là bắt buộc')],
  start_time: [required('Giờ vào ca là bắt buộc'), time()],
  end_time: [required('Giờ hết ca là bắt buộc'), time()],
  break_start_time: [time()],
  break_end_time: [time()],
}

const {
  formData,
  errors,
  isValid,
  validateField,
  validateAll,
  setFormData,
  resetForm,
  setFieldError,
} = useForm(initialData, validationRules)

// Calculated hours
const calculatedWorkHours = computed(() => {
  if (!formData.start_time || !formData.end_time) return ''

  const shiftData = {
    start_time: formData.start_time,
    end_time: formData.end_time,
    break_start_time: formData.break_start_time,
    break_end_time: formData.break_end_time,
  }

  const shift = new Shift(shiftData)
  const hours = shift.getTotalWorkHours()
  return hours || ''
})

const calculatedBreakHours = computed(() => {
  if (!formData.break_start_time || !formData.break_end_time) return ''

  const shiftData = {
    break_start_time: formData.break_start_time,
    break_end_time: formData.break_end_time,
  }

  const shift = new Shift(shiftData)
  const hours = shift.getTotalBreakHours()
  return hours || ''
})

// Helper function to format time from HH:mm:ss to HH:mm
const formatTimeInput = (time) => {
  if (!time) return ''
  // If already in HH:mm format, return as is
  if (time.length === 5) return time
  // Extract HH:mm from HH:mm:ss
  return time.substring(0, 5)
}

// Watch for data changes
watch(
  () => props.shiftData,
  (newData) => {
    if (newData) {
      setFormData({
        ...newData,
        // Format all time fields from HH:mm:ss to HH:mm for input
        start_time: formatTimeInput(newData.start_time),
        end_time: formatTimeInput(newData.end_time),
        break_start_time: formatTimeInput(newData.break_start_time),
        break_end_time: formatTimeInput(newData.break_end_time),
        status: newData.status === 1,
      })
    } else {
      resetForm()
    }
  },
  { immediate: true },
)

watch(
  () => props.visible,
  (newVal) => {
    isVisible.value = newVal
    if (newVal) {
      // Auto focus to first input when modal opens (with delay for modal animation)
      setTimeout(() => {
        nextTick(() => {
          if (firstInputRef.value && typeof firstInputRef.value.focus === 'function') {
            firstInputRef.value.focus()
          }
        })
      }, 200)
    }
  },
  { immediate: true },
)

watch(isVisible, (newVal) => {
  if (!newVal) {
    emit('close')
  }
})

// Validate time range
const validateTimeRange = () => {
  const shiftData = {
    shift_code: formData.shift_code,
    shift_name: formData.shift_name,
    start_time: formData.start_time,
    end_time: formData.end_time,
    break_start_time: formData.break_start_time,
    break_end_time: formData.break_end_time,
  }

  const shift = new Shift(shiftData)
  const result = shift.validate()

  if (!result.valid && result.errors.length > 0) {
    result.errors.forEach((error) => {
      if (error.includes('giờ kết thúc') || error.includes('giờ hết ca')) {
        setFieldError('end_time', error)
      } else if (error.includes('kết thúc nghỉ')) {
        setFieldError('break_end_time', error)
      } else if (error.includes('bắt đầu nghỉ') || error.includes('Thời gian nghỉ')) {
        setFieldError('break_start_time', error)
      }
    })
    return false
  }
  return true
}

// Validate duplicate shift code (ignoring diacritics)
const checkDuplicateShiftCode = async () => {
  if (!formData.shift_code) return true

  try {
    // Get all shifts to check duplicate
    const response = await ShiftService.getShifts({ pageSize: 1000 })
    const shifts = response.items || []

    // Check if shift code already exists (exact match only)
    const duplicate = shifts.find((shift) => {
      // Skip if shift_code is empty/undefined/null
      if (!shift.shift_code) return false

      // Skip current shift when editing
      if (isEdit.value && shift.shift_id === props.shiftData?.shift_id) {
        return false
      }

      // Exact match comparison (case-insensitive but keep diacritics)
      return shift.shift_code.toLowerCase().trim() === formData.shift_code.toLowerCase().trim()
    })

    if (duplicate) {
      setFieldError('shift_code', `Mã ca "${formData.shift_code}" đã tồn tại`)
      return false
    }

    return true
  } catch (error) {
    console.error('Error checking duplicate shift code:', error)
    return true // Don't block if check fails
  }
}

// Handle shift code blur
const handleShiftCodeBlur = async () => {
  // First validate required field
  validateField('shift_code')

  // Then check duplicate if field is not empty
  if (formData.shift_code && !errors.shift_code) {
    await checkDuplicateShiftCode()
  }
}

// Handlers
const handleSubmit = async () => {
  const isFormValid = validateAll()
  const isTimeValid = validateTimeRange()
  const isCodeUnique = await checkDuplicateShiftCode()

  if (!isFormValid || !isTimeValid || !isCodeUnique) {
    // Collect all error messages
    const errorMessages = []
    Object.keys(errors).forEach((key) => {
      if (errors[key]) {
        errorMessages.push(errors[key])
      }
    })

    // Show alert with first error
    if (errorMessages.length > 0) {
      alertTitle.value = 'Cảnh báo!'
      alertMessage.value = errorMessages[0]
      alertType.value = 'warning'
      showAlert.value = true
    }
    return
  }

  loading.value = true
  try {
    const shift = new Shift({
      shift_code: formData.shift_code,
      shift_name: formData.shift_name,
      start_time: formData.start_time,
      end_time: formData.end_time,
      break_start_time: formData.break_start_time,
      break_end_time: formData.break_end_time,
      description: formData.description,
      status: formData.status ? 1 : 0,
    })

    if (isEdit.value) {
      await ShiftService.updateShift(props.shiftData.shift_id, shift)
      toast.success('Cập nhật ca làm việc thành công')
    } else {
      await ShiftService.createShift(shift)
      toast.success('Thêm ca làm việc thành công')
    }

    emit('success')
    isVisible.value = false
  } catch (error) {
    console.error('Error submitting shift:', error)
    toast.error(error.message || 'Có lỗi xảy ra')
  } finally {
    loading.value = false
  }
}

const handleCancel = () => {
  isVisible.value = false
  emit('close')
}

const handleClose = () => {
  isVisible.value = false
  emit('close')
}

const handleSaveAndAdd = async () => {
  const isFormValid = validateAll()
  const isTimeValid = validateTimeRange()
  const isCodeUnique = await checkDuplicateShiftCode()

  if (!isFormValid || !isTimeValid || !isCodeUnique) {
    // Collect all error messages
    const errorMessages = []
    Object.keys(errors).forEach((key) => {
      if (errors[key]) {
        errorMessages.push(errors[key])
      }
    })

    // Show alert with first error
    if (errorMessages.length > 0) {
      alertTitle.value = 'Cảnh báo!'
      alertMessage.value = errorMessages[0]
      alertType.value = 'warning'
      showAlert.value = true
    }
    return
  }

  loading.value = true
  try {
    const shift = new Shift({
      ...formData,
      status: formData.status ? 1 : 0,
    })

    await ShiftService.createShift(shift)
    toast.success('Thêm ca làm việc thành công')

    // Reset form và giữ modal mở
    resetForm()
    emit('success')
  } catch (error) {
    toast.error(error.message || 'Có lỗi xảy ra')
  } finally {
    loading.value = false
  }
}

// Keyboard shortcuts
const handleKeyDown = (event) => {
  // ESC - Close modal
  if (event.key === 'Escape') {
    event.preventDefault()
    handleCancel()
    return
  }

  // Ctrl+S - Save
  if (event.ctrlKey && event.key === 's') {
    event.preventDefault()
    handleSubmit()
    return
  }

  // Ctrl+Shift+S - Save and Add
  if (event.ctrlKey && event.shiftKey && event.key === 'S') {
    event.preventDefault()
    handleSaveAndAdd()
    return
  }
}

// Handle tab on last button to loop back to first input
const handleLastButtonTab = (event) => {
  if (!event.shiftKey) {
    event.preventDefault()
    if (firstInputRef.value) {
      firstInputRef.value.focus()
    }
  }
}

// Global keyboard listener
const handleGlobalKeyDown = (event) => {
  if (!isVisible.value) return

  // ESC to close
  if (event.key === 'Escape') {
    event.preventDefault()
    handleCancel()
  }

  // Ctrl+S to save
  if (event.ctrlKey && !event.shiftKey && event.key === 's') {
    event.preventDefault()
    handleSubmit()
  }

  // Ctrl+Shift+S to save and add
  if (event.ctrlKey && event.shiftKey && event.key === 'S') {
    event.preventDefault()
    handleSaveAndAdd()
  }
}

onMounted(() => {
  document.addEventListener('keydown', handleGlobalKeyDown)
})

onBeforeUnmount(() => {
  document.removeEventListener('keydown', handleGlobalKeyDown)
})
</script>

<style scoped>
.shift-form__row {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 16px;
}

.shift-form__field {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 16px;
}

.shift-form__field--full {
  grid-column: 1 / -1;
}

.shift-form__label {
  width: 150px;
  flex-shrink: 0;
  font-size: 13px;
  font-weight: 500;
  color: #374151;
  text-align: left;
}

.shift-form__label--break-hours {
  width: 175px;
}

.shift-form__label + :deep(.ms-input),
.shift-form__label + :deep(.ms-time-picker),
.shift-form__label + :deep(.ms-textarea) {
  flex: 1;
}

/* Input trong row chia đôi */
.shift-form__row .shift-form__field :deep(.ms-input),
.shift-form__row .shift-form__field :deep(.ms-time-picker) {
  max-width: 122px;
}

/* Input bên trái có margin-right */
.shift-form__field--left :deep(.ms-input),
.shift-form__field--left :deep(.ms-time-picker) {
  margin-right: 36px;
}

.shift-form__field--full .shift-form__label {
  align-self: flex-start;
}

.shift-form__required {
  color: #ef4444;
}

/* Đảm bảo input chiếm hết không gian còn lại */
.shift-form__field :deep(.ms-input),
.shift-form__field :deep(.ms-time-picker),
.shift-form__field :deep(.ms-textarea) {
  flex: 1;
}

.shift-form__field :deep(.ms-checkbox) {
  margin-left: 0;
}

/* Footer buttons */
.shift-form__footer {
  display: flex;
  justify-content: flex-end;
  gap: 8px;
  margin-top: 24px;
  padding-top: 16px;
  border-top: 1px solid #e5e7eb;
}

.shift-form__btn {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 12px;
  font-size: 13px;
  font-weight: 500;
  font-family: 'Inter', sans-serif;
  border: 1px solid transparent;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.2s;
  outline: none;
}

.shift-form__btn:focus-visible {
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.2);
}

.shift-form__btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

/* Cancel button */
.shift-form__btn--cancel {
  background-color: #ffffff;
  color: #374151;
  border-color: #d1d5db;
}

/* Primary button */
.shift-form__btn--primary {
  background-color: #059669;
  color: #ffffff;
  border-color: #059669;
}

.shift-form__btn--primary:hover:not(:disabled) {
  background-color: #047857;
  border-color: #047857;
}

/* Radio group */
.shift-form__radio-group {
  flex: 1;
  display: flex;
  gap: 24px;
}

.shift-form__radio {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  user-select: none;
}

.shift-form__radio-input {
  width: 16px;
  height: 16px;
  cursor: pointer;
  accent-color: #059669;
}

.shift-form__radio-label {
  font-size: 13px;
  color: #374151;
}

.shift-form__radio:hover .shift-form__radio-label {
  color: #059669;
}
</style>
