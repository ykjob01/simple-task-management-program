<script setup lang="ts">
import { ref } from 'vue'
import { Filter, X } from 'lucide-vue-next'

const emit = defineEmits<{
  filter: [filters: {
    completed?: boolean
    sortBy: string
    sortDesc: boolean
  }]
  reset: []
}>()

const showFilters = ref(false)
const completed = ref<boolean | undefined>(undefined)
const sortBy = ref('createdAt')
const sortDesc = ref(true)

function applyFilters() {
  emit('filter', {
    completed: completed.value,
    sortBy: sortBy.value,
    sortDesc: sortDesc.value
  })
  showFilters.value = false
}

function resetFilters() {
  completed.value = undefined
  sortBy.value = 'createdAt'
  sortDesc.value = true
  emit('reset')
  showFilters.value = false
}
</script>

<template>
  <div class="relative">
    <button
      @click="showFilters = !showFilters"
      class="btn-secondary flex items-center space-x-2"
    >
      <Filter class="w-4 h-4" />
      <span>Filters</span>
    </button>

    <div
      v-if="showFilters"
      class="absolute right-0 mt-2 w-80 bg-white rounded-lg shadow-lg border border-gray-200 p-4 z-10"
    >
      <div class="flex justify-between items-center mb-4">
        <h3 class="font-semibold text-gray-900">Filters</h3>
        <button @click="showFilters = false" class="text-gray-400 hover:text-gray-600">
          <X class="w-5 h-5" />
        </button>
      </div>

      <div class="space-y-4">
        <!-- Status Filter -->
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-2">Status</label>
          <select v-model="completed" class="input">
            <option :value="undefined">All</option>
            <option :value="false">Active</option>
            <option :value="true">Completed</option>
          </select>
        </div>

        <!-- Sort By -->
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-2">Sort By</label>
          <select v-model="sortBy" class="input">
            <option value="createdAt">Created Date</option>
            <option value="deadline">Deadline</option>
            <option value="priority">Priority</option>
            <option value="title">Title</option>
          </select>
        </div>

        <!-- Sort Direction -->
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-2">Order</label>
          <select v-model="sortDesc" class="input">
            <option :value="false">Ascending</option>
            <option :value="true">Descending</option>
          </select>
        </div>

        <!-- Actions -->
        <div class="flex space-x-2 pt-2">
          <button @click="applyFilters" class="btn-primary flex-1">Apply</button>
          <button @click="resetFilters" class="btn-secondary flex-1">Reset</button>
        </div>
      </div>
    </div>
  </div>
</template>