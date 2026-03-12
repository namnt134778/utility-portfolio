using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Application.Common;
using PortfolioBuilder.Application.DTOs.User;
using PortfolioBuilder.Application.DTOs.Auth;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;

    public AuthController(IUserService userService, IAuthService authService)
    {
        _userService = userService;
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(dto, ct);
        if (result is null)
        {
            return Ok(ApiResponse<LoginResponseDto>.Fail("Invalid email or password"));
        }

        return Ok(ApiResponse<LoginResponseDto>.Ok(result));
    }

    [HttpPost("verify-token")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> VerifyToken(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var id))
            return Ok(ApiResponse<UserResponseDto>.Fail("Invalid token"));
        var user = await _userService.GetByIdAsync(id, ct);
        if (user == null)
            user = await _userService.EnsureProfileAsync(id, User.FindFirstValue(ClaimTypes.Email), User.FindFirstValue(ClaimTypes.Name), null, ct);
        return Ok(ApiResponse<UserResponseDto>.Ok(user));
    }
}
