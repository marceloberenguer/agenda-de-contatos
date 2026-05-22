import { ref } from 'vue'
import { useContactStore } from '@/stores/contactStore'
import type { Contact, ContactFormData } from '@/types/contact'

export function useContacts() {
  const store = useContactStore()
  const editingContact = ref<Contact | null>(null)
  const showForm = ref(false)
  const showConfirm = ref(false)
  const contactToDelete = ref<Contact | null>(null)
  const searchTerm = ref('')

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

  function confirmDelete(contact: Contact) {
    contactToDelete.value = contact
    showConfirm.value = true
  }

  async function submitForm(data: ContactFormData) {
    const payload = {
      name: data.name,
      phone: data.phone,
      email: data.email || null,
    }
    if (editingContact.value) {
      await store.update(editingContact.value.id, payload)
    } else {
      await store.create(payload)
    }
    closeForm()
  }

  async function deleteConfirmed() {
    if (!contactToDelete.value) return
    await store.remove(contactToDelete.value.id)
    showConfirm.value = false
    contactToDelete.value = null
  }

  async function search() {
    await store.fetchAll(searchTerm.value || undefined)
  }

  return {
    store,
    editingContact,
    showForm,
    showConfirm,
    contactToDelete,
    searchTerm,
    openCreate,
    openEdit,
    closeForm,
    confirmDelete,
    submitForm,
    deleteConfirmed,
    search,
  }
}
