namespace PortfolioBuilder.Application.DTOs.Portfolio;

public class CreatePortfolioDto
{
    public string Title { get; set; } = string.Empty;
    public Guid? TemplateId { get; set; }
}
