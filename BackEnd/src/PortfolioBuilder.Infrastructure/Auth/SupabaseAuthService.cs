using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using PortfolioBuilder.Application.DTOs.Auth;
using PortfolioBuilder.Application.DTOs.User;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.Infrastructure.Auth;

public class SupabaseAuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IUserService _userService;

    public SupabaseAuthService(
        IConfiguration configuration,
        IUserService userService)
    {
        _configuration = configuration;
        _userService = userService;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken ct = default)
    {
        var supabaseUrl = _configuration["Supabase:Url"] ?? throw new InvalidOperationException("Supabase:Url is required");
        var serviceRoleKey = _configuration["Supabase:ServiceRoleKey"] ?? throw new InvalidOperationException("Supabase:ServiceRoleKey is required");

        using var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Post, $"{supabaseUrl.TrimEnd('/')}/auth/v1/token");
        request.Content = JsonContent.Create(new
        {
            grant_type = "password",
            email = dto.Email,
            password = dto.Password
        });
        request.Headers.Add("apikey", serviceRoleKey);

        var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var json = await response.Content.ReadAsStringAsync(ct);
        var tokenResponse = JsonSerializer.Deserialize<SupabaseTokenResponse>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (tokenResponse is null || string.IsNullOrWhiteSpace(tokenResponse.AccessToken) || tokenResponse.User is null)
        {
            return null;
        }

        var userId = tokenResponse.User.Id;
        var email = tokenResponse.User.Email;
        var fullName = tokenResponse.User.FullName;
        var avatar = tokenResponse.User.AvatarUrl;

        UserResponseDto profile = await _userService.EnsureProfileAsync(userId, email, fullName, avatar, ct);

        return new LoginResponseDto
        {
            AccessToken = tokenResponse.AccessToken,
            User = profile
        };
    }

    private sealed class SupabaseTokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public SupabaseUser? User { get; set; }
    }

    private sealed class SupabaseUser
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? AvatarUrl { get; set; }
    }
}

