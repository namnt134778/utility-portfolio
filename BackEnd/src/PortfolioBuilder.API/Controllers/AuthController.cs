using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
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
    private readonly IConfiguration _configuration;

    public AuthController(IUserService userService, IAuthService authService, IConfiguration configuration)
    {
        _userService = userService;
        _authService = authService;
        _configuration = configuration;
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

    [HttpGet("google")]
    [AllowAnonymous]
    public IActionResult GoogleLogin([FromQuery] string? redirect)
    {
        // Sau này sẽ build URL Google OAuth thật. Hiện tại redirect thẳng về callback để test flow.
        var callbackUrl = Url.Action(
            "GoogleCallback",
            "Auth",
            new { code = "dummy-code", state = redirect },
            Request.Scheme
        );

        return Redirect(callbackUrl!);
    }

    [HttpGet("google/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleCallback([FromQuery] string code, [FromQuery] string? state, CancellationToken ct)
    {
        // TODO: Đổi 'code' lấy token và profile từ Google. Hiện tại mock user để hoàn thiện flow.
        var googleUserId = Guid.NewGuid();
        var email = "google-user@example.com";
        var fullName = "Google User";
        string? avatarUrl = null;

        var profile = await _userService.EnsureProfileAsync(googleUserId, email, fullName, avatarUrl, ct);

        var jwtSection = _configuration.GetSection("Authentication:Jwt");
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["SigningKey"] ?? throw new InvalidOperationException("Authentication:Jwt:SigningKey is required")));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, profile.Id.ToString()),
            new Claim(ClaimTypes.Email, profile.Email ?? string.Empty),
            new Claim(ClaimTypes.Name, profile.FullName ?? string.Empty),
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        Response.Cookies.Append(
            "auth_token",
            accessToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddHours(8),
                Path = "/"
            }
        );

        var frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL")
                          ?? "http://localhost:3000";

        var redirectPath = string.IsNullOrEmpty(state) ? "/dashboard" : state;
        return Redirect($"{frontendUrl}{redirectPath}");
    }
}
