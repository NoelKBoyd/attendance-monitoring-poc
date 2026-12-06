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
}
