<!---
///<summary>
/// MSModal.vue
/// MISA design system - Modal component
///</summary>
///Created by PTThe (11/01/2026)
--->

<script setup>
import { watch, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
  title: {
    type: String,
    default: '',
  },
  size: {
    type: String,
    default: 'medium',
    validator: (value) => ['small', 'medium', 'large', 'xlarge'].includes(value),
  },
  width: {
    type: String,
    default: '',
  },
  closeOnOverlay: {
    type: Boolean,
    default: true,
  },
  showClose: {
    type: Boolean,
    default: true,
  },
  showFooter: {
    type: Boolean,
    default: true,
  },
})

const emit = defineEmits(['close', 'confirm', 'cancel'])

const handleOverlayClick = () => {
  if (props.closeOnOverlay) {
    emit('close')
  }
}

const handleClose = () => {
  emit('close')
}

const handleConfirm = () => {
  emit('confirm')
}

const handleCancel = () => {
  emit('cancel')
  emit('close')
}

// Handle ESC key
const handleEscape = (e) => {
  if (e.key === 'Escape' && props.show) {
    handleClose()
  }
}

// Lock body scroll when modal is open
watch(
  () => props.show,
  (newVal) => {
    if (newVal) {
      document.body.style.overflow = 'hidden'
    } else {
      document.body.style.overflow = ''
    }
  },
)

onMounted(() => {
  document.addEventListener('keydown', handleEscape)
})

onBeforeUnmount(() => {
  document.removeEventListener('keydown', handleEscape)
  document.body.style.overflow = ''
})
</script>

<template>
  <Teleport to="body">
    <Transition name="modal-fade">
      <div v-if="show" class="ms-modal" @click="handleOverlayClick">
        <div
          :class="['ms-modal__container', `ms-modal__container--${size}`]"
          :style="width ? { maxWidth: width } : {}"
          @click.stop
        >
          <!-- Header -->
          <div class="ms-modal__header">
            <slot name="header">
              <h3 class="ms-modal__title">{{ title }}</h3>
            </slot>
            <button
              v-if="showClose"
              class="ms-modal__close"
              title="Đóng (ESC)"
              @click="handleClose"
            >
              <span>×</span>
            </button>
          </div>

          <!-- Body -->
          <div class="ms-modal__body">
            <slot></slot>
          </div>

          <!-- Footer -->
          <div v-if="showFooter" class="ms-modal__footer">
            <slot name="footer">
              <button class="ms-modal__btn ms-modal__btn--cancel" @click="handleCancel">Hủy</button>
              <button class="ms-modal__btn ms-modal__btn--confirm" @click="handleConfirm">
                Lưu
              </button>
            </slot>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.ms-modal {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  padding: 20px;
}

.ms-modal__container {
  background: #ffffff;
  border-radius: 4px;
  box-shadow:
    0 20px 25px -5px rgba(0, 0, 0, 0.1),
    0 10px 10px -5px rgba(0, 0, 0, 0.04);
  display: flex;
  flex-direction: column;
  max-height: 90vh;
  width: 100%;
}

.ms-modal__container--small {
  max-width: 400px;
}

.ms-modal__container--medium {
  max-width: 600px;
}

.ms-modal__container--large {
  max-width: 900px;
}

.ms-modal__container--xlarge {
  max-width: 1200px;
}

.ms-modal__header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 16px 20px;
}

.ms-modal__title {
  margin: 0;
  font-size: 24px;
  font-weight: 600;
  color: #1f2937;
}

.ms-modal__close {
  background: none;
  border: none;
  font-size: 32px;
  line-height: 1;
  color: #6b7280;
  cursor: pointer;
  padding: 0;
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 4px;
  transition: all 0.2s;
}

.ms-modal__close:hover {
  background-color: #f3f4f6;
  color: #1f2937;
}

.ms-modal__body {
  padding: 20px;
  overflow-y: auto;
  flex: 1;
}

.ms-modal__footer {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 12px;
  padding: 16px 24px;
  border-top: 1px solid #e5e7eb;
}

.ms-modal__btn {
  padding: 8px 16px;
  border-radius: 4px;
  font-size: 14px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
  border: 1px solid transparent;
}

.ms-modal__btn--cancel {
  background: #ffffff;
  border-color: #d1d5db;
  color: #374151;
}

.ms-modal__btn--cancel:hover {
  background: #f9fafb;
  border-color: #9ca3af;
}

.ms-modal__btn--confirm {
  background: #3b82f6;
  color: #ffffff;
}

.ms-modal__btn--confirm:hover {
  background: #2563eb;
}

/* Transitions */
.modal-fade-enter-active,
.modal-fade-leave-active {
  transition: opacity 0.2s;
}

.modal-fade-enter-from,
.modal-fade-leave-to {
  opacity: 0;
}

.modal-fade-enter-active .ms-modal__container,
.modal-fade-leave-active .ms-modal__container {
  transition: transform 0.2s;
}

.modal-fade-enter-from .ms-modal__container,
.modal-fade-leave-to .ms-modal__container {
  transform: scale(0.95);
}
</style>
