using AiEmailGenerator.Api.Common;
using AiEmailGenerator.Api.DTOs.Auth;
using AiEmailGenerator.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiEmailGenerator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);

        if (!result.Succeeded)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = result.Message,
                Errors = result.Errors
            });
        }

        return Ok(result.Response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (!result.Succeeded)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Message = result.Message,
                Errors = result.Errors
            });
        }

        return Ok(result.Response);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new ApiSuccessResponse
        {
            Message = "Logged out successfully."
        });
    }
}