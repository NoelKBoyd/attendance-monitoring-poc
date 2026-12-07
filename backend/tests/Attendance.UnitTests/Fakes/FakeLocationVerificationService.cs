using Attendance.Application.Interfaces;
using Attendance.Application.Verification;
using Attendance.Domain.Entities;
using Attendance.Domain.ValueObjects;

namespace Attendance.UnitTests.Fakes;

// Returns a preset result instead of doing the geofence maths, so service tests
// don't depend on GeofenceStrategy. Calls counts how often Verify was used.
public class FakeLocationVerificationService : ILocationVerificationService
{
    private readonly VerificationResult _result;

    public FakeLocationVerificationService(VerificationResult result)
    {
        _result = result;
    }

    public int Calls { get; private set; }

    public VerificationResult Verify(Coordinates position, Room room)
    {
        Calls++;
        return _result;
    }
}
