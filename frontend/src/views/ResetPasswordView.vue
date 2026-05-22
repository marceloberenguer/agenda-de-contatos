<template>
  <div class="login-page">
    <div class="login-container">
      <div class="login-brand">
        <i class="pi pi-address-book login-icon" />
        <h1>Agenda de Contatos</h1>
        <p>Criando nova senha</p>
      </div>

      <Card class="login-card">
        <template #title>
          <div class="card-title">Redefinir senha</div>
        </template>
        <template #content>
          <div v-if="!token" class="error-state">
            <i class="pi pi-exclamation-triangle error-icon" />
            <h3>Link inválido</h3>
            <p>O link de redefinição é inválido ou já foi utilizado. Solicite um novo.</p>
            <Button label="Solicitar novo link" icon="pi pi-refresh" @click="router.push('/forgot-password')" />
          </div>

          <div v-else-if="success" class="success-state">
            <i class="pi pi-check-circle success-icon" />
            <h3>Senha redefinida!</h3>
            <p>Sua senha foi atualizada com sucesso. Faça login com a nova senha.</p>
            <Button label="Ir para o login" icon="pi pi-sign-in" @click="router.push('/login')" />
          </div>

          <form v-else @submit.prevent="handleSubmit" class="login-form">
            <div class="field">
              <label for="password">Nova senha</label>
              <Password
                id="password"
                v-model="password"
                placeholder="••••••••"
                :feedback="true"
                toggle-mask
                :invalid="!!errors.password"
                :disabled="loading"
                fluid
              />
              <small v-if="errors.password" class="p-error">{{ errors.password }}</small>
            </div>

            <div class="field">
              <label for="confirm">Confirmar nova senha</label>
              <Password
                id="confirm"
                v-model="confirm"
                placeholder="••••••••"
                :feedback="false"
                toggle-mask
                :invalid="!!errors.confirm"
                :disabled="loading"
                fluid
              />
              <small v-if="errors.confirm" class="p-error">{{ errors.confirm }}</small>
            </div>

            <Message v-if="apiError" severity="error" :closable="false">{{ apiError }}</Message>

            <Button
              type="submit"
              label="Salvar nova senha"
              icon="pi pi-check"
              :loading="loading"
              fluid
            />
          </form>
        </template>
      </Card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import Card from 'primevue/card'
import Password from 'primevue/password'
import Button from 'primevue/button'
import Message from 'primevue/message'
import { authService } from '@/services/authService'

const router = useRouter()
const route = useRoute()

const token = ref('')
const password = ref('')
const confirm = ref('')
const loading = ref(false)
const success = ref(false)
const apiError = ref('')
const errors = ref<{ password?: string; confirm?: string }>({})

onMounted(() => {
  token.value = (route.query.token as string) ?? ''
})

function validate(): boolean {
  const e: typeof errors.value = {}
  if (!password.value) e.password = 'Nova senha é obrigatória.'
  else if (password.value.length < 6) e.password = 'Senha deve ter no mínimo 6 caracteres.'
  if (!confirm.value) e.confirm = 'Confirmação é obrigatória.'
  else if (password.value !== confirm.value) e.confirm = 'As senhas não coincidem.'
  errors.value = e
  return Object.keys(e).length === 0
}

async function handleSubmit() {
  apiError.value = ''
  if (!validate()) return

  loading.value = true
  try {
    await authService.resetPassword(token.value, password.value)
    success.value = true
  } catch (err: unknown) {
    if (err && typeof err === 'object' && 'response' in err) {
      const data = (err as { response?: { data?: { errors?: Record<string, string[]> } } }).response?.data
      apiError.value = Object.values(data?.errors ?? {}).flat().join(' ') || 'Token inválido ou expirado.'
    } else {
      apiError.value = 'Ocorreu um erro. Solicite um novo link.'
    }
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, var(--p-primary-700) 0%, var(--p-primary-400) 100%);
  padding: 1.5rem;
}
.login-container { width: 100%; max-width: 420px; display: flex; flex-direction: column; gap: 1.5rem; }
.login-brand { text-align: center; color: white; }
.login-icon { font-size: 3rem; display: block; margin-bottom: 0.75rem; }
.login-brand h1 { font-size: 1.75rem; font-weight: 700; margin-bottom: 0.35rem; }
.login-brand p { opacity: 0.85; font-size: 0.9rem; }
.login-card { border-radius: 16px; box-shadow: 0 20px 60px rgba(0,0,0,0.25); }
.card-title { font-size: 1.25rem; font-weight: 600; }
.login-form { display: flex; flex-direction: column; gap: 1.25rem; }
.field { display: flex; flex-direction: column; gap: 0.4rem; }
.field label { font-weight: 600; font-size: 0.875rem; }
.success-state, .error-state { display: flex; flex-direction: column; align-items: center; gap: 1rem; padding: 1rem 0; text-align: center; }
.success-icon { font-size: 3.5rem; color: var(--p-primary-500); }
.error-icon { font-size: 3.5rem; color: var(--p-yellow-500); }
.success-state h3, .error-state h3 { font-size: 1.25rem; font-weight: 700; }
.success-state p, .error-state p { color: var(--p-text-muted-color); line-height: 1.6; }
</style>
