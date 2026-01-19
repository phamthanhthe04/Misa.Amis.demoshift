<script setup>
import { computed, ref } from 'vue'

const props = defineProps({
  modelValue: {
    type: [String, Number, Boolean, Object],
    default: null,
  },
  options: {
    type: Array,
    required: true,
    default: () => [],
  },
  label: {
    type: String,
    default: '',
  },
  placeholder: {
    type: String,
    default: 'Chọn...',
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
  valueKey: {
    type: String,
    default: 'value',
  },
  labelKey: {
    type: String,
    default: 'label',
  },
  size: {
    type: String,
    default: 'medium',
    validator: (value) => ['small', 'medium', 'large'].includes(value),
  },
})

const emit = defineEmits(['update:modelValue', 'change'])

const selectClasses = computed(() => [
  'ms-select__field',
  `ms-select__field--${props.size}`,
  {
    'ms-select__field--error': props.error,
    'ms-select__field--disabled': props.disabled,
  },
])

const handleChange = (event) => {
  let value = event.target.value

  // Convert to appropriate type
  const selectedOption = props.options.find((opt) => String(opt[props.valueKey]) === value)
  if (selectedOption) {
    value = selectedOption[props.valueKey]
  }

  emit('update:modelValue', value)
  emit('change', value)
}
</script>

<template>
  <div class="ms-select">
    <label v-if="label" class="ms-select__label">
      {{ label }}
      <span v-if="required" class="ms-select__required">*</span>
    </label>
    <select :value="modelValue" :disabled="disabled" :class="selectClasses" @change="handleChange">
      <option value="" disabled>{{ placeholder }}</option>
      <option v-for="option in options" :key="option[valueKey]" :value="option[valueKey]">
        {{ option[labelKey] }}
      </option>
    </select>
    <span v-if="error" class="ms-select__error">{{ error }}</span>
  </div>
</template>

<style scoped>
.ms-select {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.ms-select__label {
  font-size: 14px;
  font-weight: 500;
  color: #1f2937;
  display: flex;
  align-items: center;
  gap: 4px;
}

.ms-select__required {
  color: #ef4444;
}

.ms-select__field {
  width: 100%;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  font-size: 14px;
  transition: all 0.2s;
  outline: none;
  background-color: #ffffff;
  cursor: pointer;
}

.ms-select__field--small {
  padding: 6px 32px 6px 12px;
  height: 32px;
}

.ms-select__field--medium {
  padding: 8px 32px 8px 12px;
  height: 36px;
}

.ms-select__field--large {
  padding: 10px 32px 10px 12px;
  height: 40px;
}

.ms-select__field:hover:not(:disabled) {
  border-color: #9ca3af;
}

.ms-select__field:focus {
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);
}

.ms-select__field--error {
  border-color: #ef4444;
}

.ms-select__field--error:focus {
  box-shadow: 0 0 0 3px rgba(239, 68, 68, 0.1);
}

.ms-select__field--disabled {
  background-color: #f3f4f6;
  cursor: not-allowed;
  color: #9ca3af;
}

.ms-select__error {
  font-size: 12px;
  color: #ef4444;
}
</style>
