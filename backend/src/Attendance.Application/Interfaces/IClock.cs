namespace Attendance.Application.Interfaces;

public interface IClock
{
    DateTime UtcNow { get; }
}
