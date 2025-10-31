import api from './api'
import type { Task, TaskCreateDto, TaskUpdateDto, PagedResult, ApiResponse, TaskFilters } from '@/types'

export const taskService = {
  async getTasks(filters: TaskFilters): Promise<PagedResult<Task>> {
    const params: any = {
      page: filters.page,
      pageSize: filters.pageSize,
      sortDesc: filters.sortDesc
    }
    
    if (filters.completed !== undefined) {
      params.completed = filters.completed
    }
    
    if (filters.sortBy) {
      params.sortBy = filters.sortBy
    }

    const response = await api.get<ApiResponse<PagedResult<Task>>>('/tasks', { params })
    return response.data.data!
  },

  async getTaskById(id: string): Promise<Task> {
    const response = await api.get<ApiResponse<Task>>(`/tasks/${id}`)
    return response.data.data!
  },

  async createTask(data: TaskCreateDto): Promise<Task> {
    const response = await api.post<ApiResponse<Task>>('/tasks', data)
    return response.data.data!
  },

  async updateTask(id: string, data: TaskUpdateDto): Promise<Task> {
    const response = await api.put<ApiResponse<Task>>(`/tasks/${id}`, data)
    return response.data.data!
  },

  async deleteTask(id: string): Promise<boolean> {
    const response = await api.delete<ApiResponse<boolean>>(`/tasks/${id}`)
    return response.data.data!
  },

  async getAllTasks(): Promise<Task[]> {
    const response = await api.get<ApiResponse<Task[]>>('/tasks/all')
    return response.data.data!
  }
}
