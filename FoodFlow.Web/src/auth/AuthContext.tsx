import { type ReactNode, useEffect, useMemo, useState } from 'react'
import { clearToken, getToken, saveToken } from '../api/client'
import { authService } from '../services/authService'
import type { CompanyResponse, UserResponse } from '../types'
import { SessionContext, type SessionState } from './sessionContext'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(() => getToken())
  const [user, setUser] = useState<UserResponse | null>(null)
  const [company, setCompany] = useState<CompanyResponse | null>(null)

  useEffect(() => {
    if (!token) {
      setUser(null)
      setCompany(null)
      return
    }

    authService
      .me()
      .then((data) => {
        setUser(data.user)
        setCompany(data.company)
      })
      .catch(() => {
        clearToken()
        setToken(null)
      })
  }, [token])

  const session = useMemo<SessionState>(
    () => ({
      token,
      user,
      company,
      setAuthenticated: (auth) => {
        saveToken(auth.accessToken)
        setToken(auth.accessToken)
        setUser(auth.user)
        setCompany(auth.company)
      },
      signOut: () => {
        clearToken()
        setToken(null)
        setUser(null)
        setCompany(null)
      },
    }),
    [company, token, user],
  )

  return <SessionContext.Provider value={session}>{children}</SessionContext.Provider>
}
