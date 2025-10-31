export interface User {
  id: string
  username: string
  email: string
  role: string
}

export interface LoginDto {
  username: string
  password: string
}

export interface RegisterDto {
  username: string
  email: string
  password: string
}

export interface AuthResponse {
  token: string
  username: string
  email: string
  role: string
}

export interface Task {
  id: string
  title: string
  description: string | null
  createdAt: string
  deadline: string | null
  completed: boolean
  priority: number
  userId: string
  username: string
}

export interface TaskCreateDto {
  title: string
  description: string | null
  deadline: string | null
  priority: number
}

export interface TaskUpdateDto {
  title: string
  description: string | null
  deadline: string | null
  priority: number
  completed: boolean
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface ApiResponse<T> {
  success: boolean
  message: string | null
  data: T | null
  errors: string[] | null
}

export enum Priority {
  Low = 0,
  Medium = 1,
  High = 2
}

export interface TaskFilters {
  page: number
  pageSize: number
  completed?: boolean
  sortBy?: string
  sortDesc: boolean
}