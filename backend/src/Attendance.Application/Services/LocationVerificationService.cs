using Attendance.Application.Interfaces;
using Attendance.Application.Verification;
using Attendance.Domain.ValueObjects;
using Attendance.Domain.Entities;

namespace Attendance.Application.Services;

public class LocationVerificationService : ILocationVerificationService
{
    private readonly IPresenceVerificationStrategy _strategy;

    public LocationVerificationService(IPresenceVerificationStrategy strategy)
    {
        _strategy = strategy;
    }

    public VerificationResult Verify(Coordinates position, Room room)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
