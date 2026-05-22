import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import ContactForm from '@/components/contacts/ContactForm.vue'
import type { Contact } from '@/types/contact'

const globalConfig = {
  stubs: {
    Dialog: { template: '<div v-if="visible"><slot name="default" /><slot name="footer" /></div>', props: ['visible', 'header', 'modal'] },
    InputText: { template: '<input :value="modelValue" @input="$emit(\'update:modelValue\', $event.target.value)" />', props: ['modelValue', 'invalid', 'fluid'], emits: ['update:modelValue'] },
    Button: { template: '<button @click="$emit(\'click\')">{{ label }}</button>', props: ['label', 'icon', 'loading', 'severity', 'outlined'], emits: ['click'] },
    Message: { template: '<div class="message"><slot /></div>', props: ['severity', 'closable'] },
  },
}

describe('ContactForm', () => {
  it('renders create form when no contact prop', () => {
    const wrapper = mount(ContactForm, {
      props: { visible: true, contact: null },
      global: globalConfig,
    })
    expect(wrapper.html()).toBeTruthy()
  })

  it('emits close when cancel is clicked', async () => {
    const wrapper = mount(ContactForm, {
      props: { visible: true, contact: null },
      global: globalConfig,
    })
    await wrapper.find('button').trigger('click')
    expect(wrapper.emitted('close')).toBeTruthy()
  })

  it('emits submit with valid data', async () => {
    const wrapper = mount(ContactForm, {
      props: { visible: true, contact: null },
      global: globalConfig,
    })

    const inputs = wrapper.findAll('input')
    await inputs[0].setValue('João Silva')
    await inputs[1].setValue('+55 81 99999-8888')
    await inputs[2].setValue('joao@email.com')

    const buttons = wrapper.findAll('button')
    const submitBtn = buttons.find((b) => b.text().includes('Criar'))
    await submitBtn?.trigger('click')

    const submitted = wrapper.emitted('submit')
    expect(submitted).toBeTruthy()
    expect(submitted![0][0]).toMatchObject({ name: 'João Silva', phone: '+55 81 99999-8888' })
  })

  it('does not emit submit with empty name', async () => {
    const wrapper = mount(ContactForm, {
      props: { visible: true, contact: null },
      global: globalConfig,
    })

    const inputs = wrapper.findAll('input')
    await inputs[1].setValue('+55 81 99999-8888')

    const buttons = wrapper.findAll('button')
    const submitBtn = buttons.find((b) => b.text().includes('Criar'))
    await submitBtn?.trigger('click')

    expect(wrapper.emitted('submit')).toBeFalsy()
  })

  it('does not emit submit with invalid phone', async () => {
    const wrapper = mount(ContactForm, {
      props: { visible: true, contact: null },
      global: globalConfig,
    })

    const inputs = wrapper.findAll('input')
    await inputs[0].setValue('João Silva')
    await inputs[1].setValue('99999-8888')

    const buttons = wrapper.findAll('button')
    const submitBtn = buttons.find((b) => b.text().includes('Criar'))
    await submitBtn?.trigger('click')

    expect(wrapper.emitted('submit')).toBeFalsy()
  })

  it('pre-fills form when editing existing contact', () => {
    const contact: Contact = {
      id: '1',
      name: 'Maria Souza',
      phone: '+55 11 91234-5678',
      email: 'maria@email.com',
      createdAt: new Date().toISOString(),
      updatedAt: null,
    }
    const wrapper = mount(ContactForm, {
      props: { visible: true, contact },
      global: globalConfig,
    })
    const inputs = wrapper.findAll('input')
    expect((inputs[0].element as HTMLInputElement).value).toBe('Maria Souza')
  })
})
