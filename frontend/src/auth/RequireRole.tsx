import type { ReactNode } from 'react'
import { Navigate } from 'react-router'
import { useAuth } from './AuthContext'

// Sends anyone not signed in, or signed in with the wrong role, back to the login page.
// This is only for the user's convenience: the API's [Authorize(Roles = ...)] is the real check.
export function RequireRole({ role, children }: { role: 'Student' | 'Tutor'; children: ReactNode }) {
  const { session } = useAuth()
  if (!session || !session.roles.includes(role)) return <Navigate to="/login" replace />
  return children
}
