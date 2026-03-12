using PortfolioBuilder.Application.DTOs.User;

namespace PortfolioBuilder.Application.DTOs.Auth;

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public UserResponseDto User { get; set; } = null!;
}

