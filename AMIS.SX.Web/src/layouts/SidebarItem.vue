<template>
  <div class="sidebar-item" :class="{ 'sidebar-item--has-divider': item.hasDivider }">
    <!-- Main item -->
    <div
      ref="menuItemRef"
      class="sidebar-item__main"
      :class="{
        'sidebar-item__main--active': isActive,
        'sidebar-item__main--open': isOpen,
        'sidebar-item__main--collapsed': collapsed,
      }"
      :title="item.description || item.label"
      @click="handleClick"
      @mouseenter="handleMouseEnter"
      @mouseleave="handleMouseLeave"
    >
      <!-- Icon -->
      <div class="sidebar-item__icon-wrapper">
        <i
          v-if="item.icon && level === 0"
          :class="[item.iconClass || 'ms-icon-qtsx', 'ms-icon-icon20', item.icon]"
        ></i>
        <!-- Icon mũi tên cho submenu items (chỉ hiện khi hover) -->
        <i
          v-if="level > 0"
          class="ms-icon-qtsx ms-icon-chevron-right sidebar-item__submenu-arrow"
        ></i>
      </div>

      <!-- Title and label -->
      <div class="sidebar-item__content">
        <span v-if="!collapsed" class="sidebar-item__label" :title="item.label">{{
          item.label
        }}</span>
      </div>

      <!-- Arrow icon -->
      <div v-if="hasChildren && !collapsed" class="sidebar-item__arrow-wrapper">
        <!-- Icon mũi tên cho menu có children -->
        <i v-if="item.type === 'grid'" class="ms-icon sidebar-item__arrow ms-icon-arrow-right"></i>
        <i
          v-else
          class="ms-icon sidebar-item__arrow"
          :class="isOpen ? 'ms-icon-chevron-up' : 'ms-icon-chevron-down'"
        ></i>
      </div>

      <!-- Tooltip khi sidebar collapsed -->
      <div v-if="collapsed" class="sidebar-item__tooltip">
        {{ item.label }}
        <span v-if="item.description" class="sidebar-item__tooltip-desc">
          {{ item.description }}
        </span>
      </div>
    </div>

    <!-- Popup cho Grid (bảng ngang) và Collapsed menu - Render ra ngoài sidebar bằng Teleport -->
    <Teleport to="body">
      <transition name="horizontal-menu">
        <div
          v-if="hasChildren && showHorizontalMenu && (item.type === 'grid' || collapsed)"
          ref="popupRef"
          class="sidebar-popup-wrapper"
          :style="popupStyle"
          @click.stop
          @mouseenter="handlePopupMouseEnter"
          @mouseleave="handlePopupMouseLeave"
        >
          <!-- Grid popup (bảng danh mục) - Dùng cho type='grid' HOẶC khi collapsed -->
          <div
            v-if="item.type === 'grid' || (collapsed && hasChildren)"
            class="sidebar-item__grid-popup"
          >
            <div class="sidebar-item__grid-content">
              <!-- Nếu là grid gốc, hiển thị theo cấu trúc grid -->
              <template v-if="item.type === 'grid'">
                <div
                  v-for="child in item.children"
                  :key="child.key"
                  class="sidebar-item__grid-item"
                  :title="child.label"
                  @click="handleGridItemClick(child)"
                >
                  <div class="sidebar-item__grid-item-header">
                    <i
                      v-if="child.icon"
                      :class="[child.iconClass || 'ms-icon-qtsx', 'ms-icon-icon20', child.icon]"
                    ></i>
                    <span class="sidebar-item__grid-item-title">{{ child.label }}</span>
                  </div>
                  <div v-if="child.children" class="sidebar-item__grid-item-list">
                    <div
                      v-for="subChild in child.children"
                      :key="subChild.key"
                      class="sidebar-item__grid-subitem"
                      :title="subChild.label"
                      @click.stop="handleGridSubItemClick(subChild)"
                    >
                      <i
                        class="ms-icon-qtsx ms-icon-chevron-right sidebar-item__grid-subitem-arrow"
                      ></i>
                      <span>{{ subChild.label }}</span>
                    </div>
                  </div>
                </div>
              </template>

              <!-- Nếu collapsed, chuyển dropdown thành grid 1 cột -->
              <template v-else-if="collapsed">
                <div class="sidebar-item__grid-item">
                  <div class="sidebar-item__grid-item-header">
                    <i
                      v-if="item.icon"
                      :class="[item.iconClass || 'ms-icon-qtsx', 'ms-icon-icon20', item.icon]"
                    ></i>
                    <span class="sidebar-item__grid-item-title">{{ item.label }}</span>
                  </div>
                  <div class="sidebar-item__grid-item-list">
                    <div
                      v-for="child in item.children"
                      :key="child.key"
                      class="sidebar-item__grid-subitem"
                      :title="child.label"
                      @click.stop="handleGridSubItemClick(child)"
                    >
                      <i
                        class="ms-icon-qtsx ms-icon-chevron-right sidebar-item__grid-subitem-arrow"
                      ></i>
                      <span>{{ child.label }}</span>
                    </div>
                  </div>
                </div>
              </template>
            </div>
          </div>
        </div>
      </transition>
    </Teleport>
  </div>

  <!-- Vertical submenu (dropdown) -->
  <transition name="submenu">
    <div
      v-if="hasChildren && isOpen && !collapsed && item.type !== 'tabs' && item.type !== 'grid'"
      class="sidebar-item__submenu"
    >
      <SidebarItem
        v-for="child in item.children"
        :key="child.key"
        :item="child"
        :collapsed="collapsed"
        :level="level + 1"
        @navigate="$emit('navigate', $event)"
        @close-others="$emit('close-others', $event)"
      />
    </div>
  </transition>

  <!-- Horizontal tabs submenu -->
  <transition name="submenu">
    <div
      v-if="hasChildren && isOpen && !collapsed && item.type === 'tabs'"
      class="sidebar-item__tabs"
    >
      <div class="sidebar-item__tabs-header">
        <button
          v-for="tab in item.children"
          :key="tab.key"
          class="sidebar-item__tab"
          :class="{ 'sidebar-item__tab--active': activeTab === tab.key }"
          :title="tab.label"
          @click.stop="handleTabClick(tab)"
        >
          {{ tab.label }}
        </button>
      </div>

      <!-- Tab content -->
      <div v-if="activeTabContent" class="sidebar-item__tabs-content">
        <SidebarItem
          v-for="child in activeTabContent.children"
          :key="child.key"
          :item="child"
          :collapsed="collapsed"
          :level="level + 1"
          @navigate="$emit('navigate', $event)"
          @close-others="$emit('close-others', $event)"
        />
      </div>
    </div>
  </transition>

  <!-- Alert for disabled items -->
  <MSAlert
    :show="showAlert"
    title="Cảnh báo"
    :message="alertMessage"
    type="warning"
    @close="showAlert = false"
    @confirm="showAlert = false"
  />
