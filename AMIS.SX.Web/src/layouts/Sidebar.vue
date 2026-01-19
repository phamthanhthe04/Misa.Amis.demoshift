<template>
  <aside class="app-sidebar" :class="{ 'app-sidebar--collapsed': collapsed }">
    <!-- Collapse toggle -->
    <button class="app-sidebar__toggle" @click="toggleCollapse">
      <i class="ms-icon" :class="collapsed ? 'ms-icon-menu' : 'ms-icon-close'"></i>
    </button>

    <!-- Menu items -->
    <nav class="app-sidebar__nav">
      <SidebarItem
        v-for="item in menuItems"
        :key="item.key"
        :item="item"
        :collapsed="collapsed"
        @navigate="handleNavigate"
        @close-others="handleCloseOthers"
      />
    </nav>

    <!-- Footer -->
    <div class="app-sidebar__footer">
      <button
        class="app-sidebar__footer-item"
        @click="toggleCollapse"
        :title="collapsed ? 'Mở rộng' : 'Thu gọn'"
      >
        <i
          class="ms-icon ms-icon-icon20"
          :class="collapsed ? 'ms-icon-folder-open' : 'ms-icon-folder'"
        ></i>
        <span v-if="!collapsed">Thu gọn</span>
      </button>
    </div>
  </aside>
</template>

<script setup>
import { ref, provide } from 'vue'
import { useRouter } from 'vue-router'
import SidebarItem from './SidebarItem.vue'

const router = useRouter()
const collapsed = ref(false)
const openedMenuKey = ref(null)

// Provide opened menu key to all child components
provide('openedMenuKey', openedMenuKey)
// Provide collapsed state to parent layout
provide('sidebarCollapsed', collapsed)

