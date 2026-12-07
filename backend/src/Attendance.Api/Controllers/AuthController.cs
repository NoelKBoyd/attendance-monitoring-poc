using Attendance.Application.Dtos;
using Attendance.Application.Exceptions;
using Attendance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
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
    [AllowAnonymous] // nobody has a token before logging in
    public async Task<ActionResult<AuthResult>> Login(LoginRequest request)
    {
        try
        {
            var result = await _authenticationService.AuthenticateAsync(request);
            return Ok(result);
        }
        catch (InvalidCredentialsException)
        {
            return Unauthorized();
        }
    }
}
