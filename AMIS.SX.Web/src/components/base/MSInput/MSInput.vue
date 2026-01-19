<!---
///<summary>
/// MSInput.vue
/// MISA design system - Input component
///</summary>
///Created by PTThe (10/01/2026)
--->

<script setup>
import { computed, ref } from 'vue'

const props = defineProps({
  modelValue: {
    type: [String, Number],
    default: '',
  },
  label: {
    type: String,
    default: '',
  },
  placeholder: {
    type: String,
    default: '',
  },
  type: {
    type: String,
    default: 'text',
    validator: (value) => ['text', 'number', 'email', 'password', 'tel'].includes(value),
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  readonly: {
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
  maxlength: {
    type: Number,
    default: null,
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

const emit = defineEmits(['update:modelValue', 'blur', 'focus', 'enter'])

const inputRef = ref(null)
const isFocused = ref(false)

const inputClasses = computed(() => [
  'ms-input__field',
  `ms-input__field--${props.size}`,
  {
    'ms-input__field--error': props.error,
    'ms-input__field--disabled': props.disabled,
    'ms-input__field--focused': isFocused.value,
  },
])

const handleInput = (event) => {
  emit('update:modelValue', event.target.value)
}

const handleFocus = (event) => {
  isFocused.value = true
  emit('focus', event)
}

const handleBlur = (event) => {
  isFocused.value = false
  emit('blur', event)
}

const handleKeydown = (event) => {
  if (event.key === 'Enter') {
    emit('enter', event)
  }
}

const focus = () => {
  inputRef.value?.focus()
}

defineExpose({ focus })
</script>

<template>
  <div class="ms-input">
    <label v-if="label" class="ms-input__label">
      {{ label }}
      <span v-if="required" class="ms-input__required">*</span>
    </label>
    <div class="ms-input__wrapper">
      <input
        ref="inputRef"
        :value="modelValue"
        :type="type"
        :placeholder="placeholder"
        :disabled="disabled"
        :readonly="readonly"
        :maxlength="maxlength"
        :tabindex="tabindex"
        :class="inputClasses"
        @input="handleInput"
        @focus="handleFocus"
        @blur="handleBlur"
        @keydown="handleKeydown"
      />
      <div v-if="error" class="ms-input__error-tooltip">
        {{ error }}
      </div>
    </div>
  </div>
</template>

<style scoped>
.ms-input {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.ms-input__label {
  font-size: 13px;
  font-weight: 500;
  color: #1f2937;
  display: flex;
  align-items: center;
  gap: 4px;
}

.ms-input__required {
  color: #ef4444;
}

.ms-input__wrapper {
  position: relative;
  display: flex;
  flex-direction: column;
}

.ms-input__field {
  width: 100%;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  font-size: 13px;
  font-family: 'Inter', sans-serif;
  transition: all 0.2s;
  outline: none;
  background-color: #ffffff;
}

.ms-input__field--small {
  padding: 6px 12px;
  height: 32px;
}

.ms-input__field--medium {
  padding: 5px 12px;
}

.ms-input__field--large {
  padding: 10px 12px;
  height: 40px;
}

.ms-input__field:hover:not(:disabled):not(:focus) {
  border-color: #9ca3af;
}

.ms-input__field:focus,
.ms-input__field--focused {
  border-color: #009b71;
}

.ms-input__field--error {
  border-color: #ef4444 !important;
}

.ms-input__field--error:focus {
  border-color: #ef4444 !important;
  box-shadow: 0 0 0 3px rgba(239, 68, 68, 0.1);
}

.ms-input__field--disabled {
  background-color: #f3f4f6;
  cursor: not-allowed;
  color: #9ca3af;
}

/* Error tooltip */
.ms-input__error-tooltip {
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
.ms-input__error-tooltip::before {
  content: '';
  position: absolute;
  bottom: 100%;
  left: 16px;
  border: 6px solid transparent;
  border-bottom-color: #1f2937;
}

/* Show tooltip on hover when there's an error */
.ms-input__wrapper:hover .ms-input__error-tooltip {
  opacity: 1;
  visibility: visible;
}
</style>
