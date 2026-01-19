<template>
  <div class="ms-table-skeleton">
    <!-- Header -->
    <div class="ms-table-skeleton__header">
      <div v-for="col in columns" :key="col" class="ms-table-skeleton__header-cell">
        <MSSkeleton variant="text" width="80%" height="14px" />
      </div>
    </div>

    <!-- Rows -->
    <div v-for="row in rows" :key="row" class="ms-table-skeleton__row">
      <div v-for="col in columns" :key="col" class="ms-table-skeleton__cell">
        <MSSkeleton variant="text" width="90%" height="16px" />
      </div>
    </div>
  </div>
</template>

<script setup>
import MSSkeleton from '../MSSkeleton/MSSkeleton.vue'

defineProps({
  rows: {
    type: Number,
    default: 5,
  },
  columns: {
    type: Number,
    default: 6,
  },
})
</script>

<style scoped>
.ms-table-skeleton {
  width: 100%;
  border: 1px solid #e0e0e0;
  border-radius: 4px;
  overflow: hidden;
  background: #fff;
}

.ms-table-skeleton__header {
  display: flex;
  padding: 12px 16px;
  background: #f5f5f5;
  border-bottom: 1px solid #e0e0e0;
}

.ms-table-skeleton__header-cell {
  flex: 1;
  padding: 0 8px;
}

.ms-table-skeleton__row {
  display: flex;
  padding: 12px 16px;
  border-bottom: 1px solid #f0f0f0;
}

.ms-table-skeleton__row:last-child {
  border-bottom: none;
}

.ms-table-skeleton__cell {
  flex: 1;
  padding: 0 8px;
}
</style>
