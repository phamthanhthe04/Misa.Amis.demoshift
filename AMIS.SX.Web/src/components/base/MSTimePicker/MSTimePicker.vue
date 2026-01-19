<script setup>
import { computed, ref, watch, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  modelValue: {
    type: String,
    default: '',
  },
  label: {
    type: String,
    default: '',
  },
  placeholder: {
    type: String,
    default: 'HH:MM',
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  required: {
    type: Boolean,
    default: false,
  },
  error: {
    type: String,
    default: '',
  },
  size: {
    type: String,
    default: 'medium',
    validator: (value) => ['small', 'medium', 'large'].includes(value),
  },
  tabindex: {
    type: [String, Number],
    default: null,
  },
})

const emit = defineEmits(['update:modelValue', 'blur', 'focus', 'change'])

const inputRef = ref(null)
const dropdownRef = ref(null)
const isFocused = ref(false)
const showDropdown = ref(false)
const displayValue = ref(props.modelValue || '')

// Generate time options (00:00, 00:30, 01:00, ..., 23:30)
const timeOptions = computed(() => {
  const options = []
  for (let hour = 0; hour < 24; hour++) {
    for (let minute = 0; minute < 60; minute += 30) {
      const h = hour.toString().padStart(2, '0')
      const m = minute.toString().padStart(2, '0')
      options.push(`${h}:${m}`)
    }
  }
  return options
})

const inputClasses = computed(() => [
  'ms-time-picker__field',
  `ms-time-picker__field--${props.size}`,
  {
    'ms-time-picker__field--error': props.error,
    'ms-time-picker__field--disabled': props.disabled,
    'ms-time-picker__field--focused': isFocused.value || showDropdown.value,
  },
])

// Format input value to HH:mm
const formatTimeInput = (value) => {
  // Remove non-digits
  let digits = value.replace(/\D/g, '')

  if (digits.length === 0) return ''
  if (digits.length <= 2) {
    // Only hours
    return digits
  }

  // Format as HH:mm
  let hours = digits.slice(0, 2)
  let minutes = digits.slice(2, 4)

  // Validate hours (00-23)
  hours = Math.min(parseInt(hours) || 0, 23)
    .toString()
    .padStart(2, '0')

  if (minutes) {
    // Validate minutes (00-59)
    minutes = Math.min(parseInt(minutes) || 0, 59)
      .toString()
      .padStart(2, '0')
    return `${hours}:${minutes}`
  }

  return hours
}

const handleInput = (event) => {
  let value = event.target.value
  displayValue.value = value

  // Auto-format when user types
  if (value.length >= 4 && !value.includes(':')) {
    const formatted = formatTimeInput(value)
    displayValue.value = formatted
    emit('update:modelValue', formatted)
  }
}

const handleBlurInput = (event) => {
  isFocused.value = false

  // Format on blur
  if (displayValue.value) {
    const formatted = formatTimeInput(displayValue.value)
    displayValue.value = formatted
    emit('update:modelValue', formatted)
  }

  emit('blur', event)

  // Close dropdown after a delay to allow click on options
  setTimeout(() => {
    showDropdown.value = false
  }, 200)
}

const handleFocus = (event) => {
  isFocused.value = true
  emit('focus', event)
}

const toggleDropdown = () => {
  if (!props.disabled) {
    showDropdown.value = !showDropdown.value
    if (showDropdown.value) {
      inputRef.value?.focus()
    }
  }
}

const selectTime = (time) => {
  displayValue.value = time
  emit('update:modelValue', time)
  emit('change', time)
  showDropdown.value = false
  inputRef.value?.focus()
}

const handleClickOutside = (event) => {
  if (
    dropdownRef.value &&
    !dropdownRef.value.contains(event.target) &&
    !inputRef.value?.contains(event.target)
  ) {
    showDropdown.value = false
  }
}

// Watch modelValue changes from parent
watch(
  () => props.modelValue,
  (newValue) => {
    displayValue.value = newValue || ''
  },
)

onMounted(() => {
  document.addEventListener('click', handleClickOutside)
})

onBeforeUnmount(() => {
  document.removeEventListener('click', handleClickOutside)
})

const focus = () => {
  inputRef.value?.focus()
}

defineExpose({ focus })
</script>

<template>
  <div class="ms-time-picker">
    <label v-if="label" class="ms-time-picker__label">
      {{ label }}
      <span v-if="required" class="ms-time-picker__required">*</span>
    </label>
    <div class="ms-time-picker__wrapper">
      <div class="ms-time-picker__input-wrapper">
        <input
          ref="inputRef"
          v-model="displayValue"
          type="text"
          :placeholder="placeholder"
          :disabled="disabled"
          :tabindex="tabindex"
          :class="inputClasses"
          maxlength="5"
          @input="handleInput"
          @focus="handleFocus"
          @blur="handleBlurInput"
        />
        <button
          type="button"
          class="ms-time-picker__icon"
          :disabled="disabled"
          @click="toggleDropdown"
        >
          <svg width="16" height="16" viewBox="0 0 16 16" fill="currentColor">
            <path
              d="M8 0a8 8 0 110 16A8 8 0 018 0zm0 1a7 7 0 100 14A7 7 0 008 1zm.5 2.5v4.793l2.854 2.853-.708.708L7.5 8.707V3.5h1z"
            />
          </svg>
        </button>
      </div>

      <!-- Dropdown time options -->
      <div v-if="showDropdown" ref="dropdownRef" class="ms-time-picker__dropdown">
        <div class="ms-time-picker__options">
          <div
            v-for="time in timeOptions"
            :key="time"
            class="ms-time-picker__option"
            :class="{ 'ms-time-picker__option--active': displayValue === time }"
            @click="selectTime(time)"
          >
            {{ time }}
          </div>
        </div>
      </div>

      <!-- Error tooltip -->
      <div v-if="error" class="ms-time-picker__error-tooltip">
        {{ error }}
      </div>
    </div>
  </div>
