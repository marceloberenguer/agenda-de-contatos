<template>
  <Dialog
    :visible="visible"
    :header="contact ? 'Editar Contato' : 'Novo Contato'"
    :style="{ width: '480px' }"
    modal
    @update:visible="$emit('close')"
  >
    <form @submit.prevent="handleSubmit" class="contact-form">
      <!-- Nome + Sobrenome em linha -->
      <div class="name-row">
        <div class="field" style="flex: 1">
          <label for="name">Nome <span class="required">*</span></label>
          <InputText
            id="name"
            v-model="form.name"
            placeholder="Nome"
            :invalid="!!errors.name"
            fluid
          />
          <small v-if="errors.name" class="p-error">{{ errors.name }}</small>
        </div>
        <div class="field" style="flex: 1">
          <label for="lastName">Sobrenome <span class="optional">(opcional)</span></label>
          <InputText
            id="lastName"
            v-model="form.lastName"
            placeholder="Sobrenome"
            :invalid="!!errors.lastName"
            fluid
          />
          <small v-if="errors.lastName" class="p-error">{{ errors.lastName }}</small>
        </div>
      </div>

      <!-- Telefone com DDI + máscara -->
      <div class="field">
        <label>Telefone <span class="required">*</span></label>
        <div class="phone-row">
          <Select
            v-model="selectedCountry"
            :options="COUNTRIES"
            option-label="name"
            filter
            filter-placeholder="Buscar país..."
            class="country-select"
            :invalid="!!errors.phone"
          >
            <template #value="{ value }">
              <div v-if="value" class="country-selected">
                <span class="flag">{{ value.flag }}</span>
                <span class="ddi-code">+{{ value.ddi }}</span>
              </div>
            </template>
            <template #option="{ option }">
              <div class="country-option">
                <span class="flag">{{ option.flag }}</span>
                <span class="cname">{{ option.name }}</span>
                <span class="cddi">+{{ option.ddi }}</span>
              </div>
            </template>
          </Select>
          <InputText
            :value="localPhone"
            :placeholder="selectedCountry?.placeholder ?? '81 99999-8888'"
            :invalid="!!errors.phone"
            class="local-phone"
            inputmode="numeric"
            @input="onPhoneInput"
          />
        </div>
        <small v-if="errors.phone" class="p-error">{{ errors.phone }}</small>
      </div>

      <!-- E-mail -->
      <div class="field">
        <label for="email">E-mail <span class="optional">(opcional)</span></label>
        <InputText
          id="email"
          v-model="form.email"
          type="email"
          placeholder="email@exemplo.com"
          :invalid="!!errors.email"
          fluid
        />
        <small v-if="errors.email" class="p-error">{{ errors.email }}</small>
      </div>

      <div v-if="apiErrors" class="api-errors">
        <Message v-for="(msgs, field) in apiErrors" :key="field" severity="error" :closable="false">
          {{ msgs.join('; ') }}
        </Message>
      </div>
    </form>

    <template #footer>
      <Button label="Cancelar" severity="secondary" outlined @click="$emit('close')" />
      <Button
        :label="contact ? 'Salvar' : 'Criar'"
        icon="pi pi-check"
        :loading="loading"
        @click="handleSubmit"
      />
    </template>
  </Dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import Dialog from 'primevue/dialog'
import InputText from 'primevue/inputtext'
import Select from 'primevue/select'
import Button from 'primevue/button'
import Message from 'primevue/message'
import type { Contact, ContactFormData } from '@/types/contact'

interface Country {
  flag: string
  name: string
  ddi: string
  placeholder: string
}

