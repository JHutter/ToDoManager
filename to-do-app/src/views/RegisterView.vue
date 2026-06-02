<template>
  <div class="login-box">
    <h2>Account Login</h2>
    <form @submit.prevent="handleRegister">
      <div class="input-group">
        <label>Email:</label>
        <input v-model="email" type="text" placeholder="" required />
      </div>
      <div class="input-group">
        <label>Password:</label>
        <input v-model="password" type="password" placeholder="" required />
      </div>
      <p v-if="errorMessage" class="error">{{ errorMessage }}</p>
      <button type="submit" class="btn-submit">Login</button>
    </form>
  </div>
</template>

<script setup lang="ts">
  import { ref } from 'vue'
  import { useRouter } from 'vue-router'
  import { useAuthStore } from '@/stores/auth'

  const router = useRouter()
  const authStore = useAuthStore()
  const email = ref('')
  const password = ref('')
  const errorMessage = ref('')

    const handleRegister = async () => {
        try {
          await authStore.register({
            email: email.value,
            password: password.value})

            router.push('/dashboard')

        } catch (error) {
          if (error instanceof Error) {
            errorMessage.value = error.message || 'Server connection failed.'
          }
          else {
            errorMessage.value = String(error);
          }
        }
    }</script>
