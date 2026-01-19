import { createRouter, createWebHistory } from 'vue-router'
import BaseLayout from '@/layouts/BaseLayout.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      component: BaseLayout,
      children: [
        {
          path: '',
          redirect: '/dictionary/schedule/shifts',
        },
        {
          path: 'dictionary/schedule/shifts',
          name: 'ShiftList',
          component: () => import('@/views/shifts/ShiftList.vue'),
          meta: {
            title: 'Ca làm việc',
          },
        },
      ],
    },
  ],
})

export default router
