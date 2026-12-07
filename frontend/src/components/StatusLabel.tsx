import type { AttendanceStatus } from '../api/types'
import { STATUS } from './status'

export function StatusLabel({ status }: { status: AttendanceStatus }) {
  const { icon, label, className } = STATUS[status]
  return (
    <span className={`status ${className}`}>
      <span className="status-icon" aria-hidden="true">{icon}</span> {label}
    </span>
  )
}
