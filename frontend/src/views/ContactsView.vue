<template>
  <div class="contacts-page">
    <AppHeader />

    <main class="page-content">
      <div class="content-wrapper">

        <!-- Page header -->
        <div class="page-header">
          <div>
            <h2 class="page-title">Meus Contatos</h2>
            <span class="contact-count">{{ filteredContacts.length }} contato(s)</span>
          </div>
          <div class="header-actions">
            <!-- Actions shown when contacts are selected -->
            <template v-if="selectedContacts.length > 0">
              <Button
                :label="`Enviar e-mail (${selectedContacts.length})`"
                icon="pi pi-envelope"
                severity="success"
                @click="sendEmail"
              />
              <Button
                label="Google Calendar"
                icon="pi pi-calendar"
                severity="info"
                @click="showCalendarDialog = true"
              />
            </template>
            <Button label="Novo Contato" icon="pi pi-plus" @click="openCreate" />
          </div>
        </div>

        <!-- Toolbar -->
        <div class="toolbar">
          <IconField>
            <InputIcon class="pi pi-search" />
            <InputText
              v-model="searchTerm"
              placeholder="Buscar por nome, telefone ou e-mail..."
              style="width: 340px"
              @keyup.enter="search"
            />
          </IconField>

          <div class="toolbar-right">
            <!-- Sort toggle -->
            <div class="sort-toggle">
              <span class="sort-label">Ordenar por:</span>
              <SelectButton
                v-model="sortMode"
                :options="sortOptions"
                option-label="label"
                option-value="value"
              />
            </div>

            <!-- View toggle -->
            <div class="view-toggle">
              <Button
                icon="pi pi-table"
                :severity="viewMode === 'table' ? 'primary' : 'secondary'"
                text rounded
                v-tooltip.bottom="'Tabela'"
                @click="viewMode = 'table'"
              />
              <Button
                icon="pi pi-th-large"
                :severity="viewMode === 'grid' ? 'primary' : 'secondary'"
                text rounded
                v-tooltip.bottom="'Cards'"
                @click="viewMode = 'grid'"
              />
            </div>
          </div>
        </div>

        <!-- Letter filter bar -->
        <div class="alphabet-bar">
          <Button
            label="Todos"
            size="small"
            :severity="letterFilter === null ? 'primary' : 'secondary'"
            :outlined="letterFilter !== null"
            class="letter-btn"
            @click="letterFilter = null"
          />
          <Button
            v-for="letter in ALPHABET"
            :key="letter"
            :label="letter"
            size="small"
            :severity="letterFilter === letter ? 'primary' : 'secondary'"
            :outlined="letterFilter !== letter"
            :class="['letter-btn', { 'no-match': !availableLetters.has(letter) }]"
            @click="letterFilter = letterFilter === letter ? null : letter"
          />
        </div>

        <!-- Content -->
        <div v-if="store.loading" class="loading-state">
          <ProgressSpinner />
          <p>Carregando contatos...</p>
        </div>

        <template v-else>
          <template v-if="viewMode === 'table'">
            <ContactTable
              :contacts="filteredContacts"
              :loading="store.loading"
              :sort-mode="sortMode"
              v-model:selection="selectedContacts"
              @edit="openEdit"
              @delete="confirmDelete"
            />
          </template>

          <div v-else class="contact-grid">
            <ContactCard
              v-for="contact in filteredContacts"
              :key="contact.id"
              :contact="contact"
              :sort-mode="sortMode"
              @edit="openEdit"
              @delete="confirmDelete"
            />
            <div v-if="filteredContacts.length === 0" class="empty-grid">
              <i class="pi pi-inbox empty-icon" />
              <p>Nenhum contato encontrado.</p>
            </div>
          </div>
        </template>
      </div>
    </main>

    <CalendarEventDialog
      :visible="showCalendarDialog"
      :contacts="selectedContacts"
      @close="showCalendarDialog = false"
    />

    <ContactForm
      :visible="showForm"
      :contact="editingContact"
      :loading="store.loading"
      :api-errors="store.error"
      @close="closeForm"
      @submit="onFormSubmit"
    />

    <ConfirmDialog group="contacts">
      <template #message="{ message }">
        <div class="confirm-content">
          <i class="pi pi-exclamation-triangle confirm-icon" />
          <span>{{ message.message }}</span>
        </div>
      </template>
    </ConfirmDialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useConfirm } from 'primevue/useconfirm'
import { useToast } from 'primevue/usetoast'
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import IconField from 'primevue/iconfield'
import InputIcon from 'primevue/inputicon'
import SelectButton from 'primevue/selectbutton'
import ProgressSpinner from 'primevue/progressspinner'
import ConfirmDialog from 'primevue/confirmdialog'
import AppHeader from '@/components/layout/AppHeader.vue'
import ContactTable from '@/components/contacts/ContactTable.vue'
import ContactCard from '@/components/contacts/ContactCard.vue'
import ContactForm from '@/components/contacts/ContactForm.vue'
import CalendarEventDialog from '@/components/contacts/CalendarEventDialog.vue'
import { useContactStore } from '@/stores/contactStore'
import type { Contact, ContactFormData } from '@/types/contact'

const store = useContactStore()
const confirm = useConfirm()
const toast = useToast()

const viewMode = ref<'table' | 'grid'>('table')
const showForm = ref(false)
const editingContact = ref<Contact | null>(null)
const searchTerm = ref('')
const selectedContacts = ref<Contact[]>([])
const showCalendarDialog = ref(false)

