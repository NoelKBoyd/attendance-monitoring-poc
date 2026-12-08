using Attendance.Domain.Enums;

namespace Attendance.Application.Dtos;

// What the Tutor Session Register screen needs: a header line and one row per student.
public sealed record SessionRegisterDto(
    long SessionId,
    string ModuleCode,
    string ModuleTitle,
    SessionType SessionType,
    DateTime StartsAt,
    DateTime EndsAt,
    string RoomName,
    SessionState State,
    IReadOnlyList<RegisterRowDto> Rows);

// One row of the register table.
public sealed record RegisterRowDto(
    long RecordId,
    string StudentName,
    string UniversityId,
    AttendanceStatus Status,
    AttendanceSource Source,
    DateTime LastChanged);
