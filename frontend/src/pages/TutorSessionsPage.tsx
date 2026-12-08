import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { apiFetch } from '../api/client'
import type { TutorSession } from '../api/types'
import { Layout } from '../components/Layout'
import { formatDateTime, words } from '../components/format'

export function TutorSessionsPage() {
  const [sessions, setSessions] = useState<TutorSession[] | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    apiFetch<TutorSession[]>('/me/sessions')
      .then(setSessions)
      .catch(() => setError('Could not load your sessions. Please refresh the page.'))
  }, [])

  return (
    <Layout title="My sessions">
      <p role="alert" className={error ? 'error' : undefined}>{error}</p>
      {sessions === null ? (
        !error && <p>Loading…</p>
      ) : sessions.length === 0 ? (
        <p>You have no sessions to show.</p>
      ) : (
        <ul>
          {sessions.map(s => (
            <li key={s.sessionId}>
              <Link to={`/tutor/sessions/${s.sessionId}`}>
                {s.moduleCode} {words(s.sessionType)}, {formatDateTime(s.startsAt)}, {s.roomName}
              </Link>
              {' '}({words(s.state)})
            </li>
          ))}
        </ul>
      )}
    </Layout>
  )
}
