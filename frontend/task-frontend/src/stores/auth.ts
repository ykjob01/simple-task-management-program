import { ref, computed } from 'vue'
import { defineStore } from 'pinia'
import { authService } from '@/services/authService'
import type { LoginDto, RegisterDto, User } from '@/types'
import { useToast } from 'vue-toastification'

const toast = useToast()

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem('token'))
  const user = ref<User | null>(null)

  const isAuthenticated = computed(() => !!token.value)
  const isAdmin = computed(() => user.value?.role === 'ADMIN')

  // Initialize user from token
  function initUser() {
  if (!token.value) return;

  try {
    const payload = JSON.parse(atob(token.value.split('.')[1] ?? ''))

    user.value = {
      id: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ?? '',
      username: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name']
                || localStorage.getItem('username')
                || '',
      email: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress']
             || localStorage.getItem('email')
             || '',
      role: payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
            || localStorage.getItem('role')
            || 'USER'
    }
  } catch (error) {
    console.error('Failed to parse token', error)
    logout()
  }
}




  async function login(credentials: LoginDto) {
    try {
      const response = await authService.login(credentials)
      token.value = response.token
      localStorage.setItem('token', response.token)
      localStorage.setItem('role', response.role)
      localStorage.setItem('username', response.username)
      localStorage.setItem('email', response.email)
      
      user.value = {
        id: '',
        username: response.username,
        email: response.email,
        role: response.role
      }
      
      initUser()
      toast.success('Login successful!')
      return true
    } catch (error) {
      return false
    }
  }

  async function register(data: RegisterDto) {
    try {
      const response = await authService.register(data)
      token.value = response.token
      localStorage.setItem('token', response.token)
      localStorage.setItem('role', response.role)
      localStorage.setItem('username', response.username)
      localStorage.setItem('email', response.email)
      
      user.value = {
        id: '',
        username: response.username,
        email: response.email,
        role: response.role
      }
      
      initUser()
      toast.success('Registration successful!')
      return true
    } catch (error) {
      return false
    }
  }

  function logout() {
  token.value = null
  user.value = null
  localStorage.removeItem('token')
  localStorage.removeItem('role')
  toast.info('Logged out')
}

  return {
    token,
    user,
    isAuthenticated,
    isAdmin,
    login,
    register,
    logout,
    initUser
  }
})