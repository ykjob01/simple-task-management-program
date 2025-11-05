import axios, { type AxiosInstance, type AxiosError } from 'axios'
import { useAuthStore } from '@//stores/auth'
import { useToast } from 'vue-toastification'

const toast = useToast()

const api: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5001/api',
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor - add JWT token
api.interceptors.request.use(
  (config) => {
    const authStore = useAuthStore()
    if (authStore.token) {
      config.headers.Authorization = `Bearer ${authStore.token}`
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// Response interceptor - handle errors
api.interceptors.response.use(
  (response) => response,
  (error: AxiosError<any>) => {
    if (error.response) {
      const status = error.response.status
      const message = (error.response.data as any)?.message || 'An error occurred'
      const url = (error.config?.url || '').toString()

      if (status === 401) {
        const authStore = useAuthStore()
        authStore.logout()
        toast.error('Session expired. Please login again.')
      } else if (status === 403) {
        toast.error('You do not have permission to perform this action.')
      } else if (status >= 500) {
        // Special-case login endpoint returning 500 for invalid creds
        if (url.includes('/auth/login')) {
          toast.error('Invalid username or password')
        } else {
          toast.error('Server error. Please try again later.')
        }
      } else {
        toast.error(message)
      }
    } else if (error.request) {
      toast.error('Network error. Please check your connection.')
    }

    return Promise.reject(error)
  }
)

export default api