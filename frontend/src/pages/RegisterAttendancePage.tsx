import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { ApiError, apiFetch } from '../api/client'
import type { LocationError, OpenSession, RegistrationResult } from '../api/types'
import { Layout } from '../components/Layout'
import { StatusLabel } from '../components/StatusLabel'
import { formatDateTime, formatTime, words } from '../components/format'

// The nine states from the wireframe annotation. One union, so the page is only ever in one.
type Step = 'idle' | 'requesting' | 'checking' | 'denied' | 'outsideFirst' | 'outsideSecond'
  | 'registered' | 'notOpen' | 'alreadyRegistered'

const MESSAGES: Record<Step, string> = {
  idle: '',
  requesting: 'Asking your browser for your location…',
  checking: 'Checking your location…',
  denied: 'We could not get your location, so attendance was not registered. Allow location access for this site in your browser settings, or ask your tutor to record your attendance.',
  outsideFirst: 'Your location is outside the room. Move closer to the room and try again. You have one more attempt.',
  outsideSecond: 'Your location is still outside the room, and you have no attempts left. Ask your tutor to record your attendance.',
  registered: 'Attendance registered.',
  notOpen: 'This session is not open for registration. You can register only while the session is in progress.',
  alreadyRegistered: 'Your attendance for this session is already recorded.',
}

// Browser plumbing: wraps the callback API in a Promise.
function getPosition(): Promise<GeolocationPosition> {
  return new Promise((resolve, reject) =>
    navigator.geolocation.getCurrentPosition(resolve, reject, { enableHighAccuracy: true, timeout: 15000, maximumAge: 0 }))
}

function locationErrorName(error: unknown): LocationError {
  if (error instanceof GeolocationPositionError) {
    if (error.code === error.PERMISSION_DENIED) return 'PermissionDenied'
    if (error.code === error.TIMEOUT) return 'Timeout'
  }
  return 'PositionUnavailable'
}

function stepFor(result: RegistrationResult): Step {
  if (result.succeeded) return 'registered'
  if (result.reason === 'AlreadyRegistered') return 'alreadyRegistered'
  if (result.reason === 'SessionClosed' || result.reason === 'RecordMissing') return 'notOpen'
  if (result.outcome === 'OutsideRadius' && result.attemptsLeft > 0) return 'outsideFirst'
  if (result.outcome === 'OutsideRadius' || result.reason === 'AttemptLimit') return 'outsideSecond'
  return 'denied'
}

export function RegisterAttendancePage() {
  const [session, setSession] = useState<OpenSession | null | undefined>(undefined) // undefined = loading
  const [step, setStep] = useState<Step>('idle')
  const [error, setError] = useState('')

  useEffect(() => {
    apiFetch<OpenSession[]>('/me/open-sessions')
      .then(sessions => {
        const first = sessions[0] ?? null
        setSession(first)
        if (first === null) setStep('notOpen')
        else if (first.status !== 'NotRecorded') setStep('alreadyRegistered')
      })
      .catch(() => {
        setSession(null)
        setError('Could not load your sessions. Please refresh the page.')
      })
  }, [])

  async function register() {
    if (!session) return
    setError('')
    setStep('requesting')

    let body: { latitude: number; longitude: number } | { locationError: LocationError }
    try {
      const position = await getPosition()
      body = { latitude: position.coords.latitude, longitude: position.coords.longitude }
    } catch (e) {
      body = { locationError: locationErrorName(e) }
    }

    setStep('checking')
    try {
      const result = await apiFetch<RegistrationResult>(`/sessions/${session.sessionId}/attendance`, { method: 'POST', body })
      setStep(stepFor(result))
    } catch (e) {
      if (e instanceof ApiError && e.status === 409) {
        setStep('alreadyRegistered') // a double tap the database refused
      } else {
        setStep('idle')
        setError('Could not register your attendance. Please try again.')
      }
    }
  }

  const nav = <p><Link to="/attendance">View my attendance</Link></p>

  if (session === undefined) {
    return <Layout title="Register attendance"><p>Loading…</p></Layout>
  }

  const busy = step === 'requesting' || step === 'checking'
  const showButton = session !== null && (step === 'idle' || step === 'outsideFirst' || busy)

  return (
    <Layout title="Register attendance">
      {nav}

      {session && (
        <>
          <h2>{session.moduleCode} {session.moduleTitle}</h2>
          <p>
            {words(session.sessionType)}, {formatDateTime(session.startsAt)} to {formatTime(session.endsAt)}
            <br />
            Room: {session.roomName}
          </p>
          <p>
            Status: <StatusLabel status={step === 'registered' ? 'Present' : session.status} />
          </p>

          {showButton && (
            <>
              <h3>Why we need your location</h3>
              <p className="hint">
                Your browser will ask to share your location once. We check it only against this room's
                location to confirm you are in class, and we do not keep your coordinates.
                If you refuse, the page cannot ask again, so your tutor would need to record your attendance.
              </p>
            </>
          )}
        </>
      )}

      <p role="status">{MESSAGES[step]}</p>
      <p role="alert" className={error ? 'error' : undefined}>{error}</p>

      {showButton && (
        <button type="button" className="primary" onClick={register} disabled={busy}>
          {step === 'outsideFirst' ? 'Try again' : 'Register attendance'}
        </button>
      )}
    </Layout>
  )
}
