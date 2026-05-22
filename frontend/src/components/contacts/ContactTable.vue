<template>
  <DataTable
    :value="contacts"
    :loading="loading"
    v-model:selection="localSelection"
    paginator
    :rows="10"
    :rows-per-page-options="[5, 10, 25, 50]"
    responsive-layout="scroll"
    striped-rows
    data-key="id"
    empty-message="Nenhum contato encontrado."
    class="contact-table"
  >
    <!-- Checkbox column -->
    <Column selection-mode="multiple" style="width: 3rem; flex-shrink: 0" />

    <Column field="name" header="Nome" style="min-width: 200px">
      <template #body="{ data }">
        <div class="contact-name">
          <Avatar :label="getInitials(data)" shape="circle" class="contact-avatar" />
          <div class="name-block">
            <span class="full-name">{{ displayName(data) }}</span>
          </div>
        </div>
      </template>
    </Column>

    <Column field="phone" header="Telefone" sortable style="min-width: 160px">
      <template #body="{ data }">
        <span class="phone-badge">
          <i class="pi pi-phone" />
          {{ data.phone }}
        </span>
      </template>
    </Column>

    <Column field="email" header="E-mail" sortable style="min-width: 200px">
      <template #body="{ data }">
        <span v-if="data.email" class="email-cell">
          <i class="pi pi-envelope" />
          {{ data.email }}
        </span>
        <Tag v-else severity="secondary" value="Não informado" rounded />
      </template>
    </Column>

    <Column field="createdAt" header="Criado em" sortable style="min-width: 130px">
      <template #body="{ data }">
        {{ formatDate(data.createdAt) }}
      </template>
    </Column>

    <Column header="Ações" style="min-width: 100px; text-align: center">
      <template #body="{ data }">
        <div class="action-buttons">
          <Button
            icon="pi pi-pencil"
            rounded text severity="info" size="small"
            v-tooltip.top="'Editar'"
            @click="$emit('edit', data)"
          />
          <Button
            icon="pi pi-trash"
            rounded text severity="danger" size="small"
            v-tooltip.top="'Excluir'"
            @click="$emit('delete', data)"
          />
        </div>
      </template>
    </Column>
  </DataTable>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Button from 'primevue/button'
import Avatar from 'primevue/avatar'
import Tag from 'primevue/tag'
import type { Contact } from '@/types/contact'

const props = defineProps<{
  contacts: Contact[]
  loading: boolean
  selection?: Contact[]
  sortMode?: 'name' | 'lastName'
}>()

const emit = defineEmits<{
  (e: 'edit', contact: Contact): void
  (e: 'delete', contact: Contact): void
  (e: 'update:selection', value: Contact[]): void
}>()

const localSelection = computed({
  get: () => props.selection ?? [],
  set: (val) => emit('update:selection', val),
})

function displayName(contact: Contact): string {
  if (!contact.lastName) return contact.name
  return props.sortMode === 'lastName'
    ? `${contact.lastName}, ${contact.name}`
    : `${contact.name} ${contact.lastName}`
}

function getInitials(contact: Contact): string {
  const first = contact.name[0] ?? ''
  const last = contact.lastName?.[0] ?? ''
  return (first + last).toUpperCase()
}

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString('pt-BR')
}
</script>

<style scoped>
.contact-table {
  border-radius: 8px;
  overflow: hidden;
}

.contact-name {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.contact-avatar {
  width: 2rem;
  height: 2rem;
  font-size: 0.75rem;
  background: var(--p-primary-100);
  color: var(--p-primary-700);
  font-weight: 700;
  flex-shrink: 0;
}

.name-block { display: flex; flex-direction: column; }
.full-name { font-weight: 500; }

.phone-badge {
  display: inline-flex;
  align-items: center;
  gap: 0.4rem;
  font-family: monospace;
  font-size: 0.875rem;
}

.email-cell {
  display: inline-flex;
  align-items: center;
  gap: 0.4rem;
  color: var(--p-primary-600);
  font-size: 0.875rem;
}

.action-buttons {
  display: flex;
  justify-content: center;
  gap: 0.25rem;
}
</style>
