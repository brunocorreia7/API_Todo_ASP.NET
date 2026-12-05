using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController(AuthSettings settings, TokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var suppliedUsername = Encoding.UTF8.GetBytes(request.Username);
        var expectedUsername = Encoding.UTF8.GetBytes(settings.Username);
        var suppliedPassword = Encoding.UTF8.GetBytes(request.Password);
        var expectedPassword = Encoding.UTF8.GetBytes(settings.Password);

        if (suppliedUsername.Length != expectedUsername.Length ||
            suppliedPassword.Length != expectedPassword.Length ||
            !CryptographicOperations.FixedTimeEquals(suppliedUsername, expectedUsername) ||
            !CryptographicOperations.FixedTimeEquals(suppliedPassword, expectedPassword))
            return Unauthorized();

        return Ok(new LoginResponse(tokenService.CreateToken(), "Bearer", TokenService.LifetimeMinutes * 60));
    }
}
