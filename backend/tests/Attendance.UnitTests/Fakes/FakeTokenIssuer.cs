using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;

namespace Attendance.UnitTests.Fakes;

// Returns a fixed token and expiry, so a test can check the service passes them through.
public class FakeTokenIssuer : ITokenIssuer
{
    public const string Token = "fake-token";
    public static readonly DateTime ExpiresAt = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

    public (string Token, DateTime ExpiresAt) Issue(AppUser user, IReadOnlyList<Role> roles) =>
        (Token, ExpiresAt);
}
