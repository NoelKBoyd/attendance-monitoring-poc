using Attendance.Application.Interfaces;

namespace Attendance.UnitTests.Fakes;

// A clock frozen at a chosen UTC time, so a test decides whether the session is open.
public class FakeClock : IClock
{
    public FakeClock(DateTime utcNow)
    {
        if (utcNow.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("FakeClock needs a UTC time.", nameof(utcNow));
        }
        UtcNow = utcNow;
    }

    public DateTime UtcNow { get; }
}
