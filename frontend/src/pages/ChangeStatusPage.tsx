import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { ApiError, apiFetch } from '../api/client'
import type { AttendanceStatus, CorrectionReason, RegisterRow, SessionRegister } from '../api/types'
import { Layout } from '../components/Layout'
import { StatusLabel } from '../components/StatusLabel'
import { formatDateTime, words } from '../components/format'

// No NotRecorded: a tutor cannot set a record back to it (BR18).
const STATUSES: AttendanceStatus[] = ['Present', 'LateArrival', 'LeftEarly', 'Absent', 'AuthorisedAbsence']
const REASONS: CorrectionReason[] = [
  'RegistrationError', 'TechnicalProblem', 'LateArrival', 'AuthorisedAbsence',
  'IncorrectClassOrStudentSelection', 'Other',
]

export function ChangeStatusPage() {
  const state = useLocation().state as { row: RegisterRow; register: SessionRegister } | null
  const navigate = useNavigate()
  const [newStatus, setNewStatus] = useState<AttendanceStatus | null>(null)
  const [reason, setReason] = useState<CorrectionReason>('RegistrationError')
  const [explanation, setExplanation] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  // Router state is lost on refresh; send the tutor back to pick the session again.
  if (state === null) return <Navigate to="/tutor/sessions" replace />
  const { row, register } = state
  const registerPath = `/tutor/sessions/${register.sessionId}`

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setError('')

    // Fast answers in the browser. The API's checks (BR18, BR21 in ApplyOverride) are the ones that count.
    if (newStatus === null) {
      setError('Choose a new status.')
      return
    }
    if (newStatus === row.status) {
      setError(`The status is already ${words(newStatus)}. Choose a different status.`)
      return
    }
    if (reason === 'Other' && explanation.trim() === '') {
      setError('Enter an explanation when the reason is Other.')
      return
    }

    setBusy(true)
    try {
      await apiFetch<void>(`/attendance/${row.recordId}/status`, {
        method: 'PUT',
        body: { newStatus, reason, explanation: reason === 'Other' ? explanation.trim() : null },
      })
      navigate(registerPath)
    } catch (e) {
      if (e instanceof ApiError && e.status === 400) setError(e.message)
      else if (e instanceof ApiError && e.status === 403) setError('You can only change records for sessions you teach.')
      else setError('Could not save the change. Please try again.')
      setBusy(false)
    }
  }

  return (
    <Layout title="Change status">
      <p><Link to={registerPath}>Back to register</Link></p>

      <dl>
        <dt>Student</dt>
        <dd>{row.studentName} ({row.universityId})</dd>
        <dt>Session</dt>
        <dd>{register.moduleCode} {words(register.sessionType)}, {formatDateTime(register.startsAt)}, {register.roomName}</dd>
        <dt>Current status</dt>
        <dd><StatusLabel status={row.status} /></dd>
      </dl>

      <form onSubmit={handleSubmit} noValidate>
        <fieldset>
          <legend>New status</legend>
          {STATUSES.map(s => (
            <label key={s} htmlFor={`status-${s}`}>
              <input
                type="radio"
                id={`status-${s}`}
                name="newStatus"
                value={s}
                checked={newStatus === s}
                onChange={() => setNewStatus(s)}
              />
              <StatusLabel status={s} />
            </label>
          ))}
        </fieldset>

        <label htmlFor="reason">Reason</label>
        <select id="reason" value={reason} onChange={e => setReason(e.target.value as CorrectionReason)}>
          {REASONS.map(r => <option key={r} value={r}>{words(r)}</option>)}
        </select>

        {reason === 'Other' && (
          <>
            <label htmlFor="explanation">Explanation</label>
            <textarea
              id="explanation"
              rows={3}
              value={explanation}
              onChange={e => setExplanation(e.target.value)}
              aria-describedby="explanation-hint"
            />
            <p id="explanation-hint" className="hint">Required when the reason is Other.</p>
          </>
        )}

        <p role="alert" className={error ? 'error' : undefined}>{error}</p>

        <button type="submit" className="primary" disabled={busy}>
          {busy ? 'Saving…' : 'Save change'}
        </button>{' '}
        <Link to={registerPath}>Cancel</Link>
      </form>
    </Layout>
  )
}
