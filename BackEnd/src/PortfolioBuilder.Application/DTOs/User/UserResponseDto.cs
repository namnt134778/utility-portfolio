namespace PortfolioBuilder.Application.DTOs.User;

public class UserResponseDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Industry { get; set; }
    public DateTime CreatedAt { get; set; }
}
