import api from './api'
import type { LoginDto, RegisterDto, AuthResponse, ApiResponse } from '@/types'

export const authService = {
  async login(credentials: LoginDto): Promise<AuthResponse> {
    const response = await api.post<ApiResponse<AuthResponse>>('/auth/login', credentials)
    return response.data.data!
  },

  async register(data: RegisterDto): Promise<AuthResponse> {
    const response = await api.post<ApiResponse<AuthResponse>>('/auth/register', data)
    return response.data.data!
  }
}