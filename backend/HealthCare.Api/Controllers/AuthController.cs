using System.Security.Claims;
using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Returns starter demo credentials for each role to make local testing easy.
    /// </summary>
    [HttpGet("demo-users")]
    public ActionResult<List<DemoUserDto>> GetDemoUsers()
    {
        return Ok(_authService.GetDemoUsers());
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserDto> GetCurrentUser()
    {
        var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        return Ok(new UserDto
        {
            Id = userId,
            FullName = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty
        });
    }
}
