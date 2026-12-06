using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;

namespace Attendance.Application.Services;

public class LocationVerificationService : ILocationVerificationService
{
    private readonly IPresenceVerificationStrategy _strategy;

    public LocationVerificationService(IPresenceVerificationStrategy strategy)
    {
        _strategy = strategy;
    }

    public VerificationOutcome Verify(Coordinates position, Room room)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
