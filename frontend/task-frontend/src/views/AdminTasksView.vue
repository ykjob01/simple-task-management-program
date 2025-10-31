<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { taskService } from '@/services/taskService'
import TheHeader from '@/components/TheHeader.vue'
import TaskCard from '@/components/TaskCard.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import type { Task } from '@/types'
import { Shield } from 'lucide-vue-next'

const tasks = ref<Task[]>([])
const loading = ref(false)

onMounted(async () => {
  loading.value = true
  try {
    tasks.value = await taskService.getAllTasks()
  } catch (error) {
    console.error('Failed to fetch all tasks', error)
  } finally {
    loading.value = false
  }
})

// Group tasks by user
const tasksByUser = computed(() => {
  const grouped = new Map<string, Task[]>()
  
  tasks.value.forEach(task => {
    const username = task.username
    if (!grouped.has(username)) {
      grouped.set(username, [])
    }
    grouped.get(username)!.push(task)
  })
  
  return grouped
})
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <TheHeader />

    <main class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div class="flex items-center space-x-3 mb-6">
        <Shield class="w-8 h-8 text-primary-600" />
        <h1 class="text-3xl font-bold text-gray-900">Admin - All Tasks</h1>
      </div>

      <LoadingSpinner v-if="loading" />

      <div v-else-if="tasks.length === 0" class="text-center py-12">
        <p class="text-gray-500 text-lg">No tasks in the system</p>
      </div>

      <div v-else class="space-y-8">
        <div v-for="[username, userTasks] in tasksByUser" :key="username" class="card">
          <h2 class="text-xl font-semibold text-gray-900 mb-4">
            {{ username }} ({{ userTasks.length }} tasks)
          </h2>
          <div class="space-y-4">
            <TaskCard
              v-for="task in userTasks"
              :key="task.id"
              :task="task"
            />
          </div>
        </div>
      </div>
    </main>
  </div>
</template>