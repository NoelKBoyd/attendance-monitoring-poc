using Attendance.Domain.Enums;

namespace Attendance.Api.Contracts;

// Fields taken from IAttendanceService.OverrideStatusAsync on the class diagram
public sealed record ChangeStatusRequest(AttendanceStatus NewStatus, CorrectionReason Reason, string? Explanation);
