namespace PortfolioBuilder.Domain.Entities;

public class PortfolioBlock
{
    public Guid Id { get; set; }
    public Guid PortfolioId { get; set; }
    public string BlockType { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public string Content { get; set; } = "{}"; // JSONB flexible per block type
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Portfolio Portfolio { get; set; } = null!;
}
