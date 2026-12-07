import { useState, type ReactNode } from 'react'
import { apiFetch, TOKEN_KEY } from '../api/client'
import type { AuthResult } from '../api/types'
import { AuthContext } from './AuthContext'

// Kept in sessionStorage so a page refresh keeps you signed in,
// but closing the tab signs you out (shared university computers).
function loadSession(): AuthResult | null {
  const saved = sessionStorage.getItem(TOKEN_KEY)
  if (!saved) return null
  const session = JSON.parse(saved) as AuthResult
  return new Date(session.expiresAt) > new Date() ? session : null
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthResult | null>(loadSession)

  async function login(universityId: string, password: string) {
    const result = await apiFetch<AuthResult>('/auth/login', { method: 'POST', body: { universityId, password } })
    sessionStorage.setItem(TOKEN_KEY, JSON.stringify(result))
    setSession(result)
    return result
  }

  function logout() {
    sessionStorage.removeItem(TOKEN_KEY)
    setSession(null)
  }

  return <AuthContext.Provider value={{ session, login, logout }}>{children}</AuthContext.Provider>
}
