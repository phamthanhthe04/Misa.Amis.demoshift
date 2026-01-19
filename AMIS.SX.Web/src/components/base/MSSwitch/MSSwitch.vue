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
  size: {
    type: String,
    default: 'medium',
    validator: (value) => ['small', 'medium', 'large'].includes(value),
  },
})

const emit = defineEmits(['update:modelValue', 'change'])

const switchClasses = computed(() => [
  'ms-switch__toggle',
  `ms-switch__toggle--${props.size}`,
  {
    'ms-switch__toggle--checked': props.modelValue,
    'ms-switch__toggle--disabled': props.disabled,
  },
])

const handleChange = () => {
  if (!props.disabled) {
    const newValue = !props.modelValue
    emit('update:modelValue', newValue)
    emit('change', newValue)
  }
}
</script>

<template>
  <div class="ms-switch">
    <label class="ms-switch__label">
      <span v-if="label" class="ms-switch__text">{{ label }}</span>
      <button
        type="button"
        role="switch"
        :aria-checked="modelValue"
        :disabled="disabled"
        :class="switchClasses"
        @click="handleChange"
      >
        <span class="ms-switch__thumb" />
      </button>
    </label>
  </div>
</template>

<style scoped>
.ms-switch {
  display: inline-flex;
}

.ms-switch__label {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  user-select: none;
}

.ms-switch__text {
  font-size: 14px;
  color: #1f2937;
}

.ms-switch__toggle {
  position: relative;
  border: none;
  border-radius: 9999px;
  background-color: #d1d5db;
  transition: all 0.2s;
  cursor: pointer;
  padding: 0;
}

.ms-switch__toggle--small {
  width: 36px;
  height: 20px;
}

.ms-switch__toggle--medium {
  width: 44px;
  height: 24px;
}

.ms-switch__toggle--large {
  width: 52px;
  height: 28px;
}

.ms-switch__toggle:hover:not(:disabled) {
  background-color: #9ca3af;
}

.ms-switch__toggle--checked {
  background-color: #3b82f6;
}

.ms-switch__toggle--checked:hover:not(:disabled) {
  background-color: #2563eb;
}

.ms-switch__toggle--disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.ms-switch__thumb {
  position: absolute;
  top: 2px;
  left: 2px;
  background-color: #ffffff;
  border-radius: 9999px;
  transition: transform 0.2s;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
}

.ms-switch__toggle--small .ms-switch__thumb {
  width: 16px;
  height: 16px;
}

.ms-switch__toggle--medium .ms-switch__thumb {
  width: 20px;
  height: 20px;
}

.ms-switch__toggle--large .ms-switch__thumb {
  width: 24px;
  height: 24px;
}

.ms-switch__toggle--checked.ms-switch__toggle--small .ms-switch__thumb {
  transform: translateX(16px);
}

.ms-switch__toggle--checked.ms-switch__toggle--medium .ms-switch__thumb {
  transform: translateX(20px);
}

.ms-switch__toggle--checked.ms-switch__toggle--large .ms-switch__thumb {
  transform: translateX(24px);
}
</style>
