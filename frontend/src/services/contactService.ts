import type { Contact, CreateContactPayload, UpdateContactPayload } from '@/types/contact'
import api from './api'

export const contactService = {
  async getAll(search?: string): Promise<Contact[]> {
    const params = search ? { search } : {}
    const { data } = await api.get<Contact[]>('/contacts', { params })
    return data
  },

  async getById(id: string): Promise<Contact> {
    const { data } = await api.get<Contact>(`/contacts/${id}`)
    return data
  },

  async create(payload: CreateContactPayload): Promise<Contact> {
    const { data } = await api.post<Contact>('/contacts', payload)
    return data
  },

  async update(id: string, payload: UpdateContactPayload): Promise<Contact> {
    const { data } = await api.put<Contact>(`/contacts/${id}`, payload)
    return data
  },

  async remove(id: string): Promise<void> {
    await api.delete(`/contacts/${id}`)
  },
}
