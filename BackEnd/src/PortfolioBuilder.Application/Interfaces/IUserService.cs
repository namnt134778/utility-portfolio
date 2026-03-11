using PortfolioBuilder.Application.DTOs.User;

namespace PortfolioBuilder.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto?> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<UserResponseDto?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<UserResponseDto?> UpdateAsync(Guid userId, UpdateUserDto dto, CancellationToken ct = default);
    Task<UserResponseDto> EnsureProfileAsync(Guid id, string? email, string? fullName, string? avatarUrl, CancellationToken ct = default);
}
