using Attendance.Domain.Enums;

namespace Attendance.Application.Dtos;

// What the Module Attendance screen needs. Percentage and Compliance are null
// when there is nothing to count yet, so the screen shows "no data" instead of 0%.
public sealed record ModuleAttendanceDto(
    decimal? Percentage,
    ComplianceStatus? Compliance,
    int AttendedCount,
    int CountedCount,
    int AuthorisedAbsenceCount,
    IReadOnlyList<SessionAttendanceDto> Sessions)
{
    public static ModuleAttendanceDto Empty() =>
        new(null, null, 0, 0, 0, new List<SessionAttendanceDto>());
}

// One row in the session list on the wireframe.
public sealed record SessionAttendanceDto(
    long SessionId,
    DateTime StartsAt,
    SessionType SessionType,
    string RoomName,
    AttendanceStatus Status);