</template>

<script setup>
import { ref, computed, inject, watch, onMounted, onBeforeUnmount, nextTick } from 'vue'
import { useRoute } from 'vue-router'
import { MSAlert } from '@/components/base'

const props = defineProps({
  item: {
    type: Object,
    required: true,
  },
  collapsed: {
    type: Boolean,
    default: false,
  },
  level: {
    type: Number,
    default: 0,
  },
})

const emit = defineEmits(['navigate', 'close-others'])

const route = useRoute()
const isOpen = ref(false)
const activeTab = ref(props.item.children?.[0]?.key)
const showHorizontalMenu = ref(false)

// Alert state for disabled items
const showAlert = ref(false)
const alertMessage = ref('Tính năng đang được phát triển')
const menuItemRef = ref(null)
const popupRef = ref(null)
const popupStyle = ref({})
let hideMenuTimeout = null

// Inject opened menu key from parent
const openedMenuKey = inject('openedMenuKey', ref(null))

// Watch for changes in openedMenuKey and close if not this menu
watch(openedMenuKey, (newKey) => {
  if (newKey !== null && newKey !== props.item.key && props.level === 0) {
    isOpen.value = false
  }
})

// Tính toán vị trí popup dựa trên vị trí menu item (dùng cho cả grid và horizontal)
const updatePopupPosition = async () => {
  if (!menuItemRef.value) return

  // Đợi DOM cập nhật
  await nextTick()

  const rect = menuItemRef.value.getBoundingClientRect()
  const viewportHeight = window.innerHeight
  const margin = 8 // Khoảng cách an toàn với mép màn hình

  // Lấy chiều cao thực tế của popup, nếu chưa có thì dùng tạm 300
  const popupHeight = popupRef.value?.offsetHeight || 300

  // Mặc định: đặt popup sát với menu item (cùng top)
  let top = rect.top

  // KIỂM TRA TRÀN ĐÁY: Nếu vị trí hiện tại + chiều cao popup > chiều cao màn hình
  if (top + popupHeight > viewportHeight) {
    // Đẩy popup lên: vị trí mới = đáy màn hình - chiều cao popup - margin
    top = viewportHeight - popupHeight - margin
  }

  // KIỂM TRA TRÀN ĐỈNH: Phòng trường hợp màn hình quá thấp
  if (top < margin) {
    top = margin
  }

  popupStyle.value = {
    position: 'fixed',
    top: `${top}px`,
    left: `${rect.right + 8}px`,
    zIndex: 99999,
  }
}

