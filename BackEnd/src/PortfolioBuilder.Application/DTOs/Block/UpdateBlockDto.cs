namespace PortfolioBuilder.Application.DTOs.Block;

public class UpdateBlockDto
{
    public int? SortOrder { get; set; }
    public bool? IsVisible { get; set; }
    public string? Content { get; set; }
}
