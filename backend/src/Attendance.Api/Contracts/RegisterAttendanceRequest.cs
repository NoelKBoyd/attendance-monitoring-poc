namespace Attendance.Api.Contracts;

// The student id is NOT in here: it comes from the token, never the request body.
// TODO (Noel): the position fields, and how a denied location permission is sent
public sealed record RegisterAttendanceRequest();
