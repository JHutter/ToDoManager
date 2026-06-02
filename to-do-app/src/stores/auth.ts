import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import axios from 'axios'

export interface LoginCredentials {
  email: string
  password: string
}

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem(import.meta.env.VITE_LOCALSTORAGE_AUTH_TOKEN_KEY) || null)
  const loginUrl = import.meta.env.VITE_TODO_API_URL + '/' + import.meta.env.VITE_LOGIN_PATH
  const registerUrl = import.meta.env.VITE_TODO_API_URL + '/' + import.meta.env.VITE_REGISTER_PATH

  const isAuthenticated = computed(() => !!token.value)

  async function login(credentials: LoginCredentials) {
    try {
      const response = await axios.post(loginUrl, credentials)
      token.value = response.data.accessToken

      localStorage.setItem(import.meta.env.VITE_LOCALSTORAGE_AUTH_TOKEN_KEY, response.data.accessToken)
      axios.defaults.headers.common['Authorization'] = `Bearer ${token.value}`
    } catch (error) {
      console.error('Login failed', error)
      throw error
    }
  }

  async function register(credentials: LoginCredentials) {
    try {
      const response = await axios.post(registerUrl, credentials)
      token.value = response.data.accessToken

      localStorage.setItem(import.meta.env.VITE_LOCALSTORAGE_AUTH_TOKEN_KEY, response.data.accessToken)
      axios.defaults.headers.common['Authorization'] = `Bearer ${token.value}`
    } catch (error) {
      console.error('Registration failed', error)
      throw error
    }
  }

  function logout() {
    token.value = null
    localStorage.removeItem(import.meta.env.VITE_LOCALSTORAGE_AUTH_TOKEN_KEY)
    delete axios.defaults.headers.common['Authorization']
  }

  return {
    token,
    isAuthenticated,
    login,
    register,
    logout
  }
})