const COUNTRIES: Country[] = [
  { flag: '🇧🇷', name: 'Brasil',          ddi: '55',  placeholder: '81 99999-8888' },
  { flag: '🇺🇸', name: 'Estados Unidos',  ddi: '1',   placeholder: '21 99999-8888' },
  { flag: '🇨🇦', name: 'Canadá',          ddi: '1',   placeholder: '41 99999-8888' },
  { flag: '🇲🇽', name: 'México',          ddi: '52',  placeholder: '55 99999-8888' },
  { flag: '🇦🇷', name: 'Argentina',       ddi: '54',  placeholder: '11 99999-8888' },
  { flag: '🇨🇱', name: 'Chile',           ddi: '56',  placeholder: '22 99999-8888' },
  { flag: '🇨🇴', name: 'Colômbia',        ddi: '57',  placeholder: '10 99999-8888' },
  { flag: '🇵🇪', name: 'Peru',            ddi: '51',  placeholder: '10 99999-8888' },
  { flag: '🇺🇾', name: 'Uruguai',         ddi: '598', placeholder: '20 99999-8888' },
  { flag: '🇵🇾', name: 'Paraguai',        ddi: '595', placeholder: '21 99999-8888' },
  { flag: '🇻🇪', name: 'Venezuela',       ddi: '58',  placeholder: '21 99999-8888' },
  { flag: '🇧🇴', name: 'Bolívia',         ddi: '591', placeholder: '22 99999-8888' },
  { flag: '🇪🇨', name: 'Equador',         ddi: '593', placeholder: '22 99999-8888' },
  { flag: '🇵🇹', name: 'Portugal',        ddi: '351', placeholder: '21 99999-8888' },
  { flag: '🇪🇸', name: 'Espanha',         ddi: '34',  placeholder: '91 99999-8888' },
  { flag: '🇫🇷', name: 'França',          ddi: '33',  placeholder: '10 99999-8888' },
  { flag: '🇩🇪', name: 'Alemanha',        ddi: '49',  placeholder: '30 99999-8888' },
  { flag: '🇮🇹', name: 'Itália',          ddi: '39',  placeholder: '06 99999-8888' },
  { flag: '🇬🇧', name: 'Reino Unido',     ddi: '44',  placeholder: '20 99999-8888' },
  { flag: '🇯🇵', name: 'Japão',           ddi: '81',  placeholder: '03 99999-8888' },
  { flag: '🇨🇳', name: 'China',           ddi: '86',  placeholder: '10 99999-8888' },
  { flag: '🇦🇺', name: 'Austrália',       ddi: '61',  placeholder: '29 99999-8888' },
  { flag: '🇿🇦', name: 'África do Sul',   ddi: '27',  placeholder: '11 99999-8888' },
  { flag: '🇳🇬', name: 'Nigéria',         ddi: '234', placeholder: '80 99999-8888' },
  { flag: '🇮🇳', name: 'Índia',           ddi: '91',  placeholder: '11 99999-8888' },
]

const props = defineProps<{
  visible: boolean
  contact: Contact | null
  loading?: boolean
  apiErrors?: Record<string, string[]> | null
}>()

const emit = defineEmits<{
  (e: 'close'): void
  (e: 'submit', data: ContactFormData): void
}>()

const PHONE_REGEX = /^\+\d{1,3} \d{2} \d{4,5}-\d{4}$/
const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

const form = ref({ name: '', lastName: '', email: '' })
const selectedCountry = ref<Country>(COUNTRIES[0])
const localPhone = ref('')
const errors = ref<{ name?: string; lastName?: string; phone?: string; email?: string }>({})

/* ── Phone mask ─────────────────────────────────────────── */
function applyPhoneMask(raw: string): string {
  const d = raw.replace(/\D/g, '').slice(0, 11)
  if (d.length === 0) return ''
  if (d.length <= 2) return d
  if (d.length <= 6) return `${d.slice(0, 2)} ${d.slice(2)}`
  if (d.length <= 10) return `${d.slice(0, 2)} ${d.slice(2, 6)}-${d.slice(6)}`
  return `${d.slice(0, 2)} ${d.slice(2, 7)}-${d.slice(7)}`
}

function onPhoneInput(event: Event) {
  localPhone.value = applyPhoneMask((event.target as HTMLInputElement).value)
}

