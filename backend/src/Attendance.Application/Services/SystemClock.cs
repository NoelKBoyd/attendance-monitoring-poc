using Attendance.Application.Interfaces;

namespace Attendance.Application.Services;

public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
