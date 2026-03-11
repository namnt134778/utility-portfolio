using Microsoft.EntityFrameworkCore;
using PortfolioBuilder.Application.Interfaces;
using PortfolioBuilder.Domain.Entities;
using PortfolioBuilder.Infrastructure.Persistence;

namespace PortfolioBuilder.Infrastructure.Persistence.Repositories;

public class PortfolioBlockRepository : IPortfolioBlockRepository
{
    private readonly AppDbContext _db;

    public PortfolioBlockRepository(AppDbContext db) => _db = db;

    public async Task<List<PortfolioBlock>> GetByPortfolioIdAsync(Guid portfolioId, CancellationToken ct = default) =>
        await _db.PortfolioBlocks.Where(b => b.PortfolioId == portfolioId).OrderBy(b => b.SortOrder).ToListAsync(ct);

    public async Task<PortfolioBlock?> GetByIdAsync(Guid blockId, Guid portfolioId, CancellationToken ct = default) =>
        await _db.PortfolioBlocks.FirstOrDefaultAsync(b => b.Id == blockId && b.PortfolioId == portfolioId, ct);

    public async Task<PortfolioBlock> CreateAsync(PortfolioBlock block, CancellationToken ct = default)
    {
        _db.PortfolioBlocks.Add(block);
        await _db.SaveChangesAsync(ct);
        return block;
    }

    public async Task UpdateAsync(PortfolioBlock block, CancellationToken ct = default)
    {
        block.UpdatedAt = DateTime.UtcNow;
        _db.PortfolioBlocks.Update(block);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(PortfolioBlock block, CancellationToken ct = default)
    {
        _db.PortfolioBlocks.Remove(block);
        await _db.SaveChangesAsync(ct);
    }

    public async Task ReorderAsync(Guid portfolioId, IReadOnlyList<(Guid Id, int SortOrder)> order, CancellationToken ct = default)
    {
        foreach (var (id, sortOrder) in order)
        {
            var block = await _db.PortfolioBlocks.FirstOrDefaultAsync(b => b.Id == id && b.PortfolioId == portfolioId, ct);
            if (block != null)
                block.SortOrder = sortOrder;
        }
        await _db.SaveChangesAsync(ct);
    }
}
