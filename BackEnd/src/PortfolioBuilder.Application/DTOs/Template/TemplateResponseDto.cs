namespace PortfolioBuilder.Application.DTOs.Template;

public class TemplateResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? Industry { get; set; }
    public string Config { get; set; } = "{}";
    public bool IsPremium { get; set; }
    public DateTime CreatedAt { get; set; }
}
