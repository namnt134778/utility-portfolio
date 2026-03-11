using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Application.Common;
using PortfolioBuilder.Application.DTOs.User;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.API.Controllers;

[ApiController]
[Route("api/v1/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService) => _userService = userService;

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetMe(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var id))
            return Ok(ApiResponse<UserResponseDto>.Fail("Unauthorized"));
        var user = await _userService.GetByIdAsync(id, ct);
        if (user == null) return Ok(ApiResponse<UserResponseDto>.Fail("Profile not found"));
        return Ok(ApiResponse<UserResponseDto>.Ok(user));
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> UpdateMe([FromBody] UpdateUserDto dto, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var id))
            return Ok(ApiResponse<UserResponseDto>.Fail("Unauthorized"));
        var user = await _userService.UpdateAsync(id, dto, ct);
        if (user == null) return Ok(ApiResponse<UserResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<UserResponseDto>.Ok(user));
    }

    [HttpGet("{username}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetByUsername(string username, CancellationToken ct)
    {
        var user = await _userService.GetByUsernameAsync(username, ct);
        if (user == null) return Ok(ApiResponse<UserResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<UserResponseDto>.Ok(user));
    }
}
