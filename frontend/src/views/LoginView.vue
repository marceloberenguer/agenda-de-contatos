<template>
  <div class="login-page">
    <div class="login-container">
      <div class="login-brand">
        <i class="pi pi-address-book login-icon" />
        <h1>Agenda de Contatos</h1>
        <p>Gerencie seus contatos de forma simples e eficiente</p>
      </div>

      <Card class="login-card">
        <template #title>
          <div class="card-title">{{ isRegister ? 'Criar conta' : 'Entrar' }}</div>
        </template>
        <template #content>
          <form @submit.prevent="handleSubmit" class="login-form">
            <div v-if="isRegister" class="field">
              <label for="username">Username</label>
              <InputText id="username" v-model="form.username" placeholder="seu_username" :invalid="!!errors.username" fluid />
              <small v-if="errors.username" class="p-error">{{ errors.username }}</small>
            </div>

            <div class="field">
              <label for="email">E-mail</label>
              <InputText id="email" v-model="form.email" type="email" placeholder="email@exemplo.com" :invalid="!!errors.email" fluid />
              <small v-if="errors.email" class="p-error">{{ errors.email }}</small>
            </div>

            <div class="field">
              <label for="password">Senha</label>
              <Password id="password" v-model="form.password" placeholder="••••••••" :feedback="isRegister" toggle-mask :invalid="!!errors.password" fluid />
              <small v-if="errors.password" class="p-error">{{ errors.password }}</small>
            </div>

            <Message v-if="authError" severity="error" :closable="false">{{ authError }}</Message>

            <Button
              type="submit"
              :label="isRegister ? 'Criar conta' : 'Entrar'"
              :icon="isRegister ? 'pi pi-user-plus' : 'pi pi-sign-in'"
              :loading="auth.loading"
              fluid
            />

            <div v-if="!isRegister" class="forgot-link">
              <Button label="Esqueci minha senha" link size="small" @click="router.push('/forgot-password')" />
            </div>

            <Divider />

            <!-- Social login buttons -->
            <div v-if="!isRegister" class="social-buttons">
              <button
                class="social-btn google-btn"
                :disabled="!!socialLoading"
                type="button"
                @click="loginWithGoogle"
              >
                <span v-if="socialLoading === 'google'" class="pi pi-spin pi-spinner social-spinner" />
                <svg v-else class="social-icon" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                  <path d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z" fill="#4285F4"/>
                  <path d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z" fill="#34A853"/>
                  <path d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z" fill="#FBBC05"/>
                  <path d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z" fill="#EA4335"/>
                </svg>
                <span>Entrar com Google</span>
              </button>

              <button
                class="social-btn facebook-btn"
                :disabled="!!socialLoading"
                type="button"
                @click="loginWithFacebook"
              >
                <span v-if="socialLoading === 'facebook'" class="pi pi-spin pi-spinner social-spinner" />
                <svg v-else class="social-icon" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                  <path d="M24 12.073c0-6.627-5.373-12-12-12s-12 5.373-12 12c0 5.99 4.388 10.954 10.125 11.854v-8.385H7.078v-3.47h3.047V9.43c0-3.007 1.792-4.669 4.533-4.669 1.312 0 2.686.235 2.686.235v2.953H15.83c-1.491 0-1.956.925-1.956 1.874v2.25h3.328l-.532 3.47h-2.796v8.385C19.612 23.027 24 18.062 24 12.073z" fill="#1877F2"/>
                </svg>
                <span>Entrar com Facebook</span>
              </button>
            </div>

            <Divider />

            <Button
              :label="isRegister ? 'Já tenho conta' : 'Criar conta'"
              link fluid
              @click="toggleMode"
            />
          </form>
        </template>
      </Card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import Card from 'primevue/card'
import InputText from 'primevue/inputtext'
import Password from 'primevue/password'
import Button from 'primevue/button'
import Message from 'primevue/message'
import Divider from 'primevue/divider'
import { useToast } from 'primevue/usetoast'
import { useAuthStore } from '@/stores/authStore'

declare global {
  interface Window {
    google?: {
      accounts: {
        id: {
          initialize(config: object): void
          prompt(): void
          cancel(): void
        }
        oauth2: {
          initTokenClient(config: object): { requestAccessToken(): void }
        }
      }
    }
    FB?: {
      init(config: object): void
      login(callback: (r: { authResponse?: { accessToken: string } }) => void, opts: object): void
    }
    fbAsyncInit?: () => void
  }
}

const auth = useAuthStore()
const router = useRouter()
const toast = useToast()

const googleClientId = import.meta.env.VITE_GOOGLE_CLIENT_ID as string
const facebookAppId = import.meta.env.VITE_FACEBOOK_APP_ID as string

const isRegister = ref(false)
const authError = ref('')
const socialLoading = ref<'google' | 'facebook' | null>(null)

const form = ref({ username: '', email: '', password: '' })
const errors = ref<{ username?: string; email?: string; password?: string }>({})

