using PortfolioBuilder.Application.DTOs.Auth;

namespace PortfolioBuilder.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken ct = default);
}

