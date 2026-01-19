<script setup>
import { ref, watch } from 'vue'
import MSButton from '@/components/base/MSButton/MSButton.vue'
const props = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
  title: {
    type: String,
    default: 'Cảnh báo!',
  },
  message: {
    type: String,
    required: true,
  },
  type: {
    type: String,
    default: 'warning',
    validator: (value) => ['success', 'error', 'warning', 'info'].includes(value),
  },
})

const emit = defineEmits(['close', 'confirm'])

const isVisible = ref(props.show)

watch(
  () => props.show,
  (newVal) => {
    isVisible.value = newVal
  },
)

const handleClose = () => {
  isVisible.value = false
  emit('close')
}

const handleConfirm = () => {
  emit('confirm')
  handleClose()
}

const getIconClass = () => {
  switch (props.type) {
    case 'success':
      return 'ms-icon ms-icon-success'
    case 'error':
      return 'ms-icon ms-icon-error'
    case 'warning':
      return 'ms-icon-qtsx ms-icon-icon24 ms-icon-warning'
    case 'info':
      return 'ms-icon ms-icon-info'
    default:
      return 'ms-icon ms-icon-warning'
  }
}
</script>

<template>
  <Teleport to="body">
    <Transition name="alert-fade">
      <div v-if="isVisible" class="ms-alert-overlay" @click="handleClose">
        <div class="ms-alert" @click.stop>
          <!-- Header -->
          <div class="ms-alert__header">
            <div class="ms-alert__header-left">
              <div :class="['ms-alert__icon-wrapper', `ms-alert__icon-wrapper--${type}`]">
                <i :class="getIconClass()"></i>
              </div>
              <h3 class="ms-alert__title">{{ title }}</h3>
            </div>
            <button class="ms-alert__close" @click="handleClose" title="Đóng">
              <i class="ms-icon ms-icon-close"></i>
            </button>
          </div>

          <!-- Body -->
          <div class="ms-alert__body">
            <p class="ms-alert__message">{{ message }}</p>
          </div>

          <!-- Footer -->
          <div class="ms-alert__footer">
            <MSButton variant="primary" size="ms" @click="handleConfirm">Đóng</MSButton>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.ms-alert-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 9999;
  padding: 20px;
}

.ms-alert {
  width: 432px;
  background: #ffffff;
  border-radius: 4px;
  display: flex;
  flex-direction: column;
  padding: 20px;
  row-gap: 16px;
}

.ms-alert__header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.ms-alert__header-left {
  display: flex;
  align-items: center;
  gap: 12px;
}

.ms-alert__icon-wrapper {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
  border-radius: 50%;
  flex-shrink: 0;
  background-color: #ffffff;
}

.ms-alert__icon-wrapper i {
  color: #ffffff;
  font-size: 14px;
}

.ms-alert__title {
  font-size: 20px;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
}

.ms-alert__close {
  background: none;
  border: none;
  color: #9ca3af;
  cursor: pointer;
  padding: 4px;
  width: 24px;
  height: 24px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 4px;
  transition: all 0.2s;
}

.ms-alert__close i {
  font-size: 16px;
}

.ms-alert__close:hover {
  background: #f3f4f6;
  color: #374151;
}

.ms-alert__body {
  display: flex;
  align-items: start;
}

.ms-alert__message {
  font-size: 13px;
  color: #374151;
  line-height: 20px;
  margin: 0;
  text-align: center;
  font-weight: 400;
}

.ms-alert__footer {
  display: flex;
  justify-content: flex-end;
}

.ms-alert__btn {
  padding: 8px 24px;
  font-size: 13px;
  font-weight: 500;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.2s;
  outline: none;
}

.ms-alert__btn--primary {
  background-color: #059669;
  color: #ffffff;
}

.ms-alert__btn--primary:hover {
  background-color: #047857;
}

.ms-alert__btn--primary:focus-visible {
  box-shadow: 0 0 0 3px rgba(5, 150, 105, 0.2);
}

/* Transitions */
.alert-fade-enter-active,
.alert-fade-leave-active {
  transition: opacity 0.2s;
}

.alert-fade-enter-from,
.alert-fade-leave-to {
  opacity: 0;
}

.alert-fade-enter-active .ms-alert,
.alert-fade-leave-active .ms-alert {
  transition: transform 0.2s;
}

.alert-fade-enter-from .ms-alert,
.alert-fade-leave-to .ms-alert {
  transform: scale(0.95);
}
</style>
