using Attendance.Domain.Enums;

namespace Attendance.Application.Dtos;

// A session the student can register for right now, with what the Register Attendance header shows.
public sealed record OpenSessionDto(
    long SessionId, string ModuleCode, string ModuleTitle, SessionType SessionType,
    DateTime StartsAt, DateTime EndsAt, string RoomName, AttendanceStatus Status);
