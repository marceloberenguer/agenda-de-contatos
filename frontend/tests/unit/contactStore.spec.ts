import { describe, it, expect, vi, beforeEach } from 'vitest'
import { setActivePinia, createPinia } from 'pinia'
import { useContactStore } from '@/stores/contactStore'
import { contactService } from '@/services/contactService'
import type { Contact } from '@/types/contact'

const mockContact: Contact = {
  id: '1',
  name: 'João Silva',
  phone: '+55 81 99999-8888',
  email: 'joao@email.com',
  createdAt: new Date().toISOString(),
  updatedAt: null,
}

describe('contactStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.clearAllMocks()
  })

  it('fetchAll populates contacts list', async () => {
    vi.mocked(contactService.getAll).mockResolvedValue([mockContact])
    const store = useContactStore()

    await store.fetchAll()

    expect(store.contacts).toHaveLength(1)
    expect(store.contacts[0].name).toBe('João Silva')
    expect(store.loading).toBe(false)
  })

  it('create adds contact to list', async () => {
    vi.mocked(contactService.create).mockResolvedValue(mockContact)
    const store = useContactStore()

    const result = await store.create({ name: 'João Silva', phone: '+55 81 99999-8888', email: 'joao@email.com' })

    expect(store.contacts).toHaveLength(1)
    expect(result.id).toBe('1')
  })

  it('update replaces contact in list', async () => {
    const updated = { ...mockContact, name: 'João Atualizado' }
    vi.mocked(contactService.update).mockResolvedValue(updated)
    const store = useContactStore()
    store.contacts.push(mockContact)

    await store.update('1', { name: 'João Atualizado', phone: mockContact.phone })

    expect(store.contacts[0].name).toBe('João Atualizado')
  })

  it('remove filters contact from list', async () => {
    vi.mocked(contactService.remove).mockResolvedValue(undefined)
    const store = useContactStore()
    store.contacts.push(mockContact)

    await store.remove('1')

    expect(store.contacts).toHaveLength(0)
  })

  it('fetchAll sets error on failure', async () => {
    vi.mocked(contactService.getAll).mockRejectedValue({
      response: { data: { message: 'Erro interno' } },
    })
    const store = useContactStore()

    await expect(store.fetchAll()).rejects.toBeTruthy()
    expect(store.error).toBeTruthy()
  })

  it('loading is true during async operations', async () => {
    let resolvePromise!: (v: Contact[]) => void
    vi.mocked(contactService.getAll).mockReturnValue(new Promise((r) => (resolvePromise = r)))
    const store = useContactStore()

    const promise = store.fetchAll()
    expect(store.loading).toBe(true)
    resolvePromise([])
    await promise
    expect(store.loading).toBe(false)
  })
})
