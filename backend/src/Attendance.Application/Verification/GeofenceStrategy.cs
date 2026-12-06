using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;
using Attendance.Domain.ValueObjects;

namespace Attendance.Application.Verification;

public class GeofenceStrategy : IPresenceVerificationStrategy
{
    public VerificationOutcome Check(Coordinates position, Room room)
    {
        // TODO (Noel): distance from the room centre compared with room.RadiusMetres
        throw new NotImplementedException();
    }
}