// Xử lý hover vào menu item
const handleMouseEnter = () => {
  // Hiển thị popup nếu:
  // - Là loại grid (luôn dùng popup hover) HOẶC
  // - Sidebar collapsed (dùng popup để hiển thị menu)
  if (hasChildren.value && (props.item.type === 'grid' || props.collapsed)) {
    if (hideMenuTimeout) {
      clearTimeout(hideMenuTimeout)
      hideMenuTimeout = null
    }
    showHorizontalMenu.value = true
    updatePopupPosition()
  }
}

// Xử lý rời chuột khỏi menu item
const handleMouseLeave = () => {
  if (hasChildren.value && (props.item.type === 'grid' || props.collapsed)) {
    hideMenuTimeout = setTimeout(() => {
      showHorizontalMenu.value = false
    }, 150) // Delay 150ms để cho phép di chuyển chuột sang popup
  }
}

// Xử lý hover vào popup
const handlePopupMouseEnter = () => {
  if (hideMenuTimeout) {
    clearTimeout(hideMenuTimeout)
    hideMenuTimeout = null
  }
}

// Xử lý rời chuột khỏi popup
const handlePopupMouseLeave = () => {
  hideMenuTimeout = setTimeout(() => {
    showHorizontalMenu.value = false
  }, 150)
}

// Watch showHorizontalMenu để cập nhật vị trí khi popup hiển thị
watch(showHorizontalMenu, (newVal) => {
  if (newVal && hasChildren.value) {
    updatePopupPosition()
  }
})

const hasChildren = computed(() => {
  return props.item.children && props.item.children.length > 0
})

const isActive = computed(() => {
  return route.path === props.item.path
})

const activeTabContent = computed(() => {
  return props.item.children?.find((child) => child.key === activeTab.value)
})

const handleClick = () => {
  // Check if item is disabled
  if (props.item.disabled) {
    showAlert.value = true
    return
  }

  // Nếu là type 'grid', không làm gì khi click (chỉ dùng hover)
  if (props.item.type === 'grid') {
    return
  }

  if (hasChildren.value) {
    if (!isOpen.value) {
      // Đóng các menu khác trước khi mở menu này
      emit('close-others', props.item.key)
    }
    isOpen.value = !isOpen.value
  } else if (props.item.path) {
    emit('navigate', props.item.path)
  }
}

const handleHorizontalItemClick = (child) => {
  if (child.disabled) {
    showAlert.value = true
    showHorizontalMenu.value = false
    return
  }
  if (child.path) {
    emit('navigate', child.path)
    showHorizontalMenu.value = false
  }
}

const handleGridItemClick = (child) => {
  // Check if disabled
  if (child.disabled) {
    showAlert.value = true
    return
  }
  // Nếu grid item không có children và có path, navigate
  if (!child.children && child.path) {
    emit('navigate', child.path)
  }
  // Nếu có children, không làm gì (chỉ là header)
}

const handleGridSubItemClick = (subChild) => {
  if (subChild.disabled) {
    showAlert.value = true
    return
  }
  if (subChild.path) {
    emit('navigate', subChild.path)
    showHorizontalMenu.value = false
  }
}

const handleTabClick = (tab) => {
  activeTab.value = tab.key
  if (tab.path) {
    emit('navigate', tab.path)
  }
}
</script>

<style scoped>
.sidebar-item {
  margin-bottom: 2px;
}

/* Thêm đường kẻ trên dưới cho menu có hasDivider */
.sidebar-item--has-divider {
  border-top: 1px solid rgba(255, 255, 255, 0.1);
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  padding: 8px 0;
  margin: 8px 0;
}

.sidebar-item__main {
  display: flex;
  align-items: center;
  padding: 9px 0;
  height: 36px;
  font-size: 13px;
  column-gap: 8px;
  cursor: pointer;
  transition: all 0.2s;
  color: #9ca3af;
  border-radius: 4px;
  position: relative;
  width: 100%;
  max-width: 100%;
  /* overflow: hidden; - Đã xóa để popup grid có thể hiển thị */
}

/* Khi sidebar collapsed - căn giữa icon và chữ */
.sidebar-item__main--collapsed {
  justify-content: center;
  padding: 9px 0;
}

.sidebar-item__main--collapsed .sidebar-item__icon-wrapper {
  margin-left: 0;
}