/* ── Sort ───────────────────────────────────────────────── */
type SortMode = 'name' | 'lastName'
const sortMode = ref<SortMode>('name')
const sortOptions = [
  { label: 'Nome', value: 'name' },
  { label: 'Sobrenome', value: 'lastName' },
]

/* ── Letter filter ──────────────────────────────────────── */
const ALPHABET = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'.split('')
const letterFilter = ref<string | null>(null)

function sortKey(c: Contact): string {
  if (sortMode.value === 'lastName') return (c.lastName ?? c.name).toLowerCase()
  return c.name.toLowerCase()
}

const availableLetters = computed(() => {
  const set = new Set<string>()
  for (const c of store.contacts) {
    const first = sortKey(c)[0]?.toUpperCase()
    if (first) set.add(first)
  }
  return set
})

const filteredContacts = computed(() => {
  let list = [...store.contacts]

  if (letterFilter.value) {
    const l = letterFilter.value.toLowerCase()
    list = list.filter(c => sortKey(c).startsWith(l))
  }

  list.sort((a, b) => sortKey(a).localeCompare(sortKey(b), 'pt-BR'))
  return list
})

/* ── E-mail to selected contacts ────────────────────────── */
function sendEmail() {
  const withEmail = selectedContacts.value.filter(c => c.email)
  if (withEmail.length === 0) {
    toast.add({ severity: 'warn', summary: 'Atenção', detail: 'Nenhum contato selecionado possui e-mail cadastrado.', life: 4000 })
    return
  }
  const emails = withEmail.map(c => c.email).join(',')
  window.location.href = `mailto:${emails}`

  const skipped = selectedContacts.value.length - withEmail.length
  if (skipped > 0) {
    toast.add({ severity: 'info', summary: 'Aviso', detail: `${skipped} contato(s) sem e-mail foram ignorados.`, life: 4000 })
  }
}

/* ── CRUD helpers ───────────────────────────────────────── */
onMounted(() => store.fetchAll())

function openCreate() {
  editingContact.value = null
  showForm.value = true
}

function openEdit(contact: Contact) {
  editingContact.value = contact
  showForm.value = true
}

function closeForm() {
  showForm.value = false
  editingContact.value = null
}

async function onFormSubmit(data: ContactFormData) {
  try {
    const payload = {
      name: data.name,
      lastName: data.lastName || null,
      phone: data.phone,
      email: data.email || null,
    }
    if (editingContact.value) {
      await store.update(editingContact.value.id, payload)
      toast.add({ severity: 'success', summary: 'Sucesso', detail: 'Contato atualizado!', life: 3000 })
    } else {
      await store.create(payload)
      toast.add({ severity: 'success', summary: 'Sucesso', detail: 'Contato criado!', life: 3000 })
    }
    closeForm()
  } catch {
    // errors displayed inside form via store.error
  }
}

function confirmDelete(contact: Contact) {
  const fullName = [contact.name, contact.lastName].filter(Boolean).join(' ')
  confirm.require({
    group: 'contacts',
    header: 'Confirmar exclusão',
    message: `Deseja remover "${fullName}"? Esta ação não pode ser desfeita.`,
    icon: 'pi pi-exclamation-triangle',
    acceptLabel: 'Excluir',
    rejectLabel: 'Cancelar',
    acceptClass: 'p-button-danger',
    accept: async () => {
      await store.remove(contact.id)
      selectedContacts.value = selectedContacts.value.filter(c => c.id !== contact.id)
      toast.add({ severity: 'info', summary: 'Removido', detail: `${fullName} foi removido.`, life: 3000 })
    },
  })
}

async function search() {
  await store.fetchAll(searchTerm.value || undefined)
  letterFilter.value = null
  selectedContacts.value = []
}
</script>

<style scoped>
.contacts-page {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background: var(--p-surface-50);
}

.page-content { flex: 1; padding: 2rem 1.5rem; }

.content-wrapper {
  max-width: 1200px;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-actions { display: flex; gap: 0.75rem; align-items: center; }

.page-title { font-size: 1.5rem; font-weight: 700; color: var(--p-text-color); }
.contact-count { font-size: 0.875rem; color: var(--p-text-muted-color); }

/* ── Toolbar ─────────────────────────────────────────── */
.toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  flex-wrap: wrap;
}

.toolbar-right {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.sort-toggle {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.sort-label {
  font-size: 0.875rem;
  color: var(--p-text-muted-color);
  white-space: nowrap;
}

.view-toggle { display: flex; gap: 0.25rem; }

/* ── Alphabet bar ────────────────────────────────────── */
.alphabet-bar {
  display: flex;
  flex-wrap: wrap;
  gap: 0.25rem;
}

.letter-btn {
  min-width: 2rem !important;
  padding: 0.25rem 0.4rem !important;
  font-size: 0.8rem !important;
}

.no-match {
  opacity: 0.35;
}

/* ── Misc ────────────────────────────────────────────── */
.loading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1rem;
  padding: 3rem;
  color: var(--p-text-muted-color);
}

.contact-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 1.25rem;
}

.empty-grid {
  grid-column: 1 / -1;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1rem;
  padding: 3rem;
  color: var(--p-text-muted-color);
}

.empty-icon { font-size: 3rem; opacity: 0.4; }

.confirm-content { display: flex; align-items: center; gap: 0.75rem; }
.confirm-icon { font-size: 1.5rem; color: var(--p-yellow-500); }
</style>
