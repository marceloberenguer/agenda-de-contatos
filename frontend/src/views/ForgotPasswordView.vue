<template>
  <div class="login-page">
    <div class="login-container">
      <div class="login-brand">
        <i class="pi pi-address-book login-icon" />
        <h1>Agenda de Contatos</h1>
        <p>Redefinição de senha</p>
      </div>

      <Card class="login-card">
        <template #title>
          <div class="card-title">Esqueci minha senha</div>
        </template>
        <template #content>
          <div v-if="sent" class="success-state">
            <i class="pi pi-check-circle success-icon" />
            <h3>E-mail enviado!</h3>
            <p>
              Se <strong>{{ email }}</strong> estiver cadastrado, você receberá um link para
              redefinir sua senha. Verifique também a caixa de spam.
            </p>
            <Button label="Voltar ao login" icon="pi pi-arrow-left" link @click="router.push('/login')" />
          </div>

          <form v-else @submit.prevent="handleSubmit" class="login-form">
            <p class="hint-text">
              Informe seu e-mail cadastrado e enviaremos um link para redefinir sua senha.
            </p>

            <div class="field">
              <label for="email">E-mail</label>
              <InputText
                id="email"
                v-model="email"
                type="email"
                placeholder="email@exemplo.com"
                :invalid="!!error"
                :disabled="loading"
                fluid
                autofocus
              />
              <small v-if="error" class="p-error">{{ error }}</small>
            </div>

            <Button
              type="submit"
              label="Enviar link de redefinição"
              icon="pi pi-send"
              :loading="loading"
              fluid
            />

            <Button label="Voltar ao login" icon="pi pi-arrow-left" link fluid @click="router.push('/login')" />
          </form>
        </template>
      </Card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import Card from 'primevue/card'
import InputText from 'primevue/inputtext'
import Button from 'primevue/button'
import { authService } from '@/services/authService'

const router = useRouter()
const email = ref('')
const loading = ref(false)
const error = ref('')
const sent = ref(false)

async function handleSubmit() {
  error.value = ''
  if (!email.value.trim()) { error.value = 'E-mail é obrigatório.'; return }
  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) { error.value = 'E-mail inválido.'; return }

  loading.value = true
  try {
    await authService.forgotPassword(email.value.trim())
    sent.value = true
  } catch {
    // Por segurança, mesmo com erro mostramos sucesso (não revelar se e-mail existe)
    sent.value = true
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
.hint-text { color: var(--p-text-muted-color); font-size: 0.875rem; line-height: 1.5; }
.success-state { display: flex; flex-direction: column; align-items: center; gap: 1rem; padding: 1rem 0; text-align: center; }
.success-icon { font-size: 3.5rem; color: var(--p-primary-500); }
.success-state h3 { font-size: 1.25rem; font-weight: 700; color: var(--p-text-color); }
.success-state p { color: var(--p-text-muted-color); line-height: 1.6; }
</style>
