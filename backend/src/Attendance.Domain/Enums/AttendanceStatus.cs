namespace Attendance.Domain.Enums;

// Values start at 1 to match the seeded lookup table ids.
public enum AttendanceStatus
{
    Present = 1,
    Absent,
    AuthorisedAbsence,
    LateArrival,
    LeftEarly,
    NotRecorded
}
