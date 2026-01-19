<script setup>
import { computed, ref } from 'vue'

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
    default: '',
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
  rows: {
    type: Number,
    default: 4,
  },
  maxlength: {
    type: Number,
    default: null,
  },
  tabindex: {
    type: [String, Number],
    default: null,
  },
})

const emit = defineEmits(['update:modelValue', 'blur', 'focus'])

const textareaRef = ref(null)
const isFocused = ref(false)

const textareaClasses = computed(() => [
  'ms-textarea__field',
  {
    'ms-textarea__field--error': props.error,
    'ms-textarea__field--disabled': props.disabled,
    'ms-textarea__field--focused': isFocused.value,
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

const focus = () => {
  textareaRef.value?.focus()
}

defineExpose({ focus })
</script>

<template>
  <div class="ms-textarea">
    <label v-if="label" class="ms-textarea__label">
      {{ label }}
      <span v-if="required" class="ms-textarea__required">*</span>
    </label>
    <textarea
      ref="textareaRef"
      :value="modelValue"
      :placeholder="placeholder"
      :disabled="disabled"
      :readonly="readonly"
      :rows="rows"
      :maxlength="maxlength"
      :tabindex="tabindex"
      :class="textareaClasses"
      @input="handleInput"
      @focus="handleFocus"
      @blur="handleBlur"
    />
    <span v-if="error" class="ms-textarea__error">{{ error }}</span>
  </div>
</template>

<style scoped>
.ms-textarea {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.ms-textarea__label {
  font-size: 14px;
  font-weight: 500;
  color: #1f2937;
  display: flex;
  align-items: center;
  gap: 4px;
}

.ms-textarea__required {
  color: #ef4444;
}

.ms-textarea__field {
  width: 100%;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  padding: 6px 10px;
  font-size: 13px;
  transition: all 0.2s;
  outline: none;
  background-color: #ffffff;
  resize: vertical;
  height: 68px;
}

.ms-textarea__field:hover:not(:disabled) {
  border-color: #9ca3af;
}

.ms-textarea__field:focus,
.ms-textarea__field--focused {
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

.ms-textarea__field--error {
  border-color: #ef4444;
}

.ms-textarea__field--error:focus {
  box-shadow: 0 0 0 3px rgba(239, 68, 68, 0.1);
}

.ms-textarea__field--disabled {
  background-color: #f3f4f6;
  cursor: not-allowed;
  color: #9ca3af;
}

.ms-textarea__error {
  font-size: 12px;
  color: #ef4444;
}
</style>