.sidebar-item__main:hover {
  background: rgba(255, 255, 255, 0.1);
  color: #fff;
}

/* Hiển thị icon dropdown khi hover */
.sidebar-item__main:hover .sidebar-item__dropdown-icon {
  opacity: 1;
  transform: translateX(0);
}

.sidebar-item__main--active {
  background: #10b981;
  color: #fff;
}

.sidebar-item__main--active::before {
  content: '';
  position: absolute;
  left: -8px;
  top: 0;
  bottom: 0;
  width: 3px;
  background: #10b981;
  border-radius: 0 2px 2px 0;
}

.sidebar-item__icon-wrapper {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  margin-left: 8px;
}

/* Icon color changes */
.sidebar-item__icon-wrapper .ms-icon-qtsx,
.sidebar-item__icon-wrapper .ms-icon,
.sidebar-item__icon-wrapper .ms-icon-sprite-a12aaf44 {
  background-color: #9ca3af;
  transition: background-color 0.2s;
}

/* Icon color on hover */
.sidebar-item__main:hover .sidebar-item__icon-wrapper .ms-icon-qtsx,
.sidebar-item__main:hover .sidebar-item__icon-wrapper .ms-icon,
.sidebar-item__main:hover .sidebar-item__icon-wrapper .ms-icon-sprite-a12aaf44 {
  background-color: #fff;
}

/* Icon color when active */
.sidebar-item__main--active .sidebar-item__icon-wrapper .ms-icon-qtsx,
.sidebar-item__main--active .sidebar-item__icon-wrapper .ms-icon {
  background-color: #10b981;
}

/* Icon mũi tên cho submenu items - ẩn mặc định */
.sidebar-item__submenu-arrow {
  opacity: 0;
  font-size: 14px;
  transition: opacity 0.2s;
}

/* Hiển thị icon mũi tên khi hover vào submenu item */
.sidebar-item__main:hover .sidebar-item__submenu-arrow {
  opacity: 1;
}

.sidebar-item__content {
  flex: 1;
  display: flex;
  align-items: center;
  min-width: 0;
}

.sidebar-item__label {
  font-size: 13px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  flex: 1;
  min-width: 0;
  max-width: 100%;
}

.sidebar-item__arrow-wrapper {
  display: flex;
  align-items: center;
  gap: 4px;
  position: relative;
  padding-right: 8px;
}

.sidebar-item__arrow {
  font-size: 12px;
  transition: transform 0.2s;
}

/* Icon dropdown hiển thị khi hover */
.sidebar-item__dropdown-icon {
  font-size: 12px;
  opacity: 0;
  transform: translateX(-4px);
  transition: all 0.2s;
  pointer-events: none;
}

/* Tooltip khi sidebar collapsed */
.sidebar-item__tooltip {
  position: absolute;
  left: 100%;
  top: 50%;
  transform: translateY(-50%);
  margin-left: 8px;
  padding: 8px 12px;
  background: #374151;
  color: #fff;
  font-size: 13px;
  border-radius: 6px;
  white-space: nowrap;
  opacity: 0;
  visibility: hidden;
  transition: all 0.2s;
  pointer-events: none;
  z-index: 1000;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.3);
}

.sidebar-item__tooltip::before {
  content: '';
  position: absolute;
  right: 100%;
  top: 50%;
  transform: translateY(-50%);
  border: 6px solid transparent;
  border-right-color: #374151;
}

.sidebar-item__tooltip-desc {
  display: block;
  font-size: 11px;
  color: #9ca3af;
  margin-top: 4px;
  font-weight: 400;
}

/* Hiển thị tooltip khi hover vào item collapsed */
.sidebar-item__main:hover .sidebar-item__tooltip {
  opacity: 1;
  visibility: visible;
}

.sidebar-item__submenu {
  padding-left: 20px;
  overflow: hidden;
}

.sidebar-item__tabs {
  background: rgba(0, 0, 0, 0.2);
  margin: 4px 8px 8px 8px;
  border-radius: 4px;
  overflow: hidden;
}

.sidebar-item__tabs-header {
  display: flex;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  padding: 4px;
  gap: 4px;
}

.sidebar-item__tab {
  flex: 1;
  padding: 8px 12px;
  border: none;
  background: transparent;
  color: #9ca3af;
  font-size: 13px;
  cursor: pointer;
  border-radius: 4px;
  transition: all 0.2s;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  min-width: 0;
}

.sidebar-item__tab:hover {
  background: rgba(255, 255, 255, 0.1);
  color: #fff;
}

.sidebar-item__tab--active {
  background: rgba(255, 255, 255, 0.15);
  color: #fff;
  font-weight: 500;
}

