using Attendance.Application.Interfaces;
using Attendance.Domain.ValueObjects;
using Attendance.Domain.Entities;
using Attendance.Domain.Enums;

namespace Attendance.Application.Verification;

public class GeofenceStrategy : IPresenceVerificationStrategy
{
    private const double EarthRadiusMetres = 6_371_000;

    public VerificationResult Check(Coordinates position, Room room)
    {
        double lat1 = DegreesToRadians(position.Latitude);
        double lon1 = DegreesToRadians(position.Longitude);
        double lat2 = DegreesToRadians(room.Latitude);
        double lon2 = DegreesToRadians(room.Longitude);

        double deltaLat = lat2 - lat1;
        double deltaLon = lon2 - lon1;

        double sinHalfLat = Math.Sin(deltaLat / 2);
        double sinHalfLon = Math.Sin(deltaLon / 2);

        double a = sinHalfLat * sinHalfLat +
                   Math.Cos(lat1) * Math.Cos(lat2) *
                   sinHalfLon * sinHalfLon;

        double distance = 2 * EarthRadiusMetres * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        double roundedDistance = Math.Round(distance);

        var outcome = roundedDistance <= room.RadiusMetres
            ? VerificationOutcome.InsideRadius
            : VerificationOutcome.OutsideRadius;

        short cappedDistance = (short)Math.Min(roundedDistance, short.MaxValue);

        return new VerificationResult(outcome, cappedDistance);
    }

    private static double DegreesToRadians(decimal degrees) => (double)degrees * Math.PI / 180.0;
}
