<!---
///<summary>
/// ShiftFormModal.vue
/// Form thêm/sửa ca làm việc
///</summary>
///Created by PTThe (14/01/2026)
--->

<script setup>
import { ref, computed, watch } from 'vue'
import MSModal from '@/components/base/MSModal/MSModal.vue'
import MSInput from '@/components/base/MSInput/MSInput.vue'
import MSTimePicker from '@/components/base/MSTimePicker/MSTimePicker.vue'
import MSTextarea from '@/components/base/MSTextarea/MSTextarea.vue'
import MSButton from '@/components/base/MSButton/MSButton.vue'

const props = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
  shift: {
    type: Object,
    default: null,
  },
  mode: {
    type: String,
    default: 'add', // 'add' | 'edit'
    validator: (value) => ['add', 'edit'].includes(value),
  },
})

const emit = defineEmits(['close', 'submit'])

// Form data
const formData = ref({
  code: '',
  name: '',
  startTime: '',
  endTime: '',
  breakStartTime: '',
  breakEndTime: '',
  workingHours: '',
  breakHours: '',
  description: '',
})

// Form errors
const errors = ref({
  code: '',
  name: '',
  startTime: '',
  endTime: '',
  breakStartTime: '',
  breakEndTime: '',
})

// Loading state
const isSubmitting = ref(false)

// Modal title
const modalTitle = computed(() => {
  return props.mode === 'add' ? 'Thêm Ca làm việc' : 'Sửa Ca làm việc'
})

// Watch shift prop to populate form
watch(
  () => props.shift,
  (newShift) => {
    if (newShift) {
      formData.value = {
        code: newShift.code || '',
        name: newShift.name || '',
        startTime: newShift.startTime || '',
        endTime: newShift.endTime || '',
        breakStartTime: newShift.breakStartTime || '',
        breakEndTime: newShift.breakEndTime || '',
        workingHours: newShift.workingHours || '',
        breakHours: newShift.breakHours || '',
        description: newShift.description || '',
      }
    } else {
      resetForm()
    }
  },
  { immediate: true },
)

// Reset form
const resetForm = () => {
  formData.value = {
    code: '',
    name: '',
    startTime: '',
    endTime: '',
    breakStartTime: '',
    breakEndTime: '',
    workingHours: '',
    breakHours: '',
    description: '',
  }
  errors.value = {
    code: '',
    name: '',
    startTime: '',
    endTime: '',
    breakStartTime: '',
    breakEndTime: '',
  }
}

// Validate form
const validateForm = () => {
  let isValid = true
  errors.value = {
    code: '',
    name: '',
    startTime: '',
    endTime: '',
    breakStartTime: '',
    breakEndTime: '',
  }

  if (!formData.value.code.trim()) {
    errors.value.code = 'Mã ca không được để trống'
    isValid = false
  }

  if (!formData.value.name.trim()) {
    errors.value.name = 'Tên ca không được để trống'
    isValid = false
  }

  if (!formData.value.startTime) {
    errors.value.startTime = 'Giờ vào ca không được để trống'
    isValid = false
  }

  if (!formData.value.endTime) {
    errors.value.endTime = 'Giờ hết ca không được để trống'
    isValid = false
  }

  // Validate time logic
  if (formData.value.startTime && formData.value.endTime) {
    if (formData.value.startTime >= formData.value.endTime) {
      errors.value.endTime = 'Giờ hết ca phải sau giờ vào ca'
      isValid = false
    }
  }

  if (formData.value.breakStartTime && formData.value.breakEndTime) {
    if (formData.value.breakStartTime >= formData.value.breakEndTime) {
      errors.value.breakEndTime = 'Kết thúc nghỉ giữa ca phải sau bắt đầu nghỉ giữa ca'
      isValid = false
    }
  }

  return isValid
}

// Calculate working hours
const calculateWorkingHours = () => {
  if (formData.value.startTime && formData.value.endTime) {
    const [startH, startM] = formData.value.startTime.split(':').map(Number)
    const [endH, endM] = formData.value.endTime.split(':').map(Number)

    let totalMinutes = endH * 60 + endM - (startH * 60 + startM)

    // Subtract break time if exists
    if (formData.value.breakStartTime && formData.value.breakEndTime) {
      const [breakStartH, breakStartM] = formData.value.breakStartTime.split(':').map(Number)
      const [breakEndH, breakEndM] = formData.value.breakEndTime.split(':').map(Number)
      const breakMinutes = breakEndH * 60 + breakEndM - (breakStartH * 60 + breakStartM)

      formData.value.breakHours = (breakMinutes / 60).toFixed(2)
      totalMinutes -= breakMinutes
    }

    formData.value.workingHours = (totalMinutes / 60).toFixed(2)
  }
}

