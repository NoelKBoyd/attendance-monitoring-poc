using Attendance.Domain.Entities;

namespace Attendance.Application.Interfaces;

public interface IUserRepository
{
    AppUser? FindByUniversityId(string universityId);
    IReadOnlyList<Role> GetRoles(long userId);
    bool IsEnrolled(long userId, long occurrenceId);
    // Enrolment is a user-to-occurrence link, so it belongs here next to IsEnrolled.
    IReadOnlyList<ModuleOccurrence> GetEnrolledOccurrences(long userId);
    bool IsSessionTutor(long userId, long sessionId);
    // session_tutor is a user-to-session link, so it sits next to IsSessionTutor.
    IReadOnlyList<TeachingSession> GetTutoredSessions(long userId);
}