.sidebar-item__tabs-content {
  padding: 4px 0;
}

/* Nested levels */
.sidebar-item .sidebar-item .sidebar-item__main {
  font-size: 13px;
}

.sidebar-item .sidebar-item .sidebar-item .sidebar-item__main {
  padding-left: 36px;
}

/* Submenu transition */
.submenu-enter-active,
.submenu-leave-active {
  transition: all 0.3s ease;
}

.submenu-enter-from,
.submenu-leave-to {
  opacity: 0;
  transform: translateY(-10px);
}

/* Horizontal dropdown menu */
.sidebar-item__horizontal-dropdown {
  position: absolute;
  left: 100%;
  top: -8px;
  margin-left: 8px;
  background: #1f2937;
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 6px;
  min-width: 200px;
  max-width: 300px;
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.3);
  z-index: 1001;
  overflow: hidden;
}

.sidebar-item__horizontal-dropdown-content {
  display: flex;
  flex-direction: column;
  max-height: 400px;
  overflow-y: auto;
}

.sidebar-item__horizontal-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 10px 12px;
  color: #9ca3af;
  cursor: pointer;
  transition: all 0.2s;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
  min-width: 0;
}

.sidebar-item__horizontal-item span {
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  flex: 1;
  min-width: 0;
}

.sidebar-item__horizontal-item:last-child {
  border-bottom: none;
}

.sidebar-item__horizontal-item:hover {
  background: rgba(255, 255, 255, 0.1);
  color: #fff;
  padding-left: 16px;
}

/* Icon mũi tên cho horizontal dropdown - ẩn mặc định */
.sidebar-item__horizontal-arrow {
  font-size: 14px;
  opacity: 0;
  transition: opacity 0.2s;
  flex-shrink: 0;
}

/* Hiển thị icon mũi tên khi hover */
.sidebar-item__horizontal-item:hover .sidebar-item__horizontal-arrow {
  opacity: 1;
}

.sidebar-item__horizontal-item i {
  font-size: 16px;
  flex-shrink: 0;
}

/* Horizontal menu transition */
.horizontal-menu-enter-active,
.horizontal-menu-leave-active {
  transition: all 0.2s ease;
}

.horizontal-menu-enter-from,
.horizontal-menu-leave-to {
  opacity: 0;
  transform: translateX(-8px);
}

/* Popup wrapper chung (dùng cho cả grid và horizontal dropdown) */
.sidebar-popup-wrapper {
  pointer-events: auto;
  max-height: calc(100vh - 20px); /* Đảm bảo không bao giờ cao hơn màn hình */
  overflow-y: auto; /* Tự động xuất hiện thanh cuộn nếu nội dung quá dài */
}

/* Grid popup menu */
.sidebar-item__grid-popup {
  /* position và top/left được set bằng inline style từ JS */
  background: #1f2937;
  border-radius: 8px;
  max-width: 700px;
  overflow: hidden;
}

.sidebar-item__grid-content {
  display: flex;
  flex-direction: row;
  background: rgba(255, 255, 255, 0.05);
  max-height: calc(100vh - 40px); /* Giới hạn chiều cao grid content */
  overflow-x: auto;
  overflow-y: hidden;
}

.sidebar-item__grid-item {
  background: #1f2937;
  padding: 8px;
  display: flex;
  flex-direction: column;
  min-width: 200px;
  flex-shrink: 0;
}

.sidebar-item__grid-item-header {
  display: flex;
  align-items: center;
  gap: 10px;
  color: #fff;
  font-weight: 600;
  font-size: 13px;
  cursor: pointer;
  height: 32px;
}

.sidebar-item__grid-item-header i {
  font-size: 18px;
  color: #10b981;
}

.sidebar-item__grid-item-title {
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  padding-left: 32px;
}

.sidebar-item__grid-item-list {
  display: flex;
  flex-direction: column;
  gap: 4px;
}
.sidebar-item__grid-item-list .ms-icon-qtsx {
  background-color: #fff;
}

.sidebar-item__grid-subitem {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 8px;
  color: #9ca3af;
  font-size: 13px;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.2s;
}

.sidebar-item__grid-subitem span {
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  flex: 1;
  min-width: 0;
}

.sidebar-item__grid-subitem-arrow {
  font-size: 14px;
  opacity: 0;
  transition: opacity 0.2s;
  flex-shrink: 0;
}

.sidebar-item__grid-subitem:hover {
  background: rgba(255, 255, 255, 0.1);
  color: #fff;
}

.sidebar-item__grid-subitem:hover .sidebar-item__grid-subitem-arrow {
  opacity: 1;
}
</style>
