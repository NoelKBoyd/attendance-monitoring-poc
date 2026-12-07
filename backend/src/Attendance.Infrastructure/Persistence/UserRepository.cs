using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Attendance.Infrastructure.Persistence;

public class UserRepository : IUserRepository
{
    private readonly AttendanceDbContext _db;

    public UserRepository(AttendanceDbContext db)
    {
        _db = db;
    }

    // TODO (Noel): every method body below
    public AppUser? FindByUniversityId(string universityId)
    {
        return _db.Users.FirstOrDefault(u => u.UniversityId == universityId);
    }
    public IReadOnlyList<Role> GetRoles(long userId)
    {
        return _db.Users.Where(u => u.UserId == userId)
            .SelectMany(u => u.Roles)
            .ToList();

    }
    public bool IsEnrolled(long userId, long occurrenceId) => throw new NotImplementedException();
    public bool IsSessionTutor(long userId, long sessionId) => throw new NotImplementedException();

    public IReadOnlyList<ModuleOccurrence> GetEnrolledOccurrences(long userId)
    {
        // Enrolment has no navigation, so the sub-query becomes one SQL query with EXISTS.
        return _db.ModuleOccurrences
            .Include(o => o.Module)
            .Where(o => _db.Enrolments.Any(e => e.StudentUserId == userId && e.OccurrenceId == o.OccurrenceId))
            .OrderBy(o => o.Module.Code)
            .ToList();
    }
}
