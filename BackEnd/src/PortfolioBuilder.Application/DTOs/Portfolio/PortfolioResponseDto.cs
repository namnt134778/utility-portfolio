using PortfolioBuilder.Application.DTOs.Block;

namespace PortfolioBuilder.Application.DTOs.Portfolio;

public class PortfolioResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? TemplateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CustomDomain { get; set; }
    public string? ThemeConfig { get; set; }
    public string? SeoConfig { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<PortfolioBlockResponseDto>? Blocks { get; set; }
}
