import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { ApiError, apiFetch } from '../api/client'
import type { HistoryEntry } from '../api/types'
import { Layout } from '../components/Layout'
import { statusLabel } from '../components/status'
import { formatDateTime, words } from '../components/format'

export function HistoryPage() {
  const { recordId } = useParams()
  const navigate = useNavigate()
  const [history, setHistory] = useState<HistoryEntry[] | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    apiFetch<HistoryEntry[]>(`/attendance/${recordId}/history`)
      .then(setHistory)
      .catch(e => {
        if (e instanceof ApiError && e.status === 403) setError('You can only see history for sessions you teach.')
        else if (e instanceof ApiError && e.status === 404) setError('This record does not exist.')
        else setError('Could not load the history. Please refresh the page.')
      })
  }, [recordId])

  return (
    <Layout title="Correction history">
      <p>
        <button type="button" className="link-button" onClick={() => navigate(-1)}>Back</button>
        {' | '}
        <Link to="/tutor/sessions">My sessions</Link>
      </p>
      <p role="alert" className={error ? 'error' : undefined}>{error}</p>

      {history === null ? (
        !error && <p>Loading…</p>
      ) : history.length === 0 ? (
        <p>No changes yet. This record is still Not Recorded.</p>
      ) : (
        <div className="table-scroll" tabIndex={0} role="region" aria-label="Correction history table">
          <table>
            <caption className="visually-hidden">Correction history, oldest first</caption>
            <thead>
              <tr>
                <th scope="col">When</th>
                <th scope="col">Change</th>
                <th scope="col">From</th>
                <th scope="col">To</th>
                <th scope="col">Reason</th>
                <th scope="col">Explanation</th>
                <th scope="col">By</th>
              </tr>
            </thead>
            <tbody>
              {history.map((h, i) => (
                <tr key={i}>
                  <td>{formatDateTime(h.changedAt)}</td>
                  <td>{words(h.changeType)}</td>
                  <td>{h.previousStatus ? statusLabel(h.previousStatus) : '–'}</td>
                  <td>{statusLabel(h.newStatus)}</td>
                  <td>{h.reason ? words(h.reason) : '–'}</td>
                  <td>{h.explanation ?? '–'}</td>
                  <td>{h.changedBy}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </Layout>
  )
}
