<!---
///<summary>
/// MSCheckbox.vue
/// MISA design system - Checkbox component
///</summary>
///Created by PTThe (10/01/2026)
--->

<script setup>
import { computed } from 'vue'

const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false,
  },
  label: {
    type: String,
    default: '',
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  error: {
    type: String,
    default: '',
  },
})

const emit = defineEmits(['update:modelValue', 'change'])

const checkboxClasses = computed(() => [
  'ms-checkbox__input',
  {
    'ms-checkbox__input--error': props.error,
    'ms-checkbox__input--disabled': props.disabled,
  },
])

const handleChange = (event) => {
  const value = event.target.checked
  emit('update:modelValue', value)
  emit('change', value)
}
</script>

<template>
  <div class="ms-checkbox">
    <label class="ms-checkbox__label">
      <input
        type="checkbox"
        :checked="modelValue"
        :disabled="disabled"
        :class="checkboxClasses"
        @change="handleChange"
      />
      <span class="ms-checkbox__text">{{ label }}</span>
    </label>
    <span v-if="error" class="ms-checkbox__error">{{ error }}</span>
  </div>
</template>

<style scoped>
.ms-checkbox {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.ms-checkbox__label {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  user-select: none;
}

.ms-checkbox__input {
  width: 18px;
  height: 18px;
  cursor: pointer;
  border-radius: 4px;
  accent-color: #3b82f6;
}

.ms-checkbox__input--disabled {
  cursor: not-allowed;
  opacity: 0.5;
}

.ms-checkbox__text {
  font-size: 14px;
  color: #1f2937;
}

.ms-checkbox__error {
  font-size: 12px;
  color: #ef4444;
  margin-left: 26px;
}
</style>
