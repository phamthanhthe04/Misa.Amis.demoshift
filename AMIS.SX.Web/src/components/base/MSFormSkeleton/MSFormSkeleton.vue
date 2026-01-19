<template>
  <div class="ms-form-skeleton">
    <!-- Form fields -->
    <div v-for="field in fields" :key="field" class="ms-form-skeleton__field">
      <!-- Label -->
      <MSSkeleton variant="text" width="120px" height="14px" class="ms-form-skeleton__label" />

      <!-- Input -->
      <MSSkeleton variant="rect" height="36px" />
    </div>

    <!-- Actions -->
    <div class="ms-form-skeleton__actions">
      <MSSkeleton variant="button" width="100px" height="36px" />
      <MSSkeleton variant="button" width="100px" height="36px" />
    </div>
  </div>
</template>

<script setup>
import MSSkeleton from '../MSSkeleton/MSSkeleton.vue'

defineProps({
  fields: {
    type: Number,
    default: 5,
  },
})
</script>

<style scoped>
.ms-form-skeleton {
  padding: 16px;
}

.ms-form-skeleton__field {
  margin-bottom: 20px;
}

.ms-form-skeleton__label {
  margin-bottom: 8px;
}

.ms-form-skeleton__actions {
  display: flex;
  gap: 12px;
  margin-top: 24px;
  padding-top: 16px;
  border-top: 1px solid #e0e0e0;
}
</style>
