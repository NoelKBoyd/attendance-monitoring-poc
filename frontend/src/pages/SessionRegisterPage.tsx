import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { ApiError, apiFetch } from '../api/client'
import type { RegisterRow, SessionRegister } from '../api/types'
import { Layout } from '../components/Layout'
import { StatusLabel } from '../components/StatusLabel'
import { formatDateTime, formatTime, words } from '../components/format'

// Wireframe note 1: FinalisationPending is never shown as "Finalised".
function stateLine(register: SessionRegister): string {
  const end = formatTime(register.endsAt)
  switch (register.state) {
    case 'Upcoming':
      return 'Upcoming. Registration opens when the session starts.'
    case 'InProgress':
      return `In progress. Not Recorded entries become Absent when the session is finalised at ${end}.`
    case 'FinalisationPending':
      return `Finalisation pending. Not Recorded entries become Absent when the session is finalised at ${end}.`
    case 'Finalised':
      return 'Finalised. Entries that were Not Recorded are now Absent.'
  }
}

function sourceWords(row: RegisterRow): string {
  switch (row.source) {
    case 'StudentRegistration':
      return 'Student registration'
    case 'TutorOverride':
      return 'Tutor override'
    case 'SystemAutoAbsence':
      return row.status === 'NotRecorded' ? 'System (opened)' : 'System auto-absence'
  }
}

export function SessionRegisterPage() {
  const { sessionId } = useParams()
  const [register, setRegister] = useState<SessionRegister | null>(null)
  const [error, setError] = useState('')
  const [notRecordedOnly, setNotRecordedOnly] = useState(false)

  useEffect(() => {
    apiFetch<SessionRegister>(`/sessions/${sessionId}/register`)
      .then(setRegister)
      .catch(e => {
        if (e instanceof ApiError && e.status === 403) setError('You can only see registers for sessions you teach.')
        else if (e instanceof ApiError && e.status === 404) setError('This session does not exist.')
        else setError('Could not load the register. Please refresh the page.')
      })
  }, [sessionId])

  const back = <p><Link to="/tutor/sessions">Back to my sessions</Link></p>

  if (register === null) {
    return (
      <Layout title="Session register">
        {back}
        <p role="alert" className={error ? 'error' : undefined}>{error}</p>
        {!error && <p>Loading…</p>}
      </Layout>
    )
  }

  const rows = notRecordedOnly ? register.rows.filter(r => r.status === 'NotRecorded') : register.rows

  return (
    <Layout title="Session register">
      {back}
      <h2>{register.moduleCode} {register.moduleTitle}</h2>
      <p>
        {words(register.sessionType)}, {formatDateTime(register.startsAt)} to {formatTime(register.endsAt)}
        <br />
        Room: {register.roomName}
      </p>
      <p><strong>State:</strong> {stateLine(register)}</p>

      <label htmlFor="notRecordedOnly" style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', fontWeight: 400 }}>
        <input
          id="notRecordedOnly"
          type="checkbox"
          checked={notRecordedOnly}
          onChange={e => setNotRecordedOnly(e.target.checked)}
        />
        Show Not Recorded only
      </label>

      <div className="table-scroll" tabIndex={0} role="region" aria-label="Session register table">
        <table>
          <caption className="visually-hidden">
            Register for {register.moduleCode} {words(register.sessionType)}, {rows.length} students shown
          </caption>
          <thead>
            <tr>
              <th scope="col">Student</th>
              <th scope="col">ID</th>
              <th scope="col">Status</th>
              <th scope="col">Last changed</th>
              <th scope="col">Source</th>
              <th scope="col">Actions</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 ? (
              <tr><td colSpan={6}>No students to show.</td></tr>
            ) : rows.map(row => (
              <tr key={row.recordId}>
                <th scope="row">{row.studentName}</th>
                <td>{row.universityId}</td>
                <td><StatusLabel status={row.status} /></td>
                <td>{formatDateTime(row.lastChanged)}</td>
                <td>{sourceWords(row)}</td>
                <td>
                  <Link to={`/tutor/records/${row.recordId}/change`} state={{ row, register }}>
                    Change status<span className="visually-hidden"> for {row.studentName}</span>
                  </Link>
                  {' | '}
                  <Link to={`/tutor/records/${row.recordId}/history`}>
                    History<span className="visually-hidden"> for {row.studentName}</span>
                  </Link>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </Layout>
  )
}
