<template>
  <div
    class="ms-skeleton"
    :class="[`ms-skeleton--${variant}`, { 'ms-skeleton--animated': animated }, className]"
    :style="computedStyle"
  />
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  variant: {
    type: String,
    default: 'text',
    validator: (value) => ['text', 'circle', 'rect', 'button'].includes(value),
  },
  width: {
    type: [String, Number],
    default: null,
  },
  height: {
    type: [String, Number],
    default: null,
  },
  animated: {
    type: Boolean,
    default: true,
  },
  className: {
    type: String,
    default: '',
  },
})

const computedStyle = computed(() => {
  const style = {}

  if (props.width) {
    style.width = typeof props.width === 'number' ? `${props.width}px` : props.width
  }

  if (props.height) {
    style.height = typeof props.height === 'number' ? `${props.height}px` : props.height
  }

  return style
})
</script>

<style scoped>
.ms-skeleton {
  background-color: #e0e0e0;
  border-radius: 4px;
  display: block;
}

.ms-skeleton--animated {
  background: linear-gradient(90deg, #e0e0e0 25%, #f0f0f0 50%, #e0e0e0 75%);
  background-size: 200% 100%;
  animation: skeleton-loading 1.5s ease-in-out infinite;
}

@keyframes skeleton-loading {
  0% {
    background-position: 200% 0;
  }
  100% {
    background-position: -200% 0;
  }
}

/* Variants */
.ms-skeleton--text {
  height: 16px;
  margin-bottom: 8px;
  border-radius: 4px;
}

.ms-skeleton--circle {
  border-radius: 50%;
  width: 40px;
  height: 40px;
}

.ms-skeleton--rect {
  width: 100%;
  height: 200px;
}

.ms-skeleton--button {
  height: 36px;
  width: 100px;
  border-radius: 4px;
}
</style>
