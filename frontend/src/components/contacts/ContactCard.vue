<template>
  <Card class="contact-card">
    <template #header>
      <div class="card-header">
        <Avatar :label="initials" shape="circle" size="large" class="card-avatar" />
        <div class="card-actions">
          <Button icon="pi pi-pencil" rounded text severity="info" size="small" @click="$emit('edit', contact)" />
          <Button icon="pi pi-trash" rounded text severity="danger" size="small" @click="$emit('delete', contact)" />
        </div>
      </div>
    </template>
    <template #title>{{ displayName }}</template>
    <template #content>
      <div class="card-info">
        <div class="info-row">
          <i class="pi pi-phone" />
          <span>{{ contact.phone }}</span>
        </div>
        <div v-if="contact.email" class="info-row">
          <i class="pi pi-envelope" />
          <span>{{ contact.email }}</span>
        </div>
        <div v-else class="info-row muted">
          <i class="pi pi-envelope" />
          <span>E-mail não informado</span>
        </div>
      </div>
    </template>
  </Card>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import Card from 'primevue/card'
import Avatar from 'primevue/avatar'
import Button from 'primevue/button'
import type { Contact } from '@/types/contact'

const props = defineProps<{
  contact: Contact
  sortMode?: 'name' | 'lastName'
}>()
defineEmits<{
  (e: 'edit', contact: Contact): void
  (e: 'delete', contact: Contact): void
}>()

const initials = computed(() => {
  const first = props.contact.name[0] ?? ''
  const last = props.contact.lastName?.[0] ?? ''
  return (first + last).toUpperCase()
})

const displayName = computed(() => {
  if (!props.contact.lastName) return props.contact.name
  return props.sortMode === 'lastName'
    ? `${props.contact.lastName}, ${props.contact.name}`
    : `${props.contact.name} ${props.contact.lastName}`
})
</script>

<style scoped>
.contact-card {
  transition: box-shadow 0.2s;
}
.contact-card:hover {
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.12);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  padding: 1rem 1rem 0;
}

.card-avatar {
  background: var(--p-primary-100);
  color: var(--p-primary-700);
  font-weight: 700;
}

.card-actions {
  display: flex;
  gap: 0.25rem;
}

.card-info {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  margin-top: 0.5rem;
}

.info-row {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 0.875rem;
  color: var(--p-text-color);
}

.info-row.muted {
  color: var(--p-text-muted-color);
}
</style>
