namespace Attendance.Domain.Entities;

public class ModuleOccurrence
{
    public long OccurrenceId { get; private set; }
    public long ModuleId { get; private set; }
    public string AcademicYear { get; private set; } = string.Empty;
    public short Semester { get; private set; }

    public Module Module { get; private set; } = null!;

    private ModuleOccurrence() { } // for Entity Framework Core
}
