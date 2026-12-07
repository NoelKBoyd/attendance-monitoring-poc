using System.Security.Claims;
using System.Text;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Attendance.Infrastructure.Security;

public class JwtTokenIssuer : ITokenIssuer
{
    private readonly JwtOptions _options;
    private readonly IClock _clock;

    public JwtTokenIssuer(JwtOptions options, IClock clock)
    {
        _options = options;
        _clock = clock;
    }

    public (string Token, DateTime ExpiresAt) Issue(AppUser user, IReadOnlyList<Role> roles)
    {
        var expiresAt = _clock.UtcNow.AddMinutes(_options.LifetimeMinutes);

        // Claims = facts the token carries. "sub" is the user id the controllers read.
        var claims = new List<Claim>
        {
            new("sub", user.UserId.ToString()),
            new("name", user.DisplayName)
        };
        foreach (var role in roles)
        {
            claims.Add(new Claim("role", role.Name));
        }

        // The key signs the token so nobody can edit it (for example change "sub" to another student).
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
}