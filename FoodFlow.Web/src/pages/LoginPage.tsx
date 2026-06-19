import { CheckCircle2, Plus } from 'lucide-react'
import { type FormEvent, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useSession } from '../auth/useSession'
import { AuthFrame } from '../layouts/AuthFrame'
import { authService } from '../services/authService'

export function LoginPage() {
  const { setAuthenticated } = useSession()
  const [email, setEmail] = useState('admin@foodflow.local')
  const [password, setPassword] = useState('Admin@123')
  const [error, setError] = useState('')
  const navigate = useNavigate()

  async function submit(event: FormEvent) {
    event.preventDefault()
    setError('')
    try {
      const auth = await authService.login({ email, password })
      setAuthenticated(auth)
      navigate('/')
    } catch {
      setError('E-mail ou senha invalidos.')
    }
  }

  return (
    <AuthFrame title="Entrar">
      <form className="auth-form" onSubmit={submit}>
        <label>
          E-mail
          <input value={email} onChange={(event) => setEmail(event.target.value)} type="email" />
        </label>
        <label>
          Senha
          <input value={password} onChange={(event) => setPassword(event.target.value)} type="password" />
        </label>
        {error && <p className="form-error">{error}</p>}
        <button className="primary-button" type="submit">
          <CheckCircle2 size={18} />
          Entrar
        </button>
        <button className="ghost-button" type="button" onClick={() => navigate('/register')}>
          <Plus size={18} />
          Cadastrar empresa
        </button>
      </form>
    </AuthFrame>
  )
}