const menuItems = ref([
  {
    key: 'overview',
    label: 'Tổng quan',
    icon: 'ms-icon-home',
    path: '/overview',
    disabled: true,
  },
  {
    key: 'orders',
    label: 'Đơn đặt hàng',
    icon: 'ms-icon-cart',
    path: '/orders',
    disabled: true,
  },
  {
    key: 'production',
    label: 'Kế hoạch sản xuất',
    icon: 'ms-icon-calendar',
    children: [
      {
        key: 'production-plan',
        label: 'Kế hoạch tổng thể',
        path: '/production/plan',
        disabled: true,
      },
      {
        key: 'production-detail',
        label: 'Kế hoạch chi tiết',
        path: '/production/detail',
        disabled: true,
      },
      {
        key: 'production-material',
        label: 'Yêu cầu mua NVL',
        path: '/production/material',
        disabled: true,
      },
    ],
  },
  {
    key: 'schedule',
    label: 'Điều phối và thực thi',
    icon: 'ms-icon-tasks',
    children: [
      {
        key: 'schedule-plan',
        label: 'Lệnh sản xuất',
        path: '/schedule/plan',
        disabled: true,
      },
      {
        key: 'schedule-assign',
        label: 'Yêu cầu xuất vật tư',
        path: '/schedule/assign',
        disabled: true,
      },
      {
        key: 'schedule-progress',
        label: 'Thông kê sản xuất',
        path: '/schedule/progress',
        disabled: true,
      },
    ],
  },
  {
    key: 'quality',
    label: 'Kiểm tra chất lượng',
    icon: 'ms-icon-check',
    children: [
      {
        key: 'quality-criteria',
        label: 'Yêu cầu kiểm tra',
        path: '/quality/criteria',
        disabled: true,
      },
      {
        key: 'quality-inspection',
        label: 'Phiếu kiểm tra',
        path: '/quality/inspection',
        disabled: true,
      },
      {
        key: 'quality-report',
        label: 'Nhóm lỗi kiểm tra chất lượng',
        path: '/quality/report',
        disabled: true,
      },
      {
        key: 'quality-defect',
        label: 'Lỗi kiểm tra chất lượng',
        path: '/quality/defect',
        disabled: true,
      },
    ],
  },
  {
    key: 'warehouse',
    label: 'Kho vật tư',
    icon: 'ms-icon-warehouse',
    children: [
      {
        key: 'warehouse-supply-request',
        label: 'Đề nghị kho cấp vật tư',
        path: '/warehouse/supply-request',
        disabled: true,
      },
      {
        key: 'warehouse-import',
        label: 'Nhập kho',
        path: '/warehouse/import',
        disabled: true,
      },
      {
        key: 'warehouse-export',
        label: 'Xuất kho',
        path: '/warehouse/export',
        disabled: true,
      },
      {
        key: 'warehouse-transfer',
        label: 'Điều chuyển',
        path: '/warehouse/transfer',
        disabled: true,
      },
      {
        key: 'warehouse-inventory',
        label: 'Tồn kho đầu kỳ',
        path: '/warehouse/inventory',
        disabled: true,
      },
    ],
  },
  {
    key: 'assign',
    label: 'Giao việc',
    icon: 'ms-icon-user-check',
    children: [
      {
        key: 'assign-work-order',
        label: 'Phiếu giao việc công đoạn',
        path: '/assign/work-order',
        disabled: true,
      },
      {
        key: 'assign-work-form',
        label: 'Tình hình giao việc',
        path: '/assign/work-form',
        disabled: true,
      },
    ],
  },
  {
    key: 'cost-plan',
    label: 'Giá thành kế hoạch',
    icon: 'ms-icon-cost-plan',
    iconClass: 'ms-icon-sprite-a12aaf44', // Custom icon class cho menu này
    children: [
      {
        key: 'cost-plan-material',
        label: 'GT định mức sản phẩm',
        path: '/cost-plan/material',
        title: 'Giá thành định mức sản phẩm',
        disabled: true,
      },
      {
        key: 'cost-plan-production',
        label: 'GTKH theo đơn đặt hàng',
        path: '/cost-plan/production',
        title: 'Giá thành kế hoạch theo đơn đặt hàng',
        disabled: true,
      },
    ],
  },
  {
    key: 'export',
    label: 'Truy xuất nguồn gốc',
    icon: 'ms-icon-search',
    path: '/export',
    disabled: true,
  },
  {
    key: 'report',
    label: 'Báo cáo',
    icon: 'ms-icon-chart',
    path: '/report',
    disabled: true,
    hasDivider: true, // Thêm đường kẻ trên dưới
  },
  {
    key: 'products',
    label: 'Sản phẩm, NVL',
    icon: 'ms-icon-package',
    children: [
      {
        key: 'products-list',
        label: 'Sản phẩm',
        path: '/products/list',
        disabled: true,
      },
      {
        key: 'materials-list',
        label: 'Nguyên vật liệu',
        path: '/products/materials',
        disabled: true,
      },
    ],
  },
  {
    key: 'production-process',
    label: 'Quy trình sản xuất',
    icon: 'ms-icon-flow',
    children: [
      {
        key: 'production-process-list',
        label: 'Quy trình sản xuất',
        path: '/production-process/list',
        disabled: true,
      },
    ],
  },
  {
    key: 'employee',
    label: 'Năng lực sản xuất',
    icon: 'ms-icon-users',
    disabled: true,
    children: [
      {
        key: 'employee-capacity',
        label: 'Năng lực sản xuất',
        path: '/employee/capacity',
        disabled: true,
      },
    ],
  },
  {
    key: 'dictionary',
    label: 'Danh mục khác',
    icon: 'ms-icon-book',
    type: 'grid',
    children: [
      {
        key: 'dictionary-object',
        label: 'Đối tượng',
        children: [
          {
            key: 'customers',
            label: 'Khách hàng',
            path: '/dictionary/object/customers',
            disabled: true,
          },
          {
            key: 'employees',
            label: 'Nhân viên',
            path: '/dictionary/object/employees',
            disabled: true,
          },
          {
            key: 'fee-structure',
            label: 'Cơ cấu tổ chức',
            path: '/dictionary/object/fee-structure',
            disabled: true,
          },
        ],
      },
      {
        key: 'dictionary-schedule',
        label: 'Lịch làm việc',
        children: [
          {
            key: 'shifts',
            label: 'Ca làm việc',
            path: '/dictionary/schedule/shifts',
          },
          {
            key: 'holidays',
            label: 'Ngày nghỉ',
            path: '/dictionary/schedule/holidays',
            disabled: true,
          },
        ],
      },
      {
        key: 'dictionary-other',
        label: 'Khác',
        children: [
          {
            key: 'warehouse-location',
            label: 'Kho',
            path: '/dictionary/other/warehouse',
            disabled: true,
          },
          {
            key: 'unit',
            label: 'Đơn vị tính',
            path: '/dictionary/other/unit',
            disabled: true,
          },
          {
            key: 'reason',
            label: 'Lý do dừng công việc',
            path: '/dictionary/other/reason',
            disabled: true,
          },
          {
            key: 'fee-cost',
            label: 'Đối tượng tập hợp chi phí',
            path: '/dictionary/other/fee-cost',
            disabled: true,
          },
        ],
      },
    ],
  },
  {
    key: 'settings',
    label: 'Thiết lập',
    icon: 'ms-icon-settings',
    type: 'grid',
    children: [
      {
        key: 'settings-company',
        label: 'Thiết lập',
        children: [
          {
            key: 'company-info',
            label: 'Thông tin công ty',
            path: '/settings/company/info',
            disabled: true,
          },
        ],
      },
      {
        key: 'settings-system',
        label: 'Người dùng, vai trò',
        children: [
          {
            key: 'users',
            label: 'Người dùng',
            path: '/settings/system/users',
            disabled: true,
          },
          {
            key: 'roles',
            label: 'Vai trò',
            path: '/settings/system/roles',
            disabled: true,
          },
        ],
      },
    ],
  },
])