// Watch time changes to auto calculate
watch(
  () => [
    formData.value.startTime,
    formData.value.endTime,
    formData.value.breakStartTime,
    formData.value.breakEndTime,
  ],
  () => {
    calculateWorkingHours()
  },
)

// Handle submit
const handleSubmit = async (closeAfter = true) => {
  if (!validateForm()) {
    return
  }

  isSubmitting.value = true

  try {
    emit('submit', { ...formData.value })
    resetForm()

    // Nếu closeAfter = true (nút Lưu), đóng modal
    // Nếu false (nút Lưu và Thêm), giữ modal mở
    if (closeAfter) {
      emit('close')
    }
  } catch (error) {
    console.error('Error submitting form:', error)
  } finally {
    isSubmitting.value = false
  }
}

// Handle save and add more
const handleSaveAndAdd = async () => {
  await handleSubmit(false)
}

// Handle cancel
const handleCancel = () => {
  resetForm()
  emit('close')
}

// Handle close
const handleClose = () => {
  resetForm()
  emit('close')
}
</script>

<template>
  <MSModal :show="show" :title="modalTitle" size="large" @close="handleClose">
    <template #default>
      <form class="shift-form" @submit.prevent="handleSubmit">
        <!-- Row 1: Mã ca và Tên ca -->
        <div class="shift-form__row">
          <div class="shift-form__col">
            <MSInput
              v-model="formData.code"
              label="Mã ca"
              required
              :error="errors.code"
              :disabled="mode === 'edit'"
            />
          </div>
          <div class="shift-form__col">
            <MSInput v-model="formData.name" label="Tên ca" required :error="errors.name" />
          </div>
        </div>

        <!-- Row 2: Giờ vào ca và Giờ hết ca -->
        <div class="shift-form__row">
          <div class="shift-form__col">
            <MSTimePicker
              v-model="formData.startTime"
              label="Giờ vào ca"
              placeholder="HH:MM"
              required
              :error="errors.startTime"
            />
          </div>
          <div class="shift-form__col">
            <MSTimePicker
              v-model="formData.endTime"
              label="Giờ hết ca"
              placeholder="HH:MM"
              required
              :error="errors.endTime"
            />
          </div>
        </div>

        <!-- Row 3: Bắt đầu nghỉ giữa ca và Kết thúc nghỉ giữa ca -->
        <div class="shift-form__row">
          <div class="shift-form__col">
            <MSTimePicker
              v-model="formData.breakStartTime"
              label="Bắt đầu nghỉ giữa ca"
              placeholder="HH:MM"
              :error="errors.breakStartTime"
            />
          </div>
          <div class="shift-form__col">
            <MSTimePicker
              v-model="formData.breakEndTime"
              label="Kết thúc nghỉ giữa ca"
              placeholder="HH:MM"
              :error="errors.breakEndTime"
            />
          </div>
        </div>

        <!-- Row 4: Thời gian làm việc và Thời gian nghỉ giữa ca (Read-only) -->
        <div class="shift-form__row">
          <div class="shift-form__col">
            <MSInput v-model="formData.workingHours" label="Thời gian làm việc (giờ)" readonly />
          </div>
          <div class="shift-form__col">
            <MSInput v-model="formData.breakHours" label="Thời gian nghỉ giữa ca (giờ)" readonly />
          </div>
        </div>

        <!-- Row 5: Mô tả -->
        <div class="shift-form__row shift-form__row--full">
          <MSTextarea
            v-model="formData.description"
            label="Mô tả"
            placeholder="Nhập mô tả ca làm việc"
            :rows="3"
          />
        </div>
      </form>
    </template>

    <template #footer>
      <div class="shift-form__footer">
        <MSButton variant="outline" @click="handleCancel"> Hủy </MSButton>
        <MSButton variant="outline" :loading="isSubmitting" @click="handleSaveAndAdd">
          Lưu và Thêm
        </MSButton>
        <MSButton variant="primary" :loading="isSubmitting" @click="() => handleSubmit(true)">
          Lưu
        </MSButton>
      </div>
    </template>
  </MSModal>
</template>

<style scoped>
.shift-form {
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding: 8px 0;
}

.shift-form__row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;
}

.shift-form__row--full {
  grid-template-columns: 1fr;
}

.shift-form__col {
  display: flex;
  flex-direction: column;
}

.shift-form__footer {
  display: flex;
  justify-content: flex-end;
  gap: 8px;
  padding: 16px 0 0 0;
}

/* Responsive */
@media (max-width: 768px) {
  .shift-form__row {
    grid-template-columns: 1fr;
  }
}
</style>
