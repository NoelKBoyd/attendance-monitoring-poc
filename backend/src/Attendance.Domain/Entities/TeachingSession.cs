using Attendance.Domain.Common;
using Attendance.Domain.Enums;

namespace Attendance.Domain.Entities;

public class TeachingSession
{
    public long SessionId { get; private set; }
    public long OccurrenceId { get; private set; }
    public long RoomId { get; private set; }
    public SessionType SessionType { get; private set; }
    public DateTime StartsAt { get; private set; }
    public DateTime EndsAt { get; private set; }
    public DateTime? OpenedAt { get; private set; }
    public DateTime? FinalisedAt { get; private set; }

    // Navigation used by the Register Attendance sequence diagram (session.Room)
    public Room Room { get; private set; } = null!;

    // Navigation for the register header (module code and title)
    public ModuleOccurrence Occurrence { get; private set; } = null!;

    private TeachingSession() { } // for Entity Framework Core

    public TeachingSession(long occurrenceId, long roomId, SessionType sessionType, DateTime startsAt, DateTime endsAt)
    {
        UtcGuard.EnsureUtc(startsAt, nameof(startsAt));
        UtcGuard.EnsureUtc(endsAt, nameof(endsAt));
        if (endsAt <= startsAt)
        {
            throw new ArgumentException("Session end time must be after start time.", nameof(endsAt));
        }
        OccurrenceId = occurrenceId;
        RoomId = roomId;
        SessionType = sessionType;
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    // Takes the Room itself, so session.Room is set without a database (used by the tests).
    public TeachingSession(long occurrenceId, Room room, SessionType sessionType, DateTime startsAt, DateTime endsAt)
        : this(occurrenceId, (room ?? throw new ArgumentNullException(nameof(room))).RoomId, sessionType, startsAt, endsAt)
    {
        Room = room;
    }

    public SessionState StateAt(DateTime now)
    {
        UtcGuard.EnsureUtc(now, nameof(now)); // comparing a local time with UTC times would give the wrong state silently
        if (FinalisedAt != null)
        {
            return SessionState.Finalised;
        }
        if (now < StartsAt)
        {
            return SessionState.Upcoming;
        }
        if (now < EndsAt)
        {
            return SessionState.InProgress;
        }
        return SessionState.FinalisationPending;
    }

    public bool IsOpenForRegistration(DateTime now) => StateAt(now) == SessionState.InProgress;

    public void MarkOpened(DateTime at)
    {
        UtcGuard.EnsureUtc(at, nameof(at));
        if (OpenedAt != null)
        {
            throw new InvalidOperationException("Session is already open.");
        }
        OpenedAt = at;
    }

    public void MarkFinalised(DateTime at)
    {
        UtcGuard.EnsureUtc(at, nameof(at));
        if (FinalisedAt != null)
        {
            throw new InvalidOperationException("Session is already finalised.");
        }
        if (at < EndsAt)
        {
            throw new InvalidOperationException("Cannot finalise session before it has ended.");
        }
        FinalisedAt = at;
    }
}
