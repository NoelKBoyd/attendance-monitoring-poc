namespace Attendance.Infrastructure.Persistence.Rows;

// The "tutors" link between AppUser and TeachingSession (session_tutor table). Persistence only.
public class SessionTutor
{
    public long SessionId { get; set; }
    public long UserId { get; set; }
}
