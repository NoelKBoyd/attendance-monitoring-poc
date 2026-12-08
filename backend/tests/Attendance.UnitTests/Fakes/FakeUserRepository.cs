using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;

namespace Attendance.UnitTests.Fakes;

// In-memory stand-in for the user table. Tests set User and Roles.
// Only the methods AuthenticateAsync uses are implemented; anything else fails loudly.
public class FakeUserRepository : IUserRepository
{
    public AppUser? User { get; set; }
    public List<Role> Roles { get; } = new();

    public AppUser? FindByUniversityId(string universityId) =>
        User is not null && User.UniversityId == universityId ? User : null;

    public IReadOnlyList<Role> GetRoles(long userId) => Roles;

    public bool IsEnrolled(long userId, long occurrenceId) => throw new NotImplementedException();

    // Tests set this to say whether the acting user tutors the session.
    public bool TutorsSession { get; set; }
    public bool IsSessionTutor(long userId, long sessionId) => TutorsSession;
    public IReadOnlyList<TeachingSession> GetTutoredSessions(long userId) => throw new NotImplementedException();

    // Tests fill this to stand in for the student's enrolments.
    public List<ModuleOccurrence> EnrolledOccurrences { get; } = new();
    public IReadOnlyList<ModuleOccurrence> GetEnrolledOccurrences(long userId) => EnrolledOccurrences;
}
