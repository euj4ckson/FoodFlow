import { useContext } from 'react'
import { SessionContext } from './sessionContext'

export function useSession() {
  const session = useContext(SessionContext)
  if (!session) {
    throw new Error('SessionContext indisponivel')
  }

  return session
}
