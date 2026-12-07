using Attendance.Domain.Entities;

namespace Attendance.Application.Interfaces;

public interface ITokenIssuer
{
    (string Token, DateTime ExpiresAt) Issue(AppUser user, IReadOnlyList<Role> roles);
}