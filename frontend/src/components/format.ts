// Times arrive from the API in UTC ("...Z"). toLocaleString shows them in the user's own time zone.

export function formatDateTime(utc: string): string {
  return new Date(utc).toLocaleString('en-GB', { weekday: 'short', day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' })
}

export function formatTime(utc: string): string {
  return new Date(utc).toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' })
}

// Turns "AuthorisedAbsence" into "Authorised absence" for enum names shown as text.
export function words(name: string): string {
  const spaced = name.replace(/([a-z])([A-Z])/g, '$1 $2').toLowerCase()
  return spaced.charAt(0).toUpperCase() + spaced.slice(1)
}
