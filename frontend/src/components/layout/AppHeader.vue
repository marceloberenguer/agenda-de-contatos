<template>
  <header class="app-header">
    <div class="header-content">
      <div class="brand">
        <i class="pi pi-address-book" style="font-size: 1.5rem" />
        <span class="brand-name">Agenda de Contatos</span>
      </div>
      <div class="header-actions">
        <span class="user-info">
          <i class="pi pi-user" />
          {{ auth.user?.username }}
        </span>
        <Button
          label="Sair"
          icon="pi pi-sign-out"
          severity="secondary"
          text
          size="small"
          @click="handleLogout"
        />
      </div>
    </div>
  </header>
</template>

<script setup lang="ts">
import Button from 'primevue/button'
import { useAuthStore } from '@/stores/authStore'
import { useRouter } from 'vue-router'

const auth = useAuthStore()
const router = useRouter()

function handleLogout() {
  auth.logout()
  router.push('/login')
}
</script>

<style scoped>
.app-header {
  background: var(--p-primary-600);
  color: white;
  padding: 0 1.5rem;
  height: 60px;
  position: sticky;
  top: 0;
  z-index: 100;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.15);
}

.header-content {
  max-width: 1200px;
  margin: 0 auto;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.brand {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  color: white;
}

.brand-name {
  font-size: 1.25rem;
  font-weight: 700;
  letter-spacing: -0.3px;
}

.header-actions {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 0.4rem;
  font-size: 0.875rem;
  opacity: 0.9;
}
</style>
