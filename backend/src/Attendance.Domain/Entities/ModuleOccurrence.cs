namespace Attendance.Domain.Entities;

public class ModuleOccurrence
{
    public long OccurrenceId { get; private set; }
    public long ModuleId { get; private set; }
    public string AcademicYear { get; private set; } = string.Empty;
    public short Semester { get; private set; }

    public Module Module { get; private set; } = null!;

    private ModuleOccurrence() { } // for Entity Framework Core

    // Takes the Module itself, so occurrence.Module is set without a database (used by the tests).
    public ModuleOccurrence(Module module, string academicYear, short semester)
    {
        Module = module ?? throw new ArgumentNullException(nameof(module));
        if (string.IsNullOrWhiteSpace(academicYear))
        {
            throw new ArgumentException("Academic year is required.", nameof(academicYear));
        }
        ModuleId = module.ModuleId;
        AcademicYear = academicYear;
        Semester = semester;
    }
}
