using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;

namespace Attendance.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;

    public AuthenticationService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<AuthResult> AuthenticateAsync(LoginRequest request)
    {
        // TODO (Noel): check the password hash and issue a token
        throw new NotImplementedException();
    }
}
