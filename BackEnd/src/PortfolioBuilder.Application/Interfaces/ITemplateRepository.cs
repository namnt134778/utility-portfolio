using PortfolioBuilder.Domain.Entities;

namespace PortfolioBuilder.Application.Interfaces;

public interface ITemplateRepository
{
    Task<List<Template>> GetAllAsync(string? industry, bool? isPremium, CancellationToken ct = default);
    Task<Template?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
