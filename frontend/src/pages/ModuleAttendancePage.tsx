import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { apiFetch } from '../api/client'
import type { EnrolledModule, ModuleAttendance } from '../api/types'
import { Layout } from '../components/Layout'
import { StatusLabel } from '../components/StatusLabel'
import { formatDateTime, words } from '../components/format'

export function ModuleAttendancePage() {
  const [modules, setModules] = useState<EnrolledModule[] | null>(null)
  const [occurrenceId, setOccurrenceId] = useState<number | null>(null)
  const [attendance, setAttendance] = useState<ModuleAttendance | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    apiFetch<EnrolledModule[]>('/me/occurrences')
      .then(list => {
        setModules(list)
        if (list.length > 0) setOccurrenceId(list[0].occurrenceId)
      })
      .catch(() => setError('Could not load your modules. Please refresh the page.'))
  }, [])

  // Re-runs whenever the selected module changes.
  useEffect(() => {
    if (occurrenceId === null) return
    apiFetch<ModuleAttendance>(`/occurrences/${occurrenceId}/attendance`)
      .then(setAttendance)
      .catch(() => setError('Could not load attendance for this module.'))
  }, [occurrenceId])

  function changeModule(value: string) {
    setAttendance(null) // old module's figures vanish while loading
    setError('')
    setOccurrenceId(Number(value))
  }

  const nav = <p><Link to="/register">Register attendance</Link></p>

  if (modules === null) {
    return (
      <Layout title="My attendance">
        {nav}
        <p role="alert" className={error ? 'error' : undefined}>{error}</p>
        {!error && <p>Loading…</p>}
      </Layout>
    )
  }

  return (
    <Layout title="My attendance">
      {nav}
      <p role="alert" className={error ? 'error' : undefined}>{error}</p>

      {modules.length === 0 ? (
        <p>You are not enrolled on any modules.</p>
      ) : (
        <>
          <label htmlFor="module">Module</label>
          <select id="module" value={occurrenceId ?? ''} onChange={e => changeModule(e.target.value)}>
            {modules.map(m => (
              <option key={m.occurrenceId} value={m.occurrenceId}>
                {m.moduleCode} {m.moduleTitle} ({m.academicYear}, semester {m.semester})
              </option>
            ))}
          </select>

          {attendance === null ? (
            !error && <p>Loading…</p>
          ) : (
            <AttendanceSummary attendance={attendance} />
          )}
        </>
      )}
    </Layout>
  )
}

function AttendanceSummary({ attendance }: { attendance: ModuleAttendance }) {
  const { percentage, compliance, attendedCount, countedCount, authorisedAbsenceCount, sessions } = attendance

  return (
    <>
      <h2>Attendance</h2>
      {percentage === null ? (
        <p>No attendance to count yet.</p>
      ) : (
        <>
          <p className="percentage">{percentage.toFixed(0)}%</p>
          <p>
            {compliance === 'Compliant' ? (
              <><span className="status-icon" aria-hidden="true">✓</span> Compliant, 75% or above</>
            ) : (
              <><span className="status-icon" aria-hidden="true">!</span> Not compliant, below 75%</>
            )}
          </p>
        </>
      )}
      <p>
        Attended {attendedCount} of {countedCount} counted sessions.
        {authorisedAbsenceCount > 0 && ` ${authorisedAbsenceCount} authorised ${authorisedAbsenceCount === 1 ? 'absence is' : 'absences are'} not counted.`}
      </p>

      <h2>Sessions</h2>
      {sessions.length === 0 ? (
        <p>No sessions yet.</p>
      ) : (
        <ul>
          {sessions.map(s => (
            <li key={s.sessionId}>
              {formatDateTime(s.startsAt)}, {words(s.sessionType)}, {s.roomName}: <StatusLabel status={s.status} />
              {s.status === 'NotRecorded' && ' (session in progress)'}
            </li>
          ))}
        </ul>
      )}
    </>
  )
}
