namespace Attendance.Domain.Entities;

public class Module
{
    public long ModuleId { get; private set; }
    public string Code { get; private set; } = string.Empty; // unique
    public string Title { get; private set; } = string.Empty;

    private Module() { } // for Entity Framework Core
}
