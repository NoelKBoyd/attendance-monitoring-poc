import { useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router'
import { ApiError } from '../api/client'
import { useAuth } from '../auth/AuthContext'
import { Layout } from '../components/Layout'

export function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [universityId, setUniversityId] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setBusy(true)
    setError('')
    try {
      const result = await login(universityId, password)
      navigate(result.roles.includes('Tutor') ? '/tutor/sessions' : '/register')
    } catch (e) {
      // Never say which of the two was wrong.
      setError(e instanceof ApiError && e.status === 401
        ? 'University ID or password is not correct.'
        : 'Could not sign in. Please try again.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <Layout title="Sign in">
      <form onSubmit={handleSubmit} noValidate>
        <label htmlFor="universityId">University ID</label>
        <input
          id="universityId"
          autoComplete="username"
          value={universityId}
          onChange={e => setUniversityId(e.target.value)}
          required
        />

        <label htmlFor="password">Password</label>
        <input
          id="password"
          type="password"
          autoComplete="current-password"
          value={password}
          onChange={e => setPassword(e.target.value)}
          required
        />

        <p role="alert" className={error ? 'error' : undefined}>{error}</p>

        <button type="submit" className="primary" disabled={busy}>
          {busy ? 'Signing in…' : 'Sign in'}
        </button>
      </form>
    </Layout>
  )
}
