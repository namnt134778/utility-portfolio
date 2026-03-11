using Microsoft.EntityFrameworkCore;
using PortfolioBuilder.Application.Interfaces;
using PortfolioBuilder.Domain.Entities;
using PortfolioBuilder.Infrastructure.Persistence;

namespace PortfolioBuilder.Infrastructure.Persistence.Repositories;

public class PortfolioRepository : IPortfolioRepository
{
    private readonly AppDbContext _db;

    public PortfolioRepository(AppDbContext db) => _db = db;

    public async Task<List<Portfolio>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Portfolios.Where(p => p.UserId == userId).OrderByDescending(p => p.UpdatedAt).ToListAsync(ct);

    public async Task<Portfolio?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default) =>
        await _db.Portfolios.Include(p => p.Blocks.OrderBy(b => b.SortOrder))
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, ct);

    public async Task<Portfolio?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        await _db.Portfolios.Include(p => p.Blocks.Where(b => b.IsVisible).OrderBy(b => b.SortOrder))
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.Status == "published", ct);

    public async Task<Portfolio> CreateAsync(Portfolio portfolio, CancellationToken ct = default)
    {
        _db.Portfolios.Add(portfolio);
        await _db.SaveChangesAsync(ct);
        return portfolio;
    }

    public async Task UpdateAsync(Portfolio portfolio, CancellationToken ct = default)
    {
        portfolio.UpdatedAt = DateTime.UtcNow;
        _db.Portfolios.Update(portfolio);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Portfolio portfolio, CancellationToken ct = default)
    {
        _db.Portfolios.Remove(portfolio);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> SlugExistsAsync(string slug, Guid? excludePortfolioId = null, CancellationToken ct = default)
    {
        var query = _db.Portfolios.Where(p => p.Slug == slug);
        if (excludePortfolioId.HasValue)
            query = query.Where(p => p.Id != excludePortfolioId.Value);
        return await query.AnyAsync(ct);
    }
}
