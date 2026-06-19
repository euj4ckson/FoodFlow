import { createContext } from 'react'
import type { AuthResponse, CompanyResponse, UserResponse } from '../types'

export interface SessionState {
  token: string | null
  user: UserResponse | null
  company: CompanyResponse | null
  setAuthenticated: (auth: AuthResponse) => void
  signOut: () => void
}

export const SessionContext = createContext<SessionState | null>(null)
