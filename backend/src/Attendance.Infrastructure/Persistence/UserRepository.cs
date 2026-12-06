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
    public AppUser? FindByUniversityId(string universityId) => throw new NotImplementedException();
    public IReadOnlyList<Role> GetRoles(long userId) => throw new NotImplementedException();
    public bool IsEnrolled(long userId, long occurrenceId) => throw new NotImplementedException();
    public bool IsSessionTutor(long userId, long sessionId) => throw new NotImplementedException();
}
