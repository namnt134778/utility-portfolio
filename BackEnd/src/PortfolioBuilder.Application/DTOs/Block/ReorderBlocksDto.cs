namespace PortfolioBuilder.Application.DTOs.Block;

public class ReorderBlocksDto
{
    public List<BlockOrderItem> Items { get; set; } = new();
}

public class BlockOrderItem
{
    public Guid Id { get; set; }
    public int SortOrder { get; set; }
}
