export interface Contact {
  id: string
  name: string
  lastName?: string | null
  email: string | null
  phone: string
  createdAt: string
  updatedAt: string | null
}

export interface CreateContactPayload {
  name: string
  lastName?: string | null
  phone: string
  email?: string | null
}

export interface UpdateContactPayload {
  name: string
  lastName?: string | null
  phone: string
  email?: string | null
}

export interface ContactFormData {
  name: string
  lastName: string
  phone: string
  email: string
}
