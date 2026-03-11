using PortfolioBuilder.Application.DTOs.User;
using PortfolioBuilder.Application.Interfaces;
using PortfolioBuilder.Domain.Entities;

namespace PortfolioBuilder.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo) => _repo = repo;

    public async Task<UserResponseDto?> GetByIdAsync(Guid userId, CancellationToken ct = default)
    {
        var u = await _repo.GetByIdAsync(userId, ct);
        return u == null ? null : Map(u);
    }

    public async Task<UserResponseDto?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        var u = await _repo.GetByUsernameAsync(username, ct);
        return u == null ? null : Map(u);
    }

    public async Task<UserResponseDto?> UpdateAsync(Guid userId, UpdateUserDto dto, CancellationToken ct = default)
    {
        var u = await _repo.GetByIdAsync(userId, ct);
        if (u == null) return null;
        if (dto.Username != null) u.Username = dto.Username;
        if (dto.FullName != null) u.FullName = dto.FullName;
        if (dto.AvatarUrl != null) u.AvatarUrl = dto.AvatarUrl;
        if (dto.Industry != null) u.Industry = dto.Industry;
        await _repo.UpdateAsync(u, ct);
        return Map(u);
    }

    public async Task<UserResponseDto> EnsureProfileAsync(Guid id, string? email, string? fullName, string? avatarUrl, CancellationToken ct = default)
    {
        var u = await _repo.GetByIdAsync(id, ct);
        if (u != null) return Map(u);
        var username = (email ?? id.ToString()).Split('@')[0].Replace(".", "-").ToLowerInvariant();
        var baseUsername = username;
        var i = 1;
        while (await _repo.GetByUsernameAsync(username, ct) != null)
            username = $"{baseUsername}{i++}";
        u = new User { Id = id, Username = username, FullName = fullName ?? email, AvatarUrl = avatarUrl };
        u = await _repo.CreateAsync(u, ct);
        return Map(u);
    }

    private static UserResponseDto Map(User u) => new() { Id = u.Id, Username = u.Username, FullName = u.FullName, AvatarUrl = u.AvatarUrl, Industry = u.Industry, CreatedAt = u.CreatedAt };
}
