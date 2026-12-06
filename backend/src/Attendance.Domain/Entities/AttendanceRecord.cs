using Attendance.Domain.Enums;

namespace Attendance.Domain.Entities;

public class AttendanceRecord
{
    public long RecordId { get; private set; }
    public long StudentUserId { get; private set; }
    public long SessionId { get; private set; }
    public AttendanceStatus Status { get; private set; }
    public AttendanceSource Source { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation used by the Register Attendance sequence diagram (record.Session)
    public TeachingSession Session { get; private set; } = null!;

    private AttendanceRecord() { } // for Entity Framework Core

    // Rules on the diagram:
    //   BR17: a valid registration records Present.
    public AttendanceHistoryEntry ApplyRegistration(VerificationOutcome outcome, DateTime at)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }

    //   BR18: NotRecorded is never an override target. Other requires an explanation.
    public AttendanceHistoryEntry ApplyOverride(AttendanceStatus newStatus, CorrectionReason reason, string? explanation,
        long byUserId, DateTime at)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }

    public AttendanceHistoryEntry FinaliseAsAbsent(DateTime at)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
