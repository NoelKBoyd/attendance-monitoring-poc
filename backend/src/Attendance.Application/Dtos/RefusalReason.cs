namespace Attendance.Application.Dtos;

public enum RefusalReason
{
    RecordMissing = 1,
    SessionClosed = 2,
    AttemptLimit = 3,
    AlreadyRegistered = 4
}