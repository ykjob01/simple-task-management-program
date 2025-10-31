<script setup lang="ts">
import { computed } from 'vue'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'

const props = defineProps<{
  currentPage: number
  totalPages: number
  totalCount: number
}>()

const emit = defineEmits<{
  'page-change': [page: number]
}>()

const pages = computed(() => {
  const pages: number[] = []
  const start = Math.max(1, props.currentPage - 2)
  const end = Math.min(props.totalPages, props.currentPage + 2)

  for (let i = start; i <= end; i++) {
    pages.push(i)
  }

  return pages
})

const hasPrev = computed(() => props.currentPage > 1)
const hasNext = computed(() => props.currentPage < props.totalPages)
</script>

<template>
  <div class="flex items-center justify-between border-t border-gray-200 bg-white px-4 py-3 sm:px-6 rounded-b-lg">
    <div class="flex flex-1 justify-between sm:hidden">
      <button
        @click="emit('page-change', currentPage - 1)"
        :disabled="!hasPrev"
        class="btn-secondary"
        :class="{ 'opacity-50 cursor-not-allowed': !hasPrev }"
      >
        Previous
      </button>
      <button
        @click="emit('page-change', currentPage + 1)"
        :disabled="!hasNext"
        class="btn-secondary"
        :class="{ 'opacity-50 cursor-not-allowed': !hasNext }"
      >
        Next
      </button>
    </div>
    <div class="hidden sm:flex sm:flex-1 sm:items-center sm:justify-between">
      <div>
        <p class="text-sm text-gray-700">
          Showing
          <span class="font-medium">{{ (currentPage - 1) * 10 + 1 }}</span>
          to
          <span class="font-medium">{{ Math.min(currentPage * 10, totalCount) }}</span>
          of
          <span class="font-medium">{{ totalCount }}</span>
          results
        </p>
      </div>
      <div>
        <nav class="isolate inline-flex -space-x-px rounded-md shadow-sm" aria-label="Pagination">
          <button
            @click="emit('page-change', currentPage - 1)"
            :disabled="!hasPrev"
            class="relative inline-flex items-center rounded-l-md px-2 py-2 text-gray-400 ring-1 ring-inset ring-gray-300 hover:bg-gray-50 focus:z-20 focus:outline-offset-0"
            :class="{ 'opacity-50 cursor-not-allowed': !hasPrev }"
          >
            <ChevronLeft class="h-5 w-5" />
          </button>

          <button
            v-for="page in pages"
            :key="page"
            @click="emit('page-change', page)"
            class="relative inline-flex items-center px-4 py-2 text-sm font-semibold ring-1 ring-inset ring-gray-300 hover:bg-gray-50 focus:z-20 focus:outline-offset-0"
            :class="{
              'z-10 bg-primary-600 text-white focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-primary-600': page === currentPage,
              'text-gray-900': page !== currentPage
            }"
          >
            {{ page }}
          </button>

          <button
            @click="emit('page-change', currentPage + 1)"
            :disabled="!hasNext"
            class="relative inline-flex items-center rounded-r-md px-2 py-2 text-gray-400 ring-1 ring-inset ring-gray-300 hover:bg-gray-50 focus:z-20 focus:outline-offset-0"
            :class="{ 'opacity-50 cursor-not-allowed': !hasNext }"
          >
            <ChevronRight class="h-5 w-5" />
          </button>
        </nav>
      </div>
    </div>
  </div>
</template>