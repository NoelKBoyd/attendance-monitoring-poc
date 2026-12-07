using Attendance.Application.Verification;
using Attendance.Domain.Entities;
using Attendance.Domain.ValueObjects;

namespace Attendance.Application.Interfaces;

public interface ILocationVerificationService
{
    VerificationResult Verify(Coordinates position, Room room);
}
