using Attendance.Application.Dtos;

namespace Attendance.Application.Interfaces;

public interface IAuthenticationService
{
    Task<AuthResult> AuthenticateAsync(LoginRequest request);
}
