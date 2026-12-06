using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;

namespace Attendance.Application.Interfaces;

public interface ILocationVerificationService
{
    VerificationOutcome Verify(Coordinates position, Room room);
}
