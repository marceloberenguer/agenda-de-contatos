<template>
  <Dialog
    :visible="visible"
    header="Criar evento no Google Calendar"
    :style="{ width: '500px' }"
    modal
    @update:visible="$emit('close')"
  >
    <div class="event-form">
      <!-- Invitees preview -->
      <div class="invitees-section">
        <label class="section-label">Convidados</label>
        <div class="invitee-chips">
          <Tag
            v-for="c in contactsWithEmail"
            :key="c.id"
            :value="[c.name, c.lastName].filter(Boolean).join(' ')"
            rounded
            severity="secondary"
            class="invitee-chip"
          />
          <Tag
            v-if="contactsWithoutEmail.length > 0"
            :value="`+${contactsWithoutEmail.length} sem e-mail (ignorados)`"
            severity="warn"
            rounded
          />
        </div>
        <small v-if="contactsWithEmail.length === 0" class="p-error">
          Nenhum contato selecionado possui e-mail — não haverá convidados.
        </small>
      </div>

      <!-- Title -->
      <div class="field">
        <label for="evt-title">Título <span class="required">*</span></label>
        <InputText
          id="evt-title"
          v-model="form.title"
          placeholder="Ex: Reunião de alinhamento"
          :invalid="!!errors.title"
          autofocus
          fluid
        />
        <small v-if="errors.title" class="p-error">{{ errors.title }}</small>
      </div>

      <!-- Date + Time -->
      <div class="date-time-row">
        <div class="field" style="flex:1">
          <label>Data <span class="required">*</span></label>
          <DatePicker
            v-model="form.date"
            date-format="dd/mm/yy"
            :min-date="today"
            :invalid="!!errors.date"
            fluid
            show-icon
          />
          <small v-if="errors.date" class="p-error">{{ errors.date }}</small>
        </div>
        <div class="field" style="flex:1">
          <label>Horário início <span class="required">*</span></label>
          <InputText
            v-model="form.startTime"
            placeholder="09:00"
            :invalid="!!errors.startTime"
            fluid
            @input="maskTime"
          />
          <small v-if="errors.startTime" class="p-error">{{ errors.startTime }}</small>
        </div>
      </div>

      <!-- Duration -->
      <div class="field">
        <label>Duração</label>
        <SelectButton
          v-model="form.duration"
          :options="durationOptions"
          option-label="label"
          option-value="value"
        />
      </div>

      <!-- Description -->
      <div class="field">
        <label for="evt-desc">Descrição <span class="optional">(opcional)</span></label>
        <Textarea
          id="evt-desc"
          v-model="form.description"
          placeholder="Pauta, local, observações..."
          rows="3"
          fluid
          auto-resize
        />
      </div>
    </div>

    <template #footer>
      <Button label="Cancelar" severity="secondary" outlined @click="$emit('close')" />
      <Button
        label="Abrir no Google Calendar"
        icon="pi pi-external-link"
        @click="openCalendar"
      />
    </template>
  </Dialog>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import Dialog from 'primevue/dialog'
import InputText from 'primevue/inputtext'
import Button from 'primevue/button'
import Tag from 'primevue/tag'
import DatePicker from 'primevue/datepicker'
import SelectButton from 'primevue/selectbutton'
import Textarea from 'primevue/textarea'
import type { Contact } from '@/types/contact'

const props = defineProps<{
  visible: boolean
  contacts: Contact[]
}>()

const emit = defineEmits<{
  (e: 'close'): void
}>()

const today = new Date()

const contactsWithEmail = computed(() => props.contacts.filter(c => c.email))
const contactsWithoutEmail = computed(() => props.contacts.filter(c => !c.email))

const durationOptions = [
  { label: '30 min', value: 30 },
  { label: '1 h', value: 60 },
  { label: '1,5 h', value: 90 },
  { label: '2 h', value: 120 },
]

const form = ref({
  title: '',
  date: null as Date | null,
  startTime: '09:00',
  duration: 60,
  description: '',
})

const errors = ref<{ title?: string; date?: string; startTime?: string }>({})

/* ── Time mask (HH:MM) ──────────────────────────────────── */
function maskTime(event: Event) {
  const el = event.target as HTMLInputElement
  let v = el.value.replace(/\D/g, '').slice(0, 4)
  if (v.length >= 3) v = `${v.slice(0, 2)}:${v.slice(2)}`
  form.value.startTime = v
}

/* ── Validation ─────────────────────────────────────────── */
function validate(): boolean {
  const e: typeof errors.value = {}
  if (!form.value.title.trim()) e.title = 'Título é obrigatório.'
  if (!form.value.date) e.date = 'Data é obrigatória.'
  if (!form.value.startTime || !/^\d{2}:\d{2}$/.test(form.value.startTime))
    e.startTime = 'Use o formato HH:MM (ex: 09:00).'
  errors.value = e
  return Object.keys(e).length === 0
}

/* ── Build Google Calendar URL ──────────────────────────── */
function buildUrl(): string {
  const [h, m] = form.value.startTime.split(':').map(Number)
  const start = new Date(form.value.date!)
  start.setHours(h, m, 0, 0)
  const end = new Date(start.getTime() + form.value.duration * 60_000)

  const fmt = (d: Date) =>
    `${d.getFullYear()}${String(d.getMonth() + 1).padStart(2, '0')}${String(d.getDate()).padStart(2, '0')}` +
    `T${String(d.getHours()).padStart(2, '0')}${String(d.getMinutes()).padStart(2, '0')}00`

  const params = new URLSearchParams({
    action: 'TEMPLATE',
    text: form.value.title.trim(),
    dates: `${fmt(start)}/${fmt(end)}`,
  })

  if (form.value.description.trim())
    params.set('details', form.value.description.trim())

  const emails = contactsWithEmail.value.map(c => c.email!).join(',')
  if (emails) params.set('add', emails)

  return `https://calendar.google.com/calendar/render?${params.toString()}`
}

function openCalendar() {
  if (!validate()) return
  window.open(buildUrl(), '_blank', 'noopener,noreferrer')
  emit('close')
}
</script>

<style scoped>
.event-form {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
  padding: 0.25rem 0;
}

.section-label {
  font-weight: 600;
  font-size: 0.875rem;
  display: block;
  margin-bottom: 0.4rem;
}

.invitees-section { display: flex; flex-direction: column; gap: 0.4rem; }

.invitee-chips { display: flex; flex-wrap: wrap; gap: 0.4rem; }

.invitee-chip { font-size: 0.8rem; }

.date-time-row { display: flex; gap: 0.75rem; }

.field { display: flex; flex-direction: column; gap: 0.4rem; }
.field label {
  font-weight: 600;
  font-size: 0.875rem;
  display: flex;
  align-items: center;
  gap: 0.3rem;
}

.required { color: var(--p-red-500); }
.optional { font-weight: 400; color: var(--p-text-muted-color); font-size: 0.8rem; }
</style>
