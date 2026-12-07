using Attendance.Domain.Common;

namespace Attendance.Domain.Entities;

public class AppUser
{
    public long UserId { get; private set; }
    public string UniversityId { get; private set; } = string.Empty; // unique
    public string DisplayName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public List<Role> Roles { get; private set; } = new();

    private AppUser() { } // for Entity Framework Core

    public AppUser(string universityId, string displayName, string passwordHash, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(universityId))
        {
            throw new ArgumentException("University id is required.", nameof(universityId));
        }
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }
        UniversityId = universityId;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        CreatedAt = UtcGuard.EnsureUtc(createdAt, nameof(createdAt));
    }
}
