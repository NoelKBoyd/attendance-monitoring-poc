// Mirrors the API's data transfer objects. Enum values travel as names (JsonStringEnumConverter).

export type AttendanceStatus =
  | 'Present' | 'Absent' | 'AuthorisedAbsence' | 'LateArrival' | 'LeftEarly' | 'NotRecorded'
export type AttendanceSource = 'StudentRegistration' | 'TutorOverride' | 'SystemAutoAbsence'
export type SessionType = 'Lab' | 'Seminar' | 'Lecture' | 'Other'
export type SessionState = 'Upcoming' | 'InProgress' | 'FinalisationPending' | 'Finalised'
export type ComplianceStatus = 'Compliant' | 'NonCompliant'
export type CorrectionReason =
  | 'RegistrationError' | 'TechnicalProblem' | 'LateArrival' | 'AuthorisedAbsence'
  | 'IncorrectClassOrStudentSelection' | 'Other'
export type ChangeType = 'Creation' | 'Override' | 'AutoAbsence'
export type VerificationOutcome = 'InsideRadius' | 'OutsideRadius' | 'PermissionDenied' | 'PositionUnavailable'
export type RefusalReason = 'RecordMissing' | 'SessionClosed' | 'AttemptLimit' | 'AlreadyRegistered'
export type LocationError = 'PermissionDenied' | 'PositionUnavailable' | 'Timeout'

export interface AuthResult { token: string; expiresAt: string; displayName: string; roles: string[] }

export interface OpenSession {
  sessionId: number; moduleCode: string; moduleTitle: string; sessionType: SessionType
  startsAt: string; endsAt: string; roomName: string; status: AttendanceStatus
}
export interface RegistrationResult {
  succeeded: boolean; outcome: VerificationOutcome | null; reason: RefusalReason | null; attemptsLeft: number
}

export interface EnrolledModule {
  occurrenceId: number; moduleCode: string; moduleTitle: string; academicYear: string; semester: number
}
export interface SessionAttendance {
  sessionId: number; startsAt: string; sessionType: SessionType; roomName: string; status: AttendanceStatus
}
export interface ModuleAttendance {
  percentage: number | null; compliance: ComplianceStatus | null
  attendedCount: number; countedCount: number; authorisedAbsenceCount: number
  sessions: SessionAttendance[]
}

export interface TutorSession {
  sessionId: number; moduleCode: string; sessionType: SessionType; startsAt: string; roomName: string; state: SessionState
}
export interface RegisterRow {
  recordId: number; studentName: string; universityId: string
  status: AttendanceStatus; source: AttendanceSource; lastChanged: string
}
export interface SessionRegister {
  sessionId: number; moduleCode: string; moduleTitle: string; sessionType: SessionType
  startsAt: string; endsAt: string; roomName: string; state: SessionState; rows: RegisterRow[]
}
export interface HistoryEntry {
  changeType: ChangeType; previousStatus: AttendanceStatus | null; newStatus: AttendanceStatus
  reason: CorrectionReason | null; explanation: string | null; changedBy: string; changedAt: string
}
