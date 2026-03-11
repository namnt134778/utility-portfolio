using PortfolioBuilder.Domain.Entities;

namespace PortfolioBuilder.Application.Interfaces;

public interface IPortfolioRepository
{
    Task<List<Portfolio>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Portfolio?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<Portfolio?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<Portfolio> CreateAsync(Portfolio portfolio, CancellationToken ct = default);
    Task UpdateAsync(Portfolio portfolio, CancellationToken ct = default);
    Task DeleteAsync(Portfolio portfolio, CancellationToken ct = default);
    Task<bool> SlugExistsAsync(string slug, Guid? excludePortfolioId = null, CancellationToken ct = default);
}
