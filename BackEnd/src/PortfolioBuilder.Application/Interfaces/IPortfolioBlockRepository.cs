using PortfolioBuilder.Domain.Entities;

namespace PortfolioBuilder.Application.Interfaces;

public interface IPortfolioBlockRepository
{
    Task<List<PortfolioBlock>> GetByPortfolioIdAsync(Guid portfolioId, CancellationToken ct = default);
    Task<PortfolioBlock?> GetByIdAsync(Guid blockId, Guid portfolioId, CancellationToken ct = default);
    Task<PortfolioBlock> CreateAsync(PortfolioBlock block, CancellationToken ct = default);
    Task UpdateAsync(PortfolioBlock block, CancellationToken ct = default);
    Task DeleteAsync(PortfolioBlock block, CancellationToken ct = default);
    Task ReorderAsync(Guid portfolioId, IReadOnlyList<(Guid Id, int SortOrder)> order, CancellationToken ct = default);
}
