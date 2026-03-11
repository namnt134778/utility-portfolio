using PortfolioBuilder.Application.DTOs.Template;

namespace PortfolioBuilder.Application.Interfaces;

public interface ITemplateService
{
    Task<List<TemplateResponseDto>> GetAllAsync(string? industry, bool? isPremium, CancellationToken ct = default);
    Task<TemplateResponseDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
