namespace PortfolioBuilder.Application.DTOs.Block;

public class CreateBlockDto
{
    public string BlockType { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Content { get; set; } = "{}";
}
