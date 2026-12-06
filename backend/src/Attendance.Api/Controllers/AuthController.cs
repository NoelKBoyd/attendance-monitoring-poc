using Attendance.Application.Dtos;
using Attendance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    // POST api/auth/login
    [HttpPost("login")]
    public Task<ActionResult<AuthResult>> Login(LoginRequest request)
    {
        // TODO (Noel)
        throw new NotImplementedException();
    }
}
