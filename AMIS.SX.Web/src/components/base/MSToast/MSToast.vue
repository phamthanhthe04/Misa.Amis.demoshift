<script setup>
import { ref, onMounted, getCurrentInstance } from 'vue'
import { useToast } from '@/composables/useToast'

const props = defineProps({
  message: {
    type: String,
    default: '',
  },
  type: {
    type: String,
    default: 'info',
    validator: (value) => ['success', 'error', 'warning', 'info'].includes(value),
  },
  duration: {
    type: Number,
    default: 3000,
  },
  position: {
    type: String,
    default: 'top-right',
    validator: (value) =>
      [
        'top-left',
        'top-center',
        'top-right',
        'bottom-left',
        'bottom-center',
        'bottom-right',
      ].includes(value),
  },
})

const toasts = ref([])

const show = (message, type = 'info', duration = 3000) => {
  const id = Date.now()
  const toast = { id, message, type, duration }
  toasts.value.push(toast)

  if (duration > 0) {
    setTimeout(() => {
      remove(id)
    }, duration)
  }

  return id
}

const remove = (id) => {
  const index = toasts.value.findIndex((t) => t.id === id)
  if (index > -1) {
    toasts.value.splice(index, 1)
  }
}

const success = (message, duration) => show(message, 'success', duration)
const error = (message, duration) => show(message, 'error', duration)
const warning = (message, duration) => show(message, 'warning', duration)
const info = (message, duration) => show(message, 'info', duration)

// Register this instance with useToast
onMounted(() => {
  const { setInstance } = useToast()
  const instance = getCurrentInstance()
  if (instance) {
    setInstance({
      show,
      success,
      error,
      warning,
      info,
      remove,
    })
  }
})

defineExpose({
  show,
  success,
  error,
  warning,
  info,
  remove,
})
</script>

<template>
  <Teleport to="body">
    <div class="ms-toast-container">
      <TransitionGroup name="toast">
        <div
          v-for="toast in toasts"
          :key="toast.id"
          :class="['ms-toast', `ms-toast--${toast.type}`]"
        >
          <div class="ms-toast__icon">
            <span v-if="toast.type === 'success'">✓</span>
            <span v-else-if="toast.type === 'error'">✕</span>
            <span v-else-if="toast.type === 'warning'">⚠</span>
            <span v-else>ℹ</span>
          </div>
          <div class="ms-toast__message">{{ toast.message }}</div>
          <button class="ms-toast__close" @click="remove(toast.id)">×</button>
        </div>
      </TransitionGroup>
    </div>
  </Teleport>
</template>

<style scoped>
.ms-toast-container {
  position: fixed;
  top: 80px;
  left: 50%;
  transform: translateX(-50%);
  z-index: 9999;
  display: flex;
  flex-direction: column;
  gap: 12px;
  pointer-events: none;
  max-width: 90vw;
}

.ms-toast {
  display: flex;
  align-items: center;
  gap: 12px;
  min-width: 400px;
  max-width: 500px;
  padding: 12px 16px;
  background: #ffffff;
  border-radius: 4px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
  pointer-events: all;
  border: 1px solid #e5e7eb;
}

.ms-toast--success {
  border-left: 4px solid #10b981;
}

.ms-toast--error {
  border-left: 4px solid #ef4444;
}

.ms-toast--warning {
  border-left: 4px solid #f59e0b;
}

.ms-toast--info {
  border-left: 4px solid #3b82f6;
}

.ms-toast__icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 20px;
  height: 20px;
  border-radius: 50%;
  flex-shrink: 0;
  font-weight: bold;
  font-size: 14px;
  color: #ffffff;
}

.ms-toast--success .ms-toast__icon {
  background: #10b981;
}

.ms-toast--error .ms-toast__icon {
  background: #ef4444;
}

.ms-toast--warning .ms-toast__icon {
  background: #f59e0b;
}

.ms-toast--info .ms-toast__icon {
  background: #3b82f6;
}

.ms-toast__message {
  flex: 1;
  font-size: 13px;
  color: #374151;
  line-height: 1.5;
  font-weight: 400;
}

.ms-toast__close {
  background: none;
  border: none;
  font-size: 22px;
  color: #9ca3af;
  cursor: pointer;
  padding: 0;
  width: 24px;
  height: 24px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 4px;
  transition: all 0.2s;
  flex-shrink: 0;
}

.ms-toast__close:hover {
  background: #f3f4f6;
  color: #1f2937;
}

/* Transitions */
.toast-enter-active,
.toast-leave-active {
  transition: all 0.3s ease;
}

.toast-enter-from {
  opacity: 0;
  transform: scale(0.9) translateY(-20px);
}

.toast-leave-to {
  opacity: 0;
  transform: scale(0.9) translateY(20px);
}

/* Responsive */
@media (max-width: 768px) {
  .ms-toast {
    min-width: 300px;
    max-width: 400px;
  }
}
</style>
