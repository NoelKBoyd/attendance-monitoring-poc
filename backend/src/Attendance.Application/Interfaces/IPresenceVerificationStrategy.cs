using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;

namespace Attendance.Application.Interfaces;

// Strategy pattern (ADR-005): swapping the presence check does not change AttendanceService.
public interface IPresenceVerificationStrategy
{
    VerificationOutcome Check(Coordinates position, Room room);
}
