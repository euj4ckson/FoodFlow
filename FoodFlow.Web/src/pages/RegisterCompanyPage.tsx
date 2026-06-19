import { CheckCircle2 } from 'lucide-react'
import { type FormEvent, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useSession } from '../auth/useSession'
import { AuthFrame } from '../layouts/AuthFrame'
import { authService } from '../services/authService'
import type { RegisterCompanyRequest } from '../types'

export function RegisterCompanyPage() {
  const { setAuthenticated } = useSession()
  const [error, setError] = useState('')
  const navigate = useNavigate()

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')
    const form = new FormData(event.currentTarget)
    const payload: RegisterCompanyRequest = {
      name: field(form, 'name'),
      document: field(form, 'document'),
      phone: field(form, 'phone'),
      email: field(form, 'email'),
      adminName: field(form, 'adminName'),
      adminEmail: field(form, 'adminEmail'),
      adminPassword: field(form, 'adminPassword'),
    }

    try {
      const auth = await authService.registerCompany(payload)
      setAuthenticated(auth)
      navigate('/')
    } catch {
      setError('Nao foi possivel cadastrar a empresa.')
    }
  }

  return (
    <AuthFrame title="Cadastro de empresa">
      <form className="auth-form two-columns" onSubmit={submit}>
        <input name="name" placeholder="Empresa" required />
        <input name="document" placeholder="Documento" required />
        <input name="phone" placeholder="Telefone" />
        <input name="email" placeholder="E-mail da empresa" required type="email" />
        <input name="adminName" placeholder="Administrador" required />
        <input name="adminEmail" placeholder="E-mail do administrador" required type="email" />
        <input name="adminPassword" placeholder="Senha inicial" required type="password" minLength={8} />
        {error && <p className="form-error wide">{error}</p>}
        <button className="primary-button wide" type="submit">
          <CheckCircle2 size={18} />
          Criar conta
        </button>
      </form>
    </AuthFrame>
  )
}

function field(form: FormData, key: string) {
  return String(form.get(key) ?? '')
}
