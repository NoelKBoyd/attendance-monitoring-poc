using Attendance.Application.Interfaces;
using Attendance.Domain.ValueObjects;
using Attendance.Domain.Entities;

namespace Attendance.Application.Verification;

public class GeofenceStrategy : IPresenceVerificationStrategy
{
    public VerificationResult Check(Coordinates position, Room room)
    {
        // TODO (Noel): distance from the room centre compared with room.RadiusMetres
        throw new NotImplementedException();
    }
}
