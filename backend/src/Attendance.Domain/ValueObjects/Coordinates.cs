namespace Attendance.Domain.ValueObjects;

// Value object: crosses the boundary in a registration request but is never persisted.
public sealed record Coordinates(decimal Latitude, decimal Longitude);
