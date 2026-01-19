# Skeleton Loading - Hướng dẫn sử dụng

## 1. MSSkeleton - Component cơ bản

### Props

- `variant`: 'text' | 'circle' | 'rect' | 'button' (default: 'text')
- `width`: String | Number
- `height`: String | Number
- `animated`: Boolean (default: true)

### Ví dụ

```vue
<template>
  <!-- Text skeleton -->
  <MSSkeleton variant="text" width="200px" />

  <!-- Circle skeleton (avatar) -->
  <MSSkeleton variant="circle" :width="40" :height="40" />

  <!-- Rectangle skeleton (image) -->
  <MSSkeleton variant="rect" width="100%" height="200px" />

  <!-- Button skeleton -->
  <MSSkeleton variant="button" />
</template>
```

## 2. MSTableSkeleton - Skeleton cho Table

### Props

- `rows`: Number (default: 5)
- `columns`: Number (default: 6)

### Ví dụ

```vue
<template>
  <MSTableSkeleton v-if="loading" :rows="10" :columns="8" />
  <MSTable v-else :data="data" :columns="columns" />
</template>
```

## 3. MSCardSkeleton - Skeleton cho Card

### Props

- `hasImage`: Boolean (default: true)
- `imageHeight`: String | Number (default: 180)
- `descriptionLines`: Number (default: 3)
- `hasActions`: Boolean (default: false)

### Ví dụ

```vue
<template>
  <MSCardSkeleton
    :has-image="true"
    :image-height="200"
    :description-lines="4"
    :has-actions="true"
  />
</template>
```

## 4. MSFormSkeleton - Skeleton cho Form

### Props

- `fields`: Number (default: 5)

### Ví dụ

```vue
<template>
  <MSFormSkeleton v-if="loading" :fields="6" />
  <form v-else>...</form>
</template>
```

## 5. useSkeleton Composable

### Sử dụng trong component

```vue
<script setup>
import { onMounted } from 'vue'
import { useSkeleton } from '@/composables/useLoading'
import { MSTableSkeleton } from '@/components/base'

const { showSkeleton, show, hide } = useSkeleton()

const loadData = async () => {
  show()
  try {
    await fetchData()
  } finally {
    hide()
  }
}

onMounted(() => {
  loadData()
})
</script>

<template>
  <MSTableSkeleton v-if="showSkeleton" />
  <MSTable v-else :data="data" />
</template>
```

### Hoặc sử dụng showFor helper

```vue
<script setup>
import { onMounted, ref } from 'vue'
import { useSkeleton } from '@/composables/useLoading'
import { MSTableSkeleton } from '@/components/base'

const { showSkeleton, showFor } = useSkeleton()
const data = ref([])

onMounted(async () => {
  data.value = await showFor(fetchData())
})
</script>

<template>
  <MSTableSkeleton v-if="showSkeleton" />
  <MSTable v-else :data="data" />
</template>
```

## 6. Custom Skeleton Layout

```vue
<template>
  <div v-if="loading" class="custom-skeleton">
    <div class="custom-skeleton__header">
      <MSSkeleton variant="circle" :width="48" :height="48" />
      <div class="custom-skeleton__info">
        <MSSkeleton variant="text" width="150px" height="18px" />
        <MSSkeleton variant="text" width="100px" height="14px" />
      </div>
    </div>

    <div class="custom-skeleton__content">
      <MSSkeleton variant="text" width="100%" />
      <MSSkeleton variant="text" width="100%" />
      <MSSkeleton variant="text" width="80%" />
    </div>
  </div>
</template>

<style scoped>
.custom-skeleton__header {
  display: flex;
  gap: 16px;
  margin-bottom: 20px;
}

.custom-skeleton__info {
  display: flex;
  flex-direction: column;
  gap: 8px;
}
</style>
```

## 7. So sánh Skeleton vs Spinner Loading

### Khi nào dùng Skeleton?

- ✅ Khi load danh sách dữ liệu (table, list)
- ✅ Khi load form
- ✅ Khi load card/details
- ✅ Khi biết trước layout của nội dung
- ✅ UX tốt hơn - giảm cảm giác chờ đợi

### Khi nào dùng Spinner?

- ✅ Khi submit form
- ✅ Khi thực hiện action (delete, update)
- ✅ Khi không biết trước layout
- ✅ Loading toàn trang (overlay)
