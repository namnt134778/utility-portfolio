using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Application.Common;
using PortfolioBuilder.Application.DTOs.User;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService) => _userService = userService;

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
