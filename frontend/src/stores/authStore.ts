import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { AuthResponse, LoginPayload, RegisterPayload } from '@/types/auth'
import { authService } from '@/services/authService'

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem('agenda_token'))
  const user = ref<{ username: string; email: string } | null>(
    JSON.parse(localStorage.getItem('agenda_user') || 'null'),
  )
  const loading = ref(false)
  const error = ref<string | null>(null)

  const isAuthenticated = computed(() => !!token.value)

  function persist(response: AuthResponse) {
    token.value = response.token
    user.value = { username: response.username, email: response.email }
    localStorage.setItem('agenda_token', response.token)
    localStorage.setItem('agenda_user', JSON.stringify(user.value))
  }

  async function login(payload: LoginPayload) {
    loading.value = true
    error.value = null
    try {
      const response = await authService.login(payload)
      persist(response)
    } catch (err: unknown) {
      error.value = extractError(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function register(payload: RegisterPayload) {
    loading.value = true
    error.value = null
    try {
      const response = await authService.register(payload)
      persist(response)
    } catch (err: unknown) {
      error.value = extractError(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function socialLogin(provider: string, token: string) {
    loading.value = true
    error.value = null
    try {
      const response = await authService.socialLogin(provider, token)
      persist(response)
    } catch (err: unknown) {
      error.value = extractError(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  function logout() {
    token.value = null
    user.value = null
    localStorage.removeItem('agenda_token')
    localStorage.removeItem('agenda_user')
  }

  return { token, user, loading, error, isAuthenticated, login, register, socialLogin, logout }
})

function extractError(err: unknown): string {
  if (err && typeof err === 'object' && 'response' in err) {
    const response = (err as { response?: { data?: { message?: string; errors?: Record<string, string[]> } } }).response
    if (response?.data?.message) return response.data.message
    if (response?.data?.errors) {
      return Object.values(response.data.errors).flat().join('; ')
    }
  }
  return 'Ocorreu um erro inesperado.'
}