</template>

<style scoped>
.ms-time-picker {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.ms-time-picker__label {
  font-size: 13px;
  font-weight: 500;
  color: #1f2937;
  display: flex;
  align-items: center;
  gap: 4px;
}

.ms-time-picker__required {
  color: #ef4444;
}

.ms-time-picker__wrapper {
  position: relative;
  display: flex;
  flex-direction: column;
}

.ms-time-picker__input-wrapper {
  position: relative;
  display: flex;
  align-items: center;
}

.ms-time-picker__field {
  width: 100%;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  font-size: 13px;
  font-family: 'Inter', sans-serif;
  transition: all 0.2s;
  outline: none;
  background-color: #ffffff;
  padding-right: 36px;
}

.ms-time-picker__field--medium {
  padding: 5px 12px;
}

.ms-time-picker__field:hover:not(:disabled):not(:focus) {
  border-color: #9ca3af;
}

.ms-time-picker__field:focus,
.ms-time-picker__field--focused {
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

.ms-time-picker__field--error {
  border-color: #ef4444 !important;
}

.ms-time-picker__field--error:focus {
  border-color: #ef4444 !important;
  box-shadow: 0 0 0 3px rgba(239, 68, 68, 0.1);
}

.ms-time-picker__field--disabled {
  background-color: #f3f4f6;
  cursor: not-allowed;
  color: #9ca3af;
}

/* Clock icon button */
.ms-time-picker__icon {
  position: absolute;
  right: 8px;
  top: 50%;
  transform: translateY(-50%);
  width: 24px;
  height: 24px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: none;
  border: none;
  cursor: pointer;
  color: #6b7280;
  transition: color 0.2s;
  padding: 0;
}

.ms-time-picker__icon:hover:not(:disabled) {
  color: #374151;
}

.ms-time-picker__icon:disabled {
  cursor: not-allowed;
  opacity: 0.5;
}

/* Dropdown */
.ms-time-picker__dropdown {
  position: absolute;
  top: calc(100% + 4px);
  left: 0;
  right: 0;
  background-color: #ffffff;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  box-shadow:
    0 4px 6px -1px rgba(0, 0, 0, 0.1),
    0 2px 4px -1px rgba(0, 0, 0, 0.06);
  z-index: 1000;
  max-height: 240px;
  overflow: hidden;
}

.ms-time-picker__options {
  max-height: 240px;
  overflow-y: auto;
}

.ms-time-picker__option {
  padding: 8px 12px;
  font-size: 13px;
  font-family: 'Inter', sans-serif;
  cursor: pointer;
  transition: background-color 0.2s;
}

.ms-time-picker__option:hover {
  background-color: #f3f4f6;
}

.ms-time-picker__option--active {
  background-color: #dbeafe;
  color: #1e40af;
  font-weight: 500;
}

/* Error tooltip */
.ms-time-picker__error-tooltip {
  position: absolute;
  top: calc(100% + 8px);
  left: 0;
  background-color: #1f2937;
  color: #ffffff;
  font-size: 12px;
  padding: 8px 12px;
  border-radius: 4px;
  white-space: nowrap;
  opacity: 0;
  visibility: hidden;
  transition:
    opacity 0.2s,
    visibility 0.2s;
  z-index: 1000;
  pointer-events: none;
  box-shadow:
    0 4px 6px -1px rgba(0, 0, 0, 0.1),
    0 2px 4px -1px rgba(0, 0, 0, 0.06);
}

/* Arrow for tooltip */
.ms-time-picker__error-tooltip::before {
  content: '';
  position: absolute;
  bottom: 100%;
  left: 16px;
  border: 6px solid transparent;
  border-bottom-color: #1f2937;
}

/* Show tooltip on hover when there's an error */
.ms-time-picker__wrapper:hover .ms-time-picker__error-tooltip {
  opacity: 1;
  visibility: visible;
}

/* Scrollbar styling */
.ms-time-picker__options::-webkit-scrollbar {
  width: 6px;
}

.ms-time-picker__options::-webkit-scrollbar-track {
  background: #f3f4f6;
}

.ms-time-picker__options::-webkit-scrollbar-thumb {
  background: #d1d5db;
  border-radius: 3px;
}

.ms-time-picker__options::-webkit-scrollbar-thumb:hover {
  background: #9ca3af;
}
</style>
