using Attendance.Domain.Enums;

namespace Attendance.Application.Dtos;

// One row of the correction history (US027). ChangedBy is a display name, or "System" for automatic absence.
public sealed record HistoryEntryDto(
    ChangeType ChangeType,
    AttendanceStatus? PreviousStatus,
    AttendanceStatus NewStatus,
    CorrectionReason? Reason,
    string? Explanation,
    string ChangedBy,
    DateTime ChangedAt);
