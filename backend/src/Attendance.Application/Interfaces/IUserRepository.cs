using Attendance.Domain.Entities;

namespace Attendance.Application.Interfaces;

public interface IUserRepository
{
    AppUser? FindByUniversityId(string universityId);
    IReadOnlyList<Role> GetRoles(long userId);
    bool IsEnrolled(long userId, long occurrenceId);
    bool IsSessionTutor(long userId, long sessionId);
}
