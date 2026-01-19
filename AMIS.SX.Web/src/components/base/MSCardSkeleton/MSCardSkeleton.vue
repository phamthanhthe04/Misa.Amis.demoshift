<!---
///<summary>
/// MSCardSkeleton.vue
/// MISA design system - Card Skeleton Loader component
///</summary>
///Created by PTThe (11/01/2026)
--->

<template>
  <div class="ms-card-skeleton">
    <!-- Image -->
    <MSSkeleton
      v-if="hasImage"
      variant="rect"
      :height="imageHeight"
      class="ms-card-skeleton__image"
    />

    <!-- Content -->
    <div class="ms-card-skeleton__content">
      <!-- Title -->
      <MSSkeleton variant="text" width="70%" height="20px" class="ms-card-skeleton__title" />

      <!-- Description lines -->
      <MSSkeleton
        v-for="line in descriptionLines"
        :key="line"
        variant="text"
        :width="line === descriptionLines ? '60%' : '100%'"
        height="16px"
      />

      <!-- Actions -->
      <div v-if="hasActions" class="ms-card-skeleton__actions">
        <MSSkeleton variant="button" width="80px" />
        <MSSkeleton variant="button" width="80px" />
      </div>
    </div>
  </div>
</template>

<script setup>
import MSSkeleton from '../MSSkeleton/MSSkeleton.vue'

defineProps({
  hasImage: {
    type: Boolean,
    default: true,
  },
  imageHeight: {
    type: [String, Number],
    default: 180,
  },
  descriptionLines: {
    type: Number,
    default: 3,
  },
  hasActions: {
    type: Boolean,
    default: false,
  },
})
</script>

<style scoped>
.ms-card-skeleton {
  border: 1px solid #e0e0e0;
  border-radius: 4px;
  overflow: hidden;
  background: #fff;
}

.ms-card-skeleton__image {
  width: 100%;
}

.ms-card-skeleton__content {
  padding: 16px;
}

.ms-card-skeleton__title {
  margin-bottom: 12px;
}

.ms-card-skeleton__actions {
  display: flex;
  gap: 12px;
  margin-top: 16px;
}
</style>
