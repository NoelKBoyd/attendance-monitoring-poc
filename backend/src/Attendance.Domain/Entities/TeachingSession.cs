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

    public SessionState StateAt(DateTime now)
    {
        // TODO (Noel): work out Upcoming, InProgress, FinalisationPending or Finalised from the times
        throw new NotImplementedException();
    }

    public bool IsOpenForRegistration(DateTime now)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }

    public void MarkFinalised(DateTime at)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
