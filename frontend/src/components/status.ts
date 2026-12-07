import type { AttendanceStatus } from '../api/types'

// The legend wireframe: every status is an icon shape plus words, never colour alone (BR22, WCAG 1.4.1).
// The icon is hidden from screen readers because the words already say it.
export const STATUS: Record<AttendanceStatus, { icon: string; label: string; className: string }> = {
  Present: { icon: '✓', label: 'Present', className: 'status-strong' },
  LateArrival: { icon: '▲', label: 'Late Arrival', className: 'status-medium' },
  LeftEarly: { icon: '▼', label: 'Left Early', className: 'status-light' },
  Absent: { icon: '✕', label: 'Absent', className: 'status-strong' },
  AuthorisedAbsence: { icon: 'A', label: 'Authorised Absence', className: 'status-strong' },
  NotRecorded: { icon: '–', label: 'Not Recorded', className: 'status-medium' },
}

export function statusLabel(status: AttendanceStatus): string {
  return STATUS[status].label
}

