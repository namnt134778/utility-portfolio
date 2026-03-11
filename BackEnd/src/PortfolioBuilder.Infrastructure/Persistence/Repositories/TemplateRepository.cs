using Microsoft.EntityFrameworkCore;
using PortfolioBuilder.Application.Interfaces;
using PortfolioBuilder.Domain.Entities;
using PortfolioBuilder.Infrastructure.Persistence;

namespace PortfolioBuilder.Infrastructure.Persistence.Repositories;

public class TemplateRepository : ITemplateRepository
{
    private readonly AppDbContext _db;

    public TemplateRepository(AppDbContext db) => _db = db;

    public async Task<List<Template>> GetAllAsync(string? industry, bool? isPremium, CancellationToken ct = default)
    {
        var query = _db.Templates.AsQueryable();
        if (!string.IsNullOrEmpty(industry))
            query = query.Where(t => t.Industry == null || t.Industry == industry);
        if (isPremium.HasValue)
            query = query.Where(t => t.IsPremium == isPremium.Value);
        return await query.OrderBy(t => t.Name).ToListAsync(ct);
    }

    public async Task<Template?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Templates.FindAsync(new object[] { id }, ct);
}
