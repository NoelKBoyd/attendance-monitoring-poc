namespace Attendance.Application.Dtos;

// TODO (Noel): add the fields (for example the token and the user's roles)
public sealed record AuthResult(string Token, DateTime ExpiresAt, string DisplayName, IReadOnlyList<string> Roles);
