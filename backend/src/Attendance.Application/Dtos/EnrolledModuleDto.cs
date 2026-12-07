namespace Attendance.Application.Dtos;

public sealed record EnrolledModuleDto(
    long OccurrenceId, string ModuleCode, string ModuleTitle, string AcademicYear, short Semester);
