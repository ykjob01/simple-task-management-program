import { ref } from 'vue'
import { defineStore } from 'pinia'
import { taskService } from '@/services/taskService'
import type { Task, TaskCreateDto, TaskUpdateDto, TaskFilters, PagedResult } from '@/types'
import { useToast } from 'vue-toastification'

const toast = useToast()

export const useTaskStore = defineStore('tasks', () => {
  const tasks = ref<Task[]>([])
  const currentTask = ref<Task | null>(null)
  const pagedResult = ref<PagedResult<Task> | null>(null)
  const loading = ref(false)

  const filters = ref<TaskFilters>({
    page: 1,
    pageSize: 10,
    completed: undefined,
    sortBy: 'createdAt',
    sortDesc: true
  })

  async function fetchTasks() {
    loading.value = true
    try {
      pagedResult.value = await taskService.getTasks(filters.value)
      tasks.value = pagedResult.value.items
    } catch (error) {
      console.error('Failed to fetch tasks', error)
    } finally {
      loading.value = false
    }
  }

  async function fetchTaskById(id: string) {
    loading.value = true
    try {
      currentTask.value = await taskService.getTaskById(id)
    } catch (error) {
      console.error('Failed to fetch task', error)
    } finally {
      loading.value = false
    }
  }

  async function createTask(data: TaskCreateDto) {
    try {
      await taskService.createTask(data)
      toast.success('Task created successfully!')
      await fetchTasks()
      return true
    } catch (error) {
      return false
    }
  }

  async function updateTask(id: string, data: TaskUpdateDto) {
    try {
      await taskService.updateTask(id, data)
      toast.success('Task updated successfully!')
      await fetchTasks()
      return true
    } catch (error) {
      return false
    }
  }

  async function deleteTask(id: string) {
    try {
      await taskService.deleteTask(id)
      toast.success('Task deleted successfully!')
      await fetchTasks()
      return true
    } catch (error) {
      return false
    }
  }

  async function toggleComplete(task: Task) {
    const updated: TaskUpdateDto = {
      title: task.title,
      description: task.description,
      deadline: task.deadline,
      priority: task.priority,
      completed: !task.completed
    }
    return await updateTask(task.id, updated)
  }

  function setFilters(newFilters: Partial<TaskFilters>) {
    filters.value = { ...filters.value, ...newFilters }
  }

  function resetFilters() {
    filters.value = {
      page: 1,
      pageSize: 10,
      completed: undefined,
      sortBy: 'createdAt',
      sortDesc: true
    }
  }

  return {
    tasks,
    currentTask,
    pagedResult,
    loading,
    filters,
    fetchTasks,
    fetchTaskById,
    createTask,
    updateTask,
    deleteTask,
    toggleComplete,
    setFilters,
    resetFilters
  }
})