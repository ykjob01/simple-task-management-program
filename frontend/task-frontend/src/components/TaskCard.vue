<script setup lang="ts">
import { computed } from 'vue'
import type { Task } from '@/types'
import { formatDate, fromNow, getPriorityLabel, getPriorityColor, isOverdue } from '@/utils/formatters'
import { Calendar, Clock, Edit, Trash2, CheckCircle, Circle } from 'lucide-vue-next'

const props = defineProps<{
  task: Task
}>()

const emit = defineEmits<{
  edit: [task: Task]
  delete: [task: Task]
  toggleComplete: [task: Task]
}>()

const deadlineStatus = computed(() => {
  if (!props.task.deadline) return null
  if (props.task.completed) return null
  return isOverdue(props.task.deadline) ? 'overdue' : 'upcoming'
})
</script>

<template>
  <div
    class="card hover:shadow-md transition-shadow duration-200"
    :class="{ 'opacity-60': task.completed }"
  >
    <div class="flex items-start justify-between">
      <div class="flex-1">
        <!-- Title & Checkbox -->
        <div class="flex items-start space-x-3">
          <button
            @click="emit('toggleComplete', task)"
            class="mt-1 text-gray-400 hover:text-primary-600 transition-colors"
          >
            <CheckCircle v-if="task.completed" class="w-5 h-5 text-green-600" />
            <Circle v-else class="w-5 h-5" />
          </button>

          <div class="flex-1">
            <h3
              class="text-lg font-semibold"
              :class="task.completed ? 'line-through text-gray-500' : 'text-gray-900'"
            >
              {{ task.title }}
            </h3>

            <p v-if="task.description" class="text-sm text-gray-600 mt-1">
              {{ task.description }}
            </p>

            <!-- Meta info -->
            <div class="flex flex-wrap items-center gap-3 mt-3">
              <!-- Priority -->
              <span
                class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium"
                :class="getPriorityColor(task.priority)"
              >
                {{ getPriorityLabel(task.priority) }}
              </span>

              <!-- Deadline -->
              <span
                v-if="task.deadline"
                class="text-xs flex items-center"
                :class="{
                  'text-red-600': deadlineStatus === 'overdue',
                  'text-yellow-600': deadlineStatus === 'upcoming',
                  'text-gray-500': !deadlineStatus
                }"
              >
                <Calendar class="w-3 h-3 mr-1" />
                {{ formatDate(task.deadline) }}
              </span>

              <!-- Created -->
              <span class="text-xs text-gray-500 flex items-center">
                <Clock class="w-3 h-3 mr-1" />
                {{ fromNow(task.createdAt) }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- Actions -->
      <div class="flex items-center space-x-2 ml-4">
        <button
          @click="emit('edit', task)"
          class="p-2 text-gray-400 hover:text-primary-600 hover:bg-primary-50 rounded-lg transition-colors"
          title="Edit"
        >
          <Edit class="w-4 h-4" />
        </button>
        <button
          @click="emit('delete', task)"
          class="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
          title="Delete"
        >
          <Trash2 class="w-4 h-4" />
        </button>
      </div>
    </div>
  </div>
</template>