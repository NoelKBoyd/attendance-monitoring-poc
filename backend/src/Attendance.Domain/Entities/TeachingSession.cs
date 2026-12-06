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

    private TeachingSession() { } // for Entity Framework Core

    public TeachingSession(long occurrenceId, long roomId, SessionType sessionType, DateTime startsAt, DateTime endsAt)
    {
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

    public SessionState StateAt(DateTime now)
    {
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

    public void MarkFinalised(DateTime at)
    {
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
