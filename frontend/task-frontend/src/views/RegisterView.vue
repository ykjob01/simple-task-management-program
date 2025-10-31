<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { UserPlus } from 'lucide-vue-next'

const router = useRouter()
const authStore = useAuthStore()

const username = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const loading = ref(false)
const errors = ref<string[]>([])

async function handleRegister() {
  errors.value = []

  // Validation
  if (!username.value || !email.value || !password.value || !confirmPassword.value) {
    errors.value.push('Please fill in all fields')
    return
  }

  if (username.value.length < 3) {
    errors.value.push('Username must be at least 3 characters')
  }

  if (!/^[a-zA-Z0-9_]+$/.test(username.value)) {
    errors.value.push('Username can only contain letters, numbers and underscores')
  }

  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
    errors.value.push('Invalid email format')
  }

  if (password.value.length < 6) {
    errors.value.push('Password must be at least 6 characters')
  }

  if (!/[A-Z]/.test(password.value)) {
    errors.value.push('Password must contain at least one uppercase letter')
  }

  if (!/[a-z]/.test(password.value)) {
    errors.value.push('Password must contain at least one lowercase letter')
  }

  if (!/[0-9]/.test(password.value)) {
    errors.value.push('Password must contain at least one number')
  }

  if (password.value !== confirmPassword.value) {
    errors.value.push('Passwords do not match')
  }

  if (errors.value.length > 0) return

  loading.value = true
  const success = await authStore.register({
    username: username.value,
    email: email.value,
    password: password.value
  })

  loading.value = false

  if (success) {
    router.push('/tasks')
  }
}
</script>

<template>
  <div class="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
    <div class="max-w-md w-full space-y-8">
      <div>
        <div class="flex justify-center">
          <UserPlus class="w-12 h-12 text-primary-600" />
        </div>
        <h2 class="mt-6 text-center text-3xl font-extrabold text-gray-900">
          Create your account
        </h2>
        <p class="mt-2 text-center text-sm text-gray-600">
          Or
          <router-link to="/login" class="font-medium text-primary-600 hover:text-primary-500">
            sign in to existing account
          </router-link>
        </p>
      </div>

      <form class="mt-8 space-y-6" @submit.prevent="handleRegister">
        <div v-if="errors.length > 0" class="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg">
          <ul class="list-disc list-inside space-y-1">
            <li v-for="(error, index) in errors" :key="index">{{ error }}</li>
          </ul>
        </div>

        <div class="space-y-4">
          <div>
            <label for="username" class="block text-sm font-medium text-gray-700">Username</label>
            <input
              id="username"
              v-model="username"
              type="text"
              required
              class="input mt-1"
              placeholder="Choose a username"
            />
          </div>

          <div>
            <label for="email" class="block text-sm font-medium text-gray-700">Email</label>
            <input
              id="email"
              v-model="email"
              type="email"
              required
              class="input mt-1"
              placeholder="your@email.com"
            />
          </div>

          <div>
            <label for="password" class="block text-sm font-medium text-gray-700">Password</label>
            <input
              id="password"
              v-model="password"
              type="password"
              required
              class="input mt-1"
              placeholder="Create a password"
            />
          </div>

          <div>
            <label for="confirmPassword" class="block text-sm font-medium text-gray-700">Confirm Password</label>
            <input
              id="confirmPassword"
              v-model="confirmPassword"
              type="password"
              required
              class="input mt-1"
              placeholder="Confirm your password"
            />
          </div>
        </div>

        <button
          type="submit"
          :disabled="loading"
          class="w-full btn-primary"
          :class="{ 'opacity-50 cursor-not-allowed': loading }"
        >
          <span v-if="loading">Creating account...</span>
          <span v-else>Create account</span>
        </button>
      </form>
    </div>
  </div>
</template>