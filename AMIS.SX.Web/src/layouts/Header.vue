<template>
  <header class="app-header">
    <div class="app-header__left">
      <!-- Menu button -->
      <button class="app-header__menu-btn" title="Tất cả ứng dụng" @click="handleMenuClick">
        <i class="ms-icon ms-icon-hd-logo-menu"></i>
      </button>

      <!-- Logo -->
      <div class="app-header__logo">
        <div class="ms-image ms-image-logo-misa"></div>
        <span class="app-header__logo-text">Sản xuất</span>
      </div>

      <!-- Company selector -->
      <div class="app-header__company">
        <span class="app-header__company-name">{{ companyName }}</span>
        <i class="ms-icon ms-icon-arrow-down"></i>
      </div>
    </div>

    <div class="app-header__right">
      <!-- Actions -->
      <div class="app-header__actions">
        <button class="app-header__action" title="Xuất Excel" @click="handleExportExcel">
          <i class="ms-icon-sprite ms-icon-icon24 ms-icon-file-export"></i>
        </button>
        <button class="app-header__action" title="Tồn kho">
          <i class="ms-image ms-image-inventory"></i>
        </button>
        <button class="app-header__action">
          <i class="ms-image ms-image-user-controlpanel"></i>
        </button>
        <!-- <button class="app-header__action" title="Người dùng">
          <i class="ms-icon ms-icon-users"></i>
        </button> -->
        <button class="app-header__action" title="Thông báo">
          <i class="ms-icon ms-icon-icon24 ms-icon-bell"></i>
          <span v-if="notificationCount" class="app-header__badge">{{ notificationCount }}</span>
        </button>
        <button class="app-header__action" title="Trợ giúp">
          <i class="ms-icon ms-icon-icon24 ms-icon-help"></i>
        </button>
        <button class="app-header__action" title="Tính năng khác">
          <i class="ms-icon-qtsx ms-icon-icon24 ms-icon-hd-more-horizontal"></i>
        </button>
        <button class="app-header__action" title="Kiến thức hữu ích">
          <i class="ms-image ms-image-knowledge-trigger"></i>
        </button>
      </div>

      <!-- User info -->
      <div class="app-header__user">
        <div class="app-header__user-avatar">
          {{ userInitials }}
        </div>
      </div>
    </div>
  </header>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { storage } from '@/utils/storage'
import { useShiftExport } from '@/composables/useShiftExport'
import { useToast } from '@/composables/useToast'
import ShiftService from '@/services/modules/ShiftService'
import MSButton from '@/components/base/MSButton/MSButton.vue'

const props = defineProps({
  companyName: {
    type: String,
    default: 'Công ty cổ phần Misa 234',
  },
  notificationCount: {
    type: Number,
    default: 0,
  },
})

const emit = defineEmits(['menu-click'])

const route = useRoute()
const toast = useToast()
const { getShiftParams } = useShiftExport()

const handleMenuClick = () => {
  emit('menu-click')
}

// Handle export Excel based on current route
const handleExportExcel = async () => {
  try {
    // Check if we're on shifts page
    if (route.path.includes('/shifts') || route.name === 'ShiftList') {
      // Get current shift list params
      const params = getShiftParams()

      toast.info('Đang xuất file Excel...')

      // Call export service
      await ShiftService.exportShifts(params)

      toast.success('Xuất file Excel thành công')
    } else {
      toast.warning('Chức năng xuất Excel chỉ khả dụng tại trang Danh sách ca làm việc')
    }
  } catch (error) {
    console.error('Error exporting Excel:', error)
    toast.error(error.message || 'Có lỗi xảy ra khi xuất file Excel')
  }
}

const userInfo = computed(() => storage.get('user_info', {}))
const userInitials = computed(() => {
  const name = userInfo.value.full_name || 'CP'
  return name
    .split(' ')
    .map((word) => word[0])
    .join('')
    .toUpperCase()
    .substring(0, 2)
})
</script>

<style scoped>
.app-header {
  height: 48px;
  background: #fff;
  border-bottom: 1px solid #e0e0e0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 16px;
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 100;
}

.app-header__left {
  display: flex;
  align-items: center;
  gap: 12px;
}

.app-header__menu-btn {
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
  border: none;
  background: transparent;
  cursor: pointer;
  border-radius: 4px;
  transition: all 0.2s;
  color: #6b7280;
}

.app-header__menu-btn:hover {
  background: #f3f4f6;
  color: #1f2937;
}

.app-header__logo {
  display: flex;
  align-items: center;
  gap: 8px;
  padding-right: 32px;
}

.app-header__logo-icon {
  width: 32px;
  height: 32px;
  background: #10b981;
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
  font-weight: 700;
  border-radius: 4px;
}

.app-header__logo-text {
  font-size: 18px;
  font-weight: 600;
  color: #1f2937;
}

.app-header__company {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 12px;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.2s;
  margin-left: 12px;
}

.app-header__company:hover {
  background: #f5f5f5;
}

.app-header__company-name {
  font-size: 13px;
  color: #374151;
  max-width: 250px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-weight: 700;
}

.app-header__right {
  display: flex;
  align-items: center;
  gap: 16px;
}

.app-header__actions {
  display: flex;
  align-items: center;
  gap: 4px;
}

.app-header__action {
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
  border: none;
  background: transparent;
  cursor: pointer;
  border-radius: 4px;
  transition: all 0.2s;
  position: relative;
  color: #6b7280;
}

.app-header__action:hover {
  background: #f3f4f6;
  color: #1f2937;
}

.app-header__badge {
  position: absolute;
  top: 4px;
  right: 4px;
  background: #ef4444;
  color: #fff;
  font-size: 10px;
  font-weight: 600;
  padding: 2px 4px;
  border-radius: 8px;
  min-width: 16px;
  text-align: center;
}

.app-header__user {
  display: flex;
  align-items: center;
}

.app-header__user-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  background: #f97316;
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s;
}

.app-header__user-avatar:hover {
  transform: scale(1.05);
}
</style>
