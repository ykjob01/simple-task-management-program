<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useTaskStore } from '@/stores/tasks'
import TheHeader from '@/components/TheHeader.vue'
import { ArrowLeft, Save } from 'lucide-vue-next'
import dayjs from 'dayjs'

const route = useRoute()
const router = useRouter()
const taskStore = useTaskStore()

const isEditMode = computed(() => !!route.params.id)
const taskId = computed(() => route.params.id as string)

const form = ref({
  title: '',
  description: '',
  deadline: '',
  priority: 0
})

const loading = ref(false)
const errors = ref<string[]>([])

onMounted(async () => {
  if (isEditMode.value) {
    await taskStore.fetchTaskById(taskId.value)
    if (taskStore.currentTask) {
      form.value = {
        title: taskStore.currentTask.title,
        description: taskStore.currentTask.description || '',
        deadline: taskStore.currentTask.deadline 
          ? dayjs(taskStore.currentTask.deadline).format('YYYY-MM-DDTHH:mm')
          : '',
        priority: taskStore.currentTask.priority
      }
    }
  }
})

async function handleSubmit() {
  errors.value = []

  if (!form.value.title.trim()) {
    errors.value.push('Title is required')
    return
  }

  if (form.value.title.length > 200) {
    errors.value.push('Title must not exceed 200 characters')
  }

  if (form.value.description && form.value.description.length > 1000) {
    errors.value.push('Description must not exceed 1000 characters')
  }

  if (errors.value.length > 0) return

  const data = {
    title: form.value.title,
    description: form.value.description || null,
    deadline: form.value.deadline ? new Date(form.value.deadline).toISOString() : null,
    priority: form.value.priority,
    ...(isEditMode.value && { completed: taskStore.currentTask?.completed || false })
  }

  loading.value = true
  let success = false

  if (isEditMode.value) {
    success = await taskStore.updateTask(taskId.value, data as any)
  } else {
    success = await taskStore.createTask(data)
  }

  loading.value = false

  if (success) {
    router.push('/tasks')
  }
}

function handleCancel() {
  router.push('/tasks')
}
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <TheHeader />

    <main class="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <button @click="handleCancel" class="btn-secondary flex items-center space-x-2 mb-6">
        <ArrowLeft class="w-4 h-4" />
        <span>Back to Tasks</span>
      </button>

      <div class="card">
        <h1 class="text-2xl font-bold text-gray-900 mb-6">
          {{ isEditMode ? 'Edit Task' : 'Create New Task' }}
        </h1>

        <form @submit.prevent="handleSubmit" class="space-y-6">
          <div v-if="errors.length > 0" class="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg">
            <ul class="list-disc list-inside space-y-1">
              <li v-for="(error, index) in errors" :key="index">{{ error }}</li>
            </ul>
          </div>

          <!-- Title -->
          <div>
            <label for="title" class="block text-sm font-medium text-gray-700 mb-2">
              Title <span class="text-red-500">*</span>
            </label>
            <input
              id="title"
              v-model="form.title"
              type="text"
              required
              class="input"
              placeholder="Enter task title"
              maxlength="200"
            />
          </div>

          <!-- Description -->
          <div>
            <label for="description" class="block text-sm font-medium text-gray-700 mb-2">
              Description
            </label>
            <textarea
              id="description"
              v-model="form.description"
              rows="4"
              class="input"
              placeholder="Enter task description (optional)"
              maxlength="1000"
            ></textarea>
          </div>

          <!-- Deadline -->
          <div>
            <label for="deadline" class="block text-sm font-medium text-gray-700 mb-2">
              Deadline
            </label>
            <input
              id="deadline"
              v-model="form.deadline"
              type="datetime-local"
              class="input"
            />
          </div>

          <!-- Priority -->
          <div>
            <label for="priority" class="block text-sm font-medium text-gray-700 mb-2">
              Priority
            </label>
            <select id="priority" v-model.number="form.priority" class="input">
              <option :value="0">Low</option>
              <option :value="1">Medium</option>
              <option :value="2">High</option>
            </select>
          </div>

          <!-- Actions -->
          <div class="flex justify-end space-x-3 pt-4">
            <button type="button" @click="handleCancel" class="btn-secondary">
              Cancel
            </button>
            <button
              type="submit"
              :disabled="loading"
              class="btn-primary flex items-center space-x-2"
              :class="{ 'opacity-50 cursor-not-allowed': loading }"
            >
              <Save class="w-4 h-4" />
              <span v-if="loading">Saving...</span>
              <span v-else>{{ isEditMode ? 'Update Task' : 'Create Task' }}</span>
            </button>
          </div>
        </form>
      </div>
    </main>
  </div>
</template>