using Attendance.Domain.Common;
using Attendance.Domain.Enums;

namespace Attendance.Domain.Entities;

// Append-only (NFR08): no public setters, no delete. Created only through the three factory methods.
public class AttendanceHistoryEntry
{
    public long HistoryId { get; private set; }
    public long RecordId { get; private set; }
    public ChangeType ChangeType { get; private set; }
    public AttendanceStatus? PreviousStatus { get; private set; }
    public AttendanceStatus NewStatus { get; private set; }
    public CorrectionReason? Reason { get; private set; }
    public string? Explanation { get; private set; }
    public long? ChangedByUserId { get; private set; }
    public DateTime ChangedAt { get; private set; }

    // Navigation for the correction history screen ("changed by" name). Null for automatic absence.
    public AppUser? ChangedBy { get; private set; }

    private AttendanceHistoryEntry() { } // for Entity Framework Core and the factories

    // Factory Method pattern
    public static AttendanceHistoryEntry ForCreation(long recordId, AttendanceStatus newStatus, long byUserId, DateTime at)
    {
        return new()
        {
            RecordId = recordId,
            ChangeType = ChangeType.Creation,
            NewStatus = newStatus,
            ChangedAt = UtcGuard.EnsureUtc(at, nameof(at)),
            ChangedByUserId = byUserId
        };
    }

    public static AttendanceHistoryEntry ForOverride(long recordId, AttendanceStatus previousStatus, AttendanceStatus newStatus,
        CorrectionReason reason, string? explanation, long byUserId, DateTime at)
    {
        return new()
        {
            RecordId = recordId,
            ChangeType = ChangeType.Override,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Reason = reason,
            Explanation = explanation,
            ChangedByUserId = byUserId,
            ChangedAt = UtcGuard.EnsureUtc(at, nameof(at))
        };
    }

    public static AttendanceHistoryEntry ForAutoAbsence(long recordId, AttendanceStatus previousStatus, DateTime at)
    {
        return new()
        {
            RecordId = recordId,
            ChangeType = ChangeType.AutoAbsence,
            PreviousStatus = previousStatus,
            NewStatus = AttendanceStatus.Absent,
            ChangedAt = UtcGuard.EnsureUtc(at, nameof(at))
        };
    }
}
