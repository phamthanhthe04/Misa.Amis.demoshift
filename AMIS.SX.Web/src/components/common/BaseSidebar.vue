<template>
  <aside class="base-sidebar" :class="{ 'base-sidebar--collapsed': collapsed }">
    <!-- Collapse toggle (optional) -->
    <button v-if="showToggle" class="base-sidebar__toggle" @click="toggleCollapse">
      <i class="ms-icon" :class="collapsed ? 'ms-icon-menu' : 'ms-icon-close'"></i>
    </button>

    <!-- Menu items -->
    <nav class="base-sidebar__nav">
      <slot name="menu" :collapsed="collapsed"></slot>
    </nav>

    <!-- Footer -->
    <div v-if="$slots.footer" class="base-sidebar__footer">
      <slot name="footer" :collapsed="collapsed"></slot>
    </div>
  </aside>
</template>

<script setup>
import { ref } from 'vue'

const props = defineProps({
  /** Hiển thị nút toggle thu gọn */
  showToggle: {
    type: Boolean,
    default: false,
  },
  /** Chiều rộng sidebar khi mở (px) */
  width: {
    type: Number,
    default: 208,
  },
  /** Chiều rộng sidebar khi thu gọn (px) */
  collapsedWidth: {
    type: Number,
    default: 48,
  },
  /** Màu nền */
  bgColor: {
    type: String,
    default: '#1f2937',
  },
  /** Vị trí top (px) */
  top: {
    type: Number,
    default: 48,
  },
})

const collapsed = ref(false)

const toggleCollapse = () => {
  collapsed.value = !collapsed.value
}

defineExpose({
  collapsed,
  toggleCollapse,
})
</script>

<style scoped>
.base-sidebar {
  width: v-bind('props.width + "px"');
  background: v-bind('props.bgColor');
  color: #fff;
  display: flex;
  flex-direction: column;
  position: fixed;
  top: v-bind('props.top + "px"');
  left: 0;
  bottom: 0;
  z-index: 90;
  transition: width 0.3s ease;
}

.base-sidebar--collapsed {
  width: v-bind('props.collapsedWidth + "px"');
}

.base-sidebar__toggle {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 100%;
  height: 48px;
  border: none;
  background: transparent;
  color: #fff;
  cursor: pointer;
  transition: all 0.2s;
}

.base-sidebar__toggle:hover {
  background: rgba(255, 255, 255, 0.1);
}

.base-sidebar__nav {
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  padding: 8px 0;
}

.base-sidebar__nav::-webkit-scrollbar {
  width: 4px;
}

.base-sidebar__nav::-webkit-scrollbar-track {
  background: rgba(255, 255, 255, 0.05);
}

.base-sidebar__nav::-webkit-scrollbar-thumb {
  background: rgba(255, 255, 255, 0.2);
  border-radius: 2px;
}

.base-sidebar__footer {
  padding: 8px;
  border-top: 1px solid rgba(255, 255, 255, 0.1);
}
</style>