const toggleCollapse = () => {
  collapsed.value = !collapsed.value
}

const handleNavigate = (path) => {
  router.push(path)
}

const handleCloseOthers = (openedKey) => {
  openedMenuKey.value = openedKey
}
</script>

<style scoped>
.app-sidebar {
  background: #1f2937;
  color: #fff;
  display: flex;
  flex-direction: column;
  top: 48px;
  left: 0;
  bottom: 0;
  width: 240px;
  z-index: 90;
  transition: width 0.3s ease;
  overflow-y: auto;
}

.app-sidebar--collapsed {
  width: auto;
}

.app-sidebar__toggle {
  display: none;
  width: 48px;
  height: 48px;
  border: none;
  background: transparent;
  color: #fff;
  cursor: pointer;
  transition: all 0.2s;
}

.app-sidebar__toggle:hover {
  background: rgba(255, 255, 255, 0.1);
}

.app-sidebar__nav {
  flex: 1;
  padding: 12px 12px;
  overflow-x: visible;
}

.app-sidebar__nav::-webkit-scrollbar {
  width: 4px;
}

.app-sidebar__nav::-webkit-scrollbar-track {
  background: rgba(255, 255, 255, 0.05);
}

.app-sidebar__nav::-webkit-scrollbar-thumb {
  background: rgba(255, 255, 255, 0.2);
  border-radius: 2px;
}

.app-sidebar__footer {
  padding: 8px;
  border-top: 1px solid rgba(255, 255, 255, 0.1);
}

.app-sidebar__footer-item {
  width: 100%;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  padding: 0 12px;
  border: none;
  background: transparent;
  color: #9ca3af;
  cursor: pointer;
  border-radius: 4px;
  font-size: 14px;
  transition: all 0.2s;
}

.app-sidebar__footer-item .ms-icon {
  background-color: #9ca3af;
  transition: background-color 0.2s;
}

.app-sidebar__footer-item:hover {
  background: rgba(255, 255, 255, 0.1);
  color: #fff;
}

.app-sidebar__footer-item:hover .ms-icon-qtsx {
  background-color: #fff;
}

.app-sidebar--collapsed .app-sidebar__footer-item span {
  display: none;
}
</style>
