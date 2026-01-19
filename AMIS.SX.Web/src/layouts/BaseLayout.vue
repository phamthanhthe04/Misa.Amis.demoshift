<template>
  <div class="base-layout">
    <Header :company-name="companyName" :notification-count="notificationCount" />

    <div class="base-layout__body">
      <Sidebar />

      <main class="base-layout__content">
        <router-view v-slot="{ Component }">
          <transition name="fade" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </main>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import Header from './Header.vue'
import Sidebar from './Sidebar.vue'

const companyName = ref('Công ty cổ phần Misa 234')
const notificationCount = ref(0)
</script>

<style scoped>
.base-layout {
  width: 100%;
  height: 100vh;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.base-layout__body {
  flex: 1;
  display: flex;
  margin-top: 48px;
  overflow: hidden;
}

.base-layout__content {
  flex: 1;
  overflow-y: auto;
  background: #e5e7eb;
  padding: 16px 20px 20px;
  display: flex;
  flex-direction: column;
}

/* Fade transition */
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.2s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
