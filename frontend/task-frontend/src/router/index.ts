import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { storeToRefs } from 'pinia'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      redirect: '/tasks'
    },
    {
      path: '/login',
      name: 'login',
      component: () => import('@//views/LoginView.vue'),
      meta: { requiresGuest: true }
    },
    {
      path: '/register',
      name: 'register',
      component: () => import('@//views/RegisterView.vue'),
      meta: { requiresGuest: true }
    },
    {
      path: '/tasks',
      name: 'tasks',
      component: () => import('@//views/TasksView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/tasks/new',
      name: 'task-new',
      component: () => import('@//views/TaskFormView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/tasks/:id/edit',
      name: 'task-edit',
      component: () => import('@//views/TaskFormView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/admin/tasks',
      name: 'admin-tasks',
      component: () => import('@//views/AdminTasksView.vue'),
      meta: { requiresAuth: true, requiresAdmin: true }
    }
  ]
})

router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()
  const { isAuthenticated, isAdmin } = storeToRefs(authStore)

  // Ensure user is initialized from token if present
  authStore.initUser()

  if (to.meta.requiresAuth && !isAuthenticated.value) {
    next('/login')
  } else if (to.meta.requiresGuest && isAuthenticated.value) {
    next('/tasks')
  } else if (to.meta.requiresAdmin && !isAdmin.value) {
    next('/tasks')
  } else {
    next()
  }
})

export default router