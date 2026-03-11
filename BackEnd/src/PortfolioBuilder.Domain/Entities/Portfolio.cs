namespace PortfolioBuilder.Domain.Entities;

public class Portfolio
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? TemplateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Status { get; set; } = "draft";
    public string? CustomDomain { get; set; }
    public string? ThemeConfig { get; set; } // JSONB
    public string? SeoConfig { get; set; }   // JSONB
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Template? Template { get; set; }
    public ICollection<PortfolioBlock> Blocks { get; set; } = new List<PortfolioBlock>();
}
