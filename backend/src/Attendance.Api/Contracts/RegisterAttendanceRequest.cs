namespace Attendance.Api.Contracts;

// The student id is NOT in here: it comes from the token, never the request body.
public sealed record RegisterAttendanceRequest(
    decimal? Latitude,
    decimal? Longitude,
    LocationError? LocationError
);