/* ── Parse stored phone when editing ───────────────────── */
function parsePhone(phone: string) {
  const match = phone.match(/^\+(\d{1,3}) (.+)$/)
  if (match) {
    selectedCountry.value = COUNTRIES.find(c => c.ddi === match[1]) ?? COUNTRIES[0]
    localPhone.value = match[2]
  } else {
    selectedCountry.value = COUNTRIES[0]
    localPhone.value = phone
  }
}

/* ── Reset form when dialog opens ───────────────────────── */
watch(
  () => props.visible,
  (open) => {
    if (open) {
      form.value = {
        name: props.contact?.name ?? '',
        lastName: props.contact?.lastName ?? '',
        email: props.contact?.email ?? '',
      }
      if (props.contact?.phone) {
        parsePhone(props.contact.phone)
      } else {
        selectedCountry.value = COUNTRIES[0]
        localPhone.value = ''
      }
      errors.value = {}
    }
  },
  { immediate: true },
)

/* ── Validation ─────────────────────────────────────────── */
function validate(): boolean {
  const e: typeof errors.value = {}

  if (!form.value.name.trim()) e.name = 'Nome é obrigatório.'
  else if (form.value.name.trim().length > 150) e.name = 'Nome deve ter no máximo 150 caracteres.'

  if (form.value.lastName.trim().length > 150) e.lastName = 'Sobrenome deve ter no máximo 150 caracteres.'

  const fullPhone = `+${selectedCountry.value.ddi} ${localPhone.value.trim()}`
  if (!localPhone.value.trim()) e.phone = 'Telefone é obrigatório.'
  else if (!PHONE_REGEX.test(fullPhone))
    e.phone = `Formato inválido. Ex: ${selectedCountry.value.placeholder}`

  if (form.value.email && !EMAIL_REGEX.test(form.value.email.trim()))
    e.email = 'E-mail inválido.'

  errors.value = e
  return Object.keys(e).length === 0
}

function handleSubmit() {
  if (!validate()) return
  emit('submit', {
    name: form.value.name.trim(),
    lastName: form.value.lastName.trim(),
    phone: `+${selectedCountry.value.ddi} ${localPhone.value.trim()}`,
    email: form.value.email.trim() || '',
  })
}
</script>

<style scoped>
.contact-form {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
  padding: 0.5rem 0;
}

.name-row {
  display: flex;
  gap: 0.75rem;
}

.field {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
}

.field label {
  font-weight: 600;
  font-size: 0.875rem;
  color: var(--p-text-color);
  display: flex;
  align-items: center;
  gap: 0.35rem;
}

.required { color: var(--p-red-500); }

.optional {
  font-weight: 400;
  color: var(--p-text-muted-color);
  font-size: 0.8rem;
}

/* ── Phone row ─────────────────────────────────────────── */
.phone-row {
  display: flex;
  gap: 0;
  align-items: stretch;
}

.country-select { flex-shrink: 0; min-width: 110px; }

.phone-row :deep(.country-select .p-select) {
  border-top-right-radius: 0;
  border-bottom-right-radius: 0;
  border-right: none;
}

.phone-row :deep(.local-phone) {
  flex: 1;
  border-top-left-radius: 0 !important;
  border-bottom-left-radius: 0 !important;
  width: 100%;
}

/* ── Country dropdown ─────────────────────────────────── */
.country-selected { display: flex; align-items: center; gap: 0.4rem; }
.flag { font-size: 1.2rem; line-height: 1; }
.ddi-code { font-weight: 600; font-size: 0.875rem; }

.country-option { display: flex; align-items: center; gap: 0.5rem; width: 100%; }
.cname { flex: 1; font-size: 0.875rem; }
.cddi { font-size: 0.8rem; color: var(--p-text-muted-color); white-space: nowrap; }

/* ── Misc ──────────────────────────────────────────────── */
.api-errors { display: flex; flex-direction: column; gap: 0.5rem; }
</style>
