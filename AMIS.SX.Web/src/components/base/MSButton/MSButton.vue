<!-- 
///<summary>
/// MSButton.vue
/// MISA design system - Button component
///</summary>
///Created by PTThe (10/01/2026) -->

<script setup>
import { computed } from 'vue'

const props = defineProps({
  variant: {
    type: String,
    default: 'primary',
    validator: (value) =>
      ['primary', 'secondary', 'danger', 'noneoutline', 'outline', 'text', 'action'].includes(
        value,
      ),
  },
  size: {
    type: String,
    default: 'md',
    validator: (value) => ['sm', 'md', 'lg'].includes(value),
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  loading: {
    type: Boolean,
    default: false,
  },
  type: {
    type: String,
    default: 'button',
  },
  icon: {
    type: String,
    default: '',
  },
})

const emit = defineEmits(['click'])

const classes = computed(() => [
  'ms-button',
  `ms-button--${props.variant}`,
  `ms-button--${props.size}`,
  { 'ms-button--loading': props.loading },
])
</script>

<template>
  <button
    :class="classes"
    :disabled="disabled || loading"
    :type="type"
    @click="emit('click', $event)"
  >
    <span v-if="loading" class="ms-button__spinner"></span>
    <i v-if="icon && !loading" class="ms-icon ms-button__icon" :class="`ms-icon-${icon}`"></i>
    <slot></slot>
  </button>
</template>

<style scoped>
.ms-button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 8px 16px;
  font-size: 13px;
  font-weight: 500;
  border-radius: 4px;
  cursor: pointer;
  border: 1px solid transparent;
  transition: all 0.2s;
  font-family: 'Inter', sans-serif;
}

.ms-button__icon {
  width: 16px;
  height: 16px;
}

/* Primary button */
.ms-button--primary {
  background-color: #059669;
  color: #ffffff;
  border-color: #059669;
}

.ms-button--primary .ms-button__icon {
  background-color: #ffffff;
}

.ms-button--primary:hover:not(:disabled) {
  background-color: #047857;
  border-color: #047857;
}

.ms-button--primary:active:not(:disabled) {
  background-color: #065f46;
  border-color: #065f46;
}

/* Secondary button */
.ms-button--secondary {
  background-color: #ffffff;
  border: 1px solid #d1d5db;
}
.ms-button--secondary:hover:not(:disabled) {
  background-color: #f3f4f6;
}

.ms-button--secondary:active:not(:disabled) {
  background-color: #dcfce7;
}
/* Danger button */
.ms-button--danger {
  background-color: #ffffff;
  color: #ef4444;
  border-color: #ef4444;
}
.ms-button--danger:hover:not(:disabled) {
  background-color: #fee2e2;
  border-color: #dc2626;
}
.ms-button--danger:active:not(:disabled) {
  background-color: #b91c1c;
  border-color: #b91c1c;
}
.ms-button--danger .ms-button__icon {
  background-color: #ef4444;
}

/* None outline button */
.ms-button--noneoutline {
  color: #059669;
  border: none;
  background-color: #ffffff;
}
.ms-button--noneoutline:hover:not(:disabled) {
  text-decoration: underline;
}

/* Outline button */
.ms-button--outline {
  background-color: #ffffff;
  color: #374151;
  border-color: #d1d5db;
}

.ms-button--outline .ms-button__icon {
  background-color: #374151;
}

.ms-button--outline:hover:not(:disabled) {
  background-color: #f9fafb;
  border-color: #9ca3af;
}

.ms-button--outline:active:not(:disabled) {
  background-color: #f3f4f6;
}

/* Text button */
.ms-button--text {
  background-color: #ffffff;
}

.ms-button--text .ms-button__icon {
  background-color: #059669;
}

.ms-button--text:hover:not(:disabled) {
  background-color: #f0fdf4;
}

/* Action button */
.ms-button--action {
  color: #374151;
}
.ms-button--action {
  background-color: #ffffff;
}
.ms-button--action .ms-button__icon:hover {
  background-color: #059669;
}
.ms-button--action:active:not(:disabled) .ms-button__icon {
  background-color: #134cbebc;
}

/* Sizes */
.ms-button--sm {
  padding: 6px 12px;
  font-size: 12px;
}

.ms-button--md {
  padding: 8px 16px;
  font-size: 13px;
}

.ms-button--md .ms-button__icon {
  width: 16px;
  height: 16px;
}

.ms-button--lg {
  padding: 10px 20px;
  font-size: 14px;
}

.ms-button--lg .ms-button__icon {
  width: 18px;
  height: 18px;
}

/* Disabled state */
.ms-button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

/* Loading state */
.ms-button--loading {
  position: relative;
  color: transparent;
}

.ms-button__spinner {
  position: absolute;
  width: 16px;
  height: 16px;
  border: 2px solid currentColor;
  border-top-color: transparent;
  border-radius: 50%;
  animation: spin 0.6s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}
</style>
