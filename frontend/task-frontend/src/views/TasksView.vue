<script setup lang="ts">
import { onMounted, computed, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useTaskStore } from '@/stores/tasks'
import { useConfirm } from '@/composables/useConfirm'
import TheHeader from '@/components/TheHeader.vue'
import TaskCard from '@/components/TaskCard.vue'
import TaskFilters from '@/components/TaskFilters.vue'
import Pagination from '@/components/Pagination.vue'
import ConfirmDialog from '@/components/ConfirmDialog.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { Plus, Search } from 'lucide-vue-next'
import type { Task } from '@/types'

const router = useRouter()
const taskStore = useTaskStore()
const { isOpen, message, confirm, handleConfirm, handleCancel } = useConfirm()

const searchQuery = ref('')

onMounted(() => {
  taskStore.fetchTasks()
})

const filteredTasks = computed(() => {
  if (!searchQuery.value) return taskStore.tasks
  
  const query = searchQuery.value.toLowerCase()
  return taskStore.tasks.filter(task =>
    task.title.toLowerCase().includes(query) ||
    task.description?.toLowerCase().includes(query)
  )
})

function handleEdit(task: Task) {
  router.push(`/tasks/${task.id}/edit`)
}

async function handleDelete(task: Task) {
  const confirmed = await confirm(`Are you sure you want to delete "${task.title}"?`)
  if (confirmed) {
    await taskStore.deleteTask(task.id)
  }
}

async function handleToggleComplete(task: Task) {
  await taskStore.toggleComplete(task)
}

function handleFilter(filters: any) {
  taskStore.setFilters(filters)
  taskStore.fetchTasks()
}

function handleResetFilters() {
  taskStore.resetFilters()
  taskStore.fetchTasks()
}

function handlePageChange(page: number) {
  taskStore.setFilters({ page })
  taskStore.fetchTasks()
}
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <TheHeader />

    <main class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <!-- Header -->
      <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between mb-6">
        <h1 class="text-3xl font-bold text-gray-900 mb-4 sm:mb-0">My Tasks</h1>
        <router-link to="/tasks/new" class="btn-primary flex items-center justify-center space-x-2">
          <Plus class="w-5 h-5" />
          <span>New Task</span>
        </router-link>
      </div>

      <!-- Search & Filters -->
      <div class="flex flex-col sm:flex-row gap-4 mb-6">
        <div class="flex-1 relative">
          <Search class="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400" />
          <input
            v-model="searchQuery"
            type="text"
            placeholder="Search tasks..."
            class="input pl-10"
          />
        </div>
        <TaskFilters @filter="handleFilter" @reset="handleResetFilters" />
      </div>

      <!-- Loading State -->
      <LoadingSpinner v-if="taskStore.loading" />

      <!-- Empty State -->
      <div v-else-if="filteredTasks.length === 0" class="text-center py-12">
        <p class="text-gray-500 text-lg">No tasks found</p>
        <router-link to="/tasks/new" class="btn-primary mt-4 inline-flex items-center space-x-2">
          <Plus class="w-5 h-5" />
          <span>Create your first task</span>
        </router-link>
      </div>

      <!-- Task List -->
      <div v-else class="space-y-4">
        <TaskCard
          v-for="task in filteredTasks"
          :key="task.id"
          :task="task"
          @edit="handleEdit"
          @delete="handleDelete"
          @toggle-complete="handleToggleComplete"
        />
      </div>

      <!-- Pagination -->
      <Pagination
        v-if="taskStore.pagedResult && taskStore.pagedResult.totalPages > 1"
        :current-page="taskStore.filters.page"
        :total-pages="taskStore.pagedResult.totalPages"
        :total-count="taskStore.pagedResult.totalCount"
        @page-change="handlePageChange"
        class="mt-6"
      />
    </main>

    <!-- Confirm Dialog -->
    <ConfirmDialog
      :is-open="isOpen"
      :message="message"
      @confirm="handleConfirm"
      @cancel="handleCancel"
    />
  </div>
</template>