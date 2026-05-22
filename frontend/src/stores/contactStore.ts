import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Contact, CreateContactPayload, UpdateContactPayload } from '@/types/contact'
import { contactService } from '@/services/contactService'

export const useContactStore = defineStore('contact', () => {
  const contacts = ref<Contact[]>([])
  const loading = ref(false)
  const error = ref<Record<string, string[]> | null>(null)

  async function fetchAll(search?: string) {
    loading.value = true
    error.value = null
    try {
      contacts.value = await contactService.getAll(search)
    } catch (err) {
      error.value = extractErrors(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function create(payload: CreateContactPayload): Promise<Contact> {
    loading.value = true
    error.value = null
    try {
      const contact = await contactService.create(payload)
      contacts.value.push(contact)
      return contact
    } catch (err) {
      error.value = extractErrors(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function update(id: string, payload: UpdateContactPayload): Promise<Contact> {
    loading.value = true
    error.value = null
    try {
      const updated = await contactService.update(id, payload)
      const idx = contacts.value.findIndex((c) => c.id === id)
      if (idx !== -1) contacts.value[idx] = updated
      return updated
    } catch (err) {
      error.value = extractErrors(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function remove(id: string) {
    loading.value = true
    error.value = null
    try {
      await contactService.remove(id)
      contacts.value = contacts.value.filter((c) => c.id !== id)
    } catch (err) {
      error.value = extractErrors(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  return { contacts, loading, error, fetchAll, create, update, remove }
})

function extractErrors(err: unknown): Record<string, string[]> {
  if (err && typeof err === 'object' && 'response' in err) {
    const data = (err as { response?: { data?: { errors?: Record<string, string[]>; message?: string } } }).response?.data
    if (data?.errors) return data.errors
    if (data?.message) return { _: [data.message] }
  }
  return { _: ['Ocorreu um erro inesperado.'] }
}
