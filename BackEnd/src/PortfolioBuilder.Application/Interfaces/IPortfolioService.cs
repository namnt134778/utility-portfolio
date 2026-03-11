using PortfolioBuilder.Application.DTOs.Block;
using PortfolioBuilder.Application.DTOs.Portfolio;

namespace PortfolioBuilder.Application.Interfaces;

public interface IPortfolioService
{
    Task<List<PortfolioResponseDto>> GetMyPortfoliosAsync(Guid userId, CancellationToken ct = default);
    Task<PortfolioResponseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<PortfolioResponseDto?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<PortfolioResponseDto> CreateAsync(Guid userId, CreatePortfolioDto dto, CancellationToken ct = default);
    Task<PortfolioResponseDto?> UpdateAsync(Guid id, Guid userId, UpdatePortfolioDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<bool> PublishAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<PortfolioResponseDto?> DuplicateAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<List<PortfolioBlockResponseDto>> GetBlocksAsync(Guid portfolioId, Guid userId, CancellationToken ct = default);
    Task<PortfolioBlockResponseDto?> AddBlockAsync(Guid portfolioId, Guid userId, CreateBlockDto dto, CancellationToken ct = default);
    Task<PortfolioBlockResponseDto?> UpdateBlockAsync(Guid portfolioId, Guid userId, Guid blockId, UpdateBlockDto dto, CancellationToken ct = default);
    Task<bool> DeleteBlockAsync(Guid portfolioId, Guid userId, Guid blockId, CancellationToken ct = default);
    Task<bool> ReorderBlocksAsync(Guid portfolioId, Guid userId, ReorderBlocksDto dto, CancellationToken ct = default);
}
