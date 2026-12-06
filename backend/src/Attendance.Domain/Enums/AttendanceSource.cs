namespace Attendance.Domain.Enums;

// Values start at 1 to match the seeded lookup table ids.
public enum AttendanceSource
{
    StudentRegistration = 1,
    TutorOverride,
    SystemAutoAbsence
}
