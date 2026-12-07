namespace Attendance.Domain.Entities;

public class Role
{
    public long RoleId { get; private set; }
    public string Name { get; private set; } = string.Empty; // unique

    private Role() { } // for Entity Framework Core

    public Role(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Role name is required.", nameof(name));
        }
        Name = name;
    }
}
