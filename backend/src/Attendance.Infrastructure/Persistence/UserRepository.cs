using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;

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
}
