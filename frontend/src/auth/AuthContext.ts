import { createContext, useContext } from 'react'
import type { AuthResult } from '../api/types'

// Who is signed in, and the two things you can do about it. AuthProvider fills this in.
export interface AuthValue {
  session: AuthResult | null
  login: (universityId: string, password: string) => Promise<AuthResult>
  logout: () => void
}

export const AuthContext = createContext<AuthValue | null>(null)

export function useAuth(): AuthValue {
  const value = useContext(AuthContext)
  if (!value) throw new Error('useAuth must be used inside AuthProvider')
  return value
}
