using System.Text.Json.Serialization;

namespace Attendance.Api.Contracts;

public enum LocationError 
{
    PermissionDenied = 1,
    PositionUnavailable = 2,
    Timeout = 3,
}