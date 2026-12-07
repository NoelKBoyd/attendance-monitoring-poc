namespace Attendance.Domain.Entities;

public class Module
{
    public long ModuleId { get; private set; }
    public string Code { get; private set; } = string.Empty; // unique
    public string Title { get; private set; } = string.Empty;

    private Module() { } // for Entity Framework Core

    public Module(string code, string title)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Module code is required.", nameof(code));
        }
        Code = code;
        Title = title;
    }
}
