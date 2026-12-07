import { useEffect, useRef, type ReactNode } from 'react'
import { useNavigate } from 'react-router'
import { useAuth } from '../auth/AuthContext'

// Header from the wireframes ("Name • Role • Sign out") plus the page heading.
// On every new page: sets the browser tab title and moves focus to the heading,
// so a screen reader user hears where they are (WCAG 2.4.2, 2.4.3).
export function Layout({ title, children }: { title: string; children: ReactNode }) {
  const { session, logout } = useAuth()
  const navigate = useNavigate()
  const headingRef = useRef<HTMLHeadingElement>(null)

  useEffect(() => {
    document.title = `${title} | Attendance Monitoring System`
    headingRef.current?.focus()
  }, [title])

  function signOut() {
    logout()
    navigate('/login')
  }

  return (
    <>
      <a className="skip-link" href="#main">Skip to main content</a>
      <header className="app-header">
        <span className="app-name">Attendance Monitoring System</span>
        {session && (
          <span>
            {session.displayName} • {session.roles.join(', ')} •{' '}
            <button type="button" className="link-button" onClick={signOut}>Sign out</button>
          </span>
        )}
      </header>
      <main id="main">
        <h1 ref={headingRef} tabIndex={-1}>{title}</h1>
        {children}
      </main>
    </>
  )
}
