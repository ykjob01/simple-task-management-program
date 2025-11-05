<script setup lang="ts">
import { computed } from 'vue'
import { storeToRefs } from 'pinia'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { LogOut, User, ListTodo, Shield } from 'lucide-vue-next'

const router = useRouter()
const authStore = useAuthStore()
const { user, isAdmin } = storeToRefs(authStore)

const username = computed(() => user.value?.username || 'User')

function handleLogout() {
  authStore.logout()
  router.push('/login')
}
</script>

<template>
  <header class="bg-white shadow-sm border-b border-gray-200">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="flex justify-between items-center h-16">
        <!-- Logo -->
        <router-link to="/tasks" class="flex items-center space-x-2">
          <ListTodo class="w-8 h-8 text-primary-600" />
          <span class="text-xl font-bold text-gray-900">TaskManager</span>
        </router-link>

        <!-- User menu -->
        <div class="flex items-center space-x-4">
          <!-- Show username for regular users; show Admin with icon for admins -->
          <span v-if="!isAdmin" class="text-sm text-gray-600 flex items-center">
            <User class="w-4 h-4 mr-1" />
            {{ username }}
          </span>

          <router-link
            v-if="isAdmin"
            to="/admin/tasks"
            class="text-sm text-gray-600 hover:text-primary-600 flex items-center"
          >
            <Shield class="w-4 h-4 mr-1" />
            Admin Dashboard
          </router-link>

          <button
            @click="handleLogout"
            class="text-sm text-gray-600 hover:text-red-600 flex items-center"
          >
            <LogOut class="w-4 h-4 mr-1" />
            Logout
          </button>
        </div>
      </div>
    </div>
  </header>
</template>