/* ── Social login ─────────────────────────────────────── */
onMounted(() => {
  // Google Sign-In via One Tap / popup
  if (googleClientId) {
    const tryInit = () => {
      if (window.google) {
        window.google.accounts.id.initialize({
          client_id: googleClientId,
          callback: handleGoogleCredential,
          auto_select: false,
          cancel_on_tap_outside: true,
        })
      } else {
        setTimeout(tryInit, 300)
      }
    }
    tryInit()
  }

  // Facebook SDK — load dynamically
  if (facebookAppId) {
    window.fbAsyncInit = () => {
      window.FB!.init({ appId: facebookAppId, version: 'v18.0', xfbml: false, cookie: false })
    }
    if (!document.getElementById('fb-sdk')) {
      const s = document.createElement('script')
      s.id = 'fb-sdk'
      s.src = 'https://connect.facebook.net/pt_BR/sdk.js'
      s.async = true
      document.head.appendChild(s)
    }
  }
})

async function handleGoogleCredential(response: { credential: string }) {
  socialLoading.value = 'google'
  authError.value = ''
  try {
    await auth.socialLogin('google', response.credential)
    router.push('/')
  } catch {
    authError.value = auth.error || 'Erro ao autenticar com Google.'
  } finally {
    socialLoading.value = null
  }
}

function loginWithGoogle() {
  if (!googleClientId) {
    toast.add({ severity: 'warn', summary: 'Não configurado', detail: 'Login com Google não está habilitado neste ambiente. Configure VITE_GOOGLE_CLIENT_ID.', life: 5000 })
    return
  }
  if (!window.google) {
    toast.add({ severity: 'warn', summary: 'Aguarde', detail: 'SDK do Google ainda está carregando, tente novamente em instantes.', life: 4000 })
    return
  }
  window.google.accounts.id.initialize({
    client_id: googleClientId,
    callback: handleGoogleCredential,
    auto_select: false,
  })
  window.google.accounts.id.prompt()
}

function loginWithFacebook() {
  if (!facebookAppId) {
    toast.add({ severity: 'warn', summary: 'Não configurado', detail: 'Login com Facebook não está habilitado neste ambiente. Configure VITE_FACEBOOK_APP_ID.', life: 5000 })
    return
  }
  if (!window.FB) {
    authError.value = 'SDK do Facebook ainda está carregando, tente em instantes.'
    return
  }
  window.FB.login(async (response) => {
    if (!response.authResponse) return
    socialLoading.value = 'facebook'
    authError.value = ''
    try {
      await auth.socialLogin('facebook', response.authResponse.accessToken)
      router.push('/')
    } catch {
      authError.value = auth.error || 'Erro ao autenticar com Facebook.'
    } finally {
      socialLoading.value = null
    }
  }, { scope: 'email,public_profile' })
}

/* ── Email/password login ─────────────────────────────── */
function toggleMode() {
  isRegister.value = !isRegister.value
  errors.value = {}
  authError.value = ''
  form.value = { username: '', email: '', password: '' }
}

function validate(): boolean {
  const e: typeof errors.value = {}
  if (isRegister.value && !form.value.username.trim()) e.username = 'Username é obrigatório.'
  if (!form.value.email.trim()) e.email = 'E-mail é obrigatório.'
  else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.value.email)) e.email = 'E-mail inválido.'
  if (!form.value.password) e.password = 'Senha é obrigatória.'
  else if (isRegister.value && form.value.password.length < 6) e.password = 'Senha muito curta (mín. 6).'
  errors.value = e
  return Object.keys(e).length === 0
}

async function handleSubmit() {
  authError.value = ''
  if (!validate()) return
  try {
    if (isRegister.value) {
      await auth.register({ username: form.value.username, email: form.value.email, password: form.value.password })
    } else {
      await auth.login({ email: form.value.email, password: form.value.password })
    }
    router.push('/')
  } catch {
    authError.value = auth.error || 'Credenciais inválidas.'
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

.login-container {
  width: 100%;
  max-width: 420px;
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.login-brand { text-align: center; color: white; }
.login-icon { font-size: 3rem; display: block; margin-bottom: 0.75rem; }
.login-brand h1 { font-size: 1.75rem; font-weight: 700; margin-bottom: 0.35rem; }
.login-brand p { opacity: 0.85; font-size: 0.9rem; }

.login-card { border-radius: 16px; box-shadow: 0 20px 60px rgba(0, 0, 0, 0.25); }
.card-title { font-size: 1.25rem; font-weight: 600; }

.login-form { display: flex; flex-direction: column; gap: 1.25rem; }

.field { display: flex; flex-direction: column; gap: 0.4rem; }
.field label { font-weight: 600; font-size: 0.875rem; }

.forgot-link { display: flex; justify-content: flex-end; margin-top: -0.5rem; }

/* ── Social buttons ────────────────────────────────────── */
.social-buttons {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.social-btn {
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.6rem;
  padding: 0.6rem 1rem;
  border-radius: 6px;
  border: 1px solid #dadce0;
  background: transparent;
  font-size: 0.9rem;
  font-weight: 500;
  font-family: inherit;
  cursor: pointer;
  transition: background 0.15s, border-color 0.15s;
}

.social-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.social-icon {
  width: 1.2rem;
  height: 1.2rem;
  flex-shrink: 0;
}

.social-spinner {
  font-size: 1rem;
  flex-shrink: 0;
}

.google-btn {
  color: #3c4043;
  border-color: #dadce0;
}
.google-btn:hover:not(:disabled) { background: #f8f9fa; }

.facebook-btn {
  color: #1877F2;
  border-color: #1877F2;
}
.facebook-btn:hover:not(:disabled) { background: #e7f0fd; }
</style>
