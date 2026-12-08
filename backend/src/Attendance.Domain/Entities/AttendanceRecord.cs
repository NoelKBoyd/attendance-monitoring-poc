using Attendance.Domain.Common;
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

    // Navigation for the session register (student name and university id)
    public AppUser Student { get; private set; } = null!;

    private AttendanceRecord() { } // for Entity Framework Core

    public AttendanceRecord(long studentUserId, long sessionId, DateTime createdAt)
    {
        UtcGuard.EnsureUtc(createdAt, nameof(createdAt));
        StudentUserId = studentUserId;
        SessionId = sessionId;
        Status = AttendanceStatus.NotRecorded; // BR16: all new records are NotRecorded, regardless of the source.
        Source = AttendanceSource.SystemAutoAbsence; // Assumption: the system creates the record at session open; the brief doesn't name a source for NotRecorded.
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    // Takes the TeachingSession itself, so record.Session is set without a database (used by the tests).
    public AttendanceRecord(long studentUserId, TeachingSession session, DateTime createdAt)
        : this(studentUserId, (session ?? throw new ArgumentNullException(nameof(session))).SessionId, createdAt)
    {
        Session = session;
    }

    // Rules on the diagram:
    //   BR17: a valid registration records Present.
    public AttendanceHistoryEntry ApplyRegistration(VerificationOutcome outcome, DateTime at)
    {
        UtcGuard.EnsureUtc(at, nameof(at));
        if (outcome != VerificationOutcome.InsideRadius)
        {
            throw new ArgumentException($"Cannot register attendance with outcome {outcome}.", nameof(outcome));
        }
        if (Status != AttendanceStatus.NotRecorded)
        {
            throw new InvalidOperationException($"Cannot register attendance when status is {Status}.");
        }

        Status = AttendanceStatus.Present;
        Source = AttendanceSource.StudentRegistration;
        UpdatedAt = at;

        return AttendanceHistoryEntry.ForCreation(RecordId, AttendanceStatus.Present, StudentUserId, at);
    }

    //   BR18: NotRecorded is never an override target. Other requires an explanation.
    public AttendanceHistoryEntry ApplyOverride(AttendanceStatus newStatus, CorrectionReason reason, string? explanation, long byUserId, DateTime at)
    {
        UtcGuard.EnsureUtc(at, nameof(at));
        if (newStatus == Status)
        {
            throw new InvalidOperationException($"Cannot override to the same status {newStatus}.");
        }
        if (newStatus == AttendanceStatus.NotRecorded)
        {
            throw new ArgumentException($"Cannot override to {newStatus}.", nameof(newStatus));
        }
        if (reason == CorrectionReason.Other && string.IsNullOrWhiteSpace(explanation))
        {
            throw new ArgumentException("Explanation is required for 'Other' correction reason.", nameof(explanation));
        }
        var previous = Status;
        Status = newStatus;
        Source = AttendanceSource.TutorOverride;
        UpdatedAt = at;

        return AttendanceHistoryEntry.ForOverride(RecordId, previous, newStatus, reason, explanation, byUserId, at);
    }

    public AttendanceHistoryEntry FinaliseAsAbsent(DateTime at)
    {
        UtcGuard.EnsureUtc(at, nameof(at));
        if (Status != AttendanceStatus.NotRecorded)
        {
            throw new InvalidOperationException($"Cannot finalise as absent when status is {Status}.");
        }
        var previous = Status;
        Status = AttendanceStatus.Absent;
        Source = AttendanceSource.SystemAutoAbsence;
        UpdatedAt = at;

        return AttendanceHistoryEntry.ForAutoAbsence(RecordId, previous, at);
    }



}
