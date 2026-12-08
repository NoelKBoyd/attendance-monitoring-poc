using Attendance.Domain.Enums;

namespace Attendance.Application.Dtos;

// One entry in the tutor's "my sessions" list, so the tutor can pick a register to open.
public sealed record TutorSessionDto(
    long SessionId,
    string ModuleCode,
    SessionType SessionType,
    DateTime StartsAt,
    string RoomName,
    SessionState State);
