namespace PortfolioBuilder.Application.DTOs.Block;

public class PortfolioBlockResponseDto
{
    public Guid Id { get; set; }
    public Guid PortfolioId { get; set; }
    public string BlockType { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; }
    public string Content { get; set; } = "{}";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
