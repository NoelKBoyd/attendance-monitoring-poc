namespace Attendance.Domain.Entities;

public class Role
{
    public long RoleId { get; private set; }
    public string Name { get; private set; } = string.Empty; // unique

    private Role() { } // for Entity Framework Core
}
