using Attendance.Application.Dtos;
using Attendance.Application.Exceptions;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Attendance.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenIssuer _tokenIssuer;

    public AuthenticationService(IUserRepository userRepository, ITokenIssuer tokenIssuer)
    {
        _userRepository = userRepository;
        _tokenIssuer = tokenIssuer;
    }

    public Task<AuthResult> AuthenticateAsync(LoginRequest request)
    {
        // Unknown id and wrong password throw the same exception, so callers
        // cannot use this endpoint to discover which university ids exist.
        var user = _userRepository.FindByUniversityId(request.UniversityId)
            ?? throw new InvalidCredentialsException();

        var hasher = new PasswordHasher<AppUser>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new InvalidCredentialsException();
        }

        var roles = _userRepository.GetRoles(user.UserId);
        var (token, expiresAt) = _tokenIssuer.Issue(user, roles);

        var authResult = new AuthResult(
            token,
            expiresAt,
            user.DisplayName,
            roles.Select(r => r.Name).ToList());

        return Task.FromResult(authResult);
    }
}
