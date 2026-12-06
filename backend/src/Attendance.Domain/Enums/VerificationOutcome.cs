namespace Attendance.Domain.Enums;

// Values start at 1 to match the seeded lookup table ids.
public enum VerificationOutcome
{
    InsideRadius = 1,
    OutsideRadius,
    PermissionDenied,
    PositionUnavailable
}
