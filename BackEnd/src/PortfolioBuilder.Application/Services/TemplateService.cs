using PortfolioBuilder.Application.DTOs.Template;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.Application.Services;

public class TemplateService : ITemplateService
{
    private readonly ITemplateRepository _repo;

    public TemplateService(ITemplateRepository repo) => _repo = repo;

    public async Task<List<TemplateResponseDto>> GetAllAsync(string? industry, bool? isPremium, CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync(industry, isPremium, ct);
        return list.Select(t => new TemplateResponseDto { Id = t.Id, Name = t.Name, Description = t.Description, ThumbnailUrl = t.ThumbnailUrl, Industry = t.Industry, Config = t.Config, IsPremium = t.IsPremium, CreatedAt = t.CreatedAt }).ToList();
    }

    public async Task<TemplateResponseDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var t = await _repo.GetByIdAsync(id, ct);
        return t == null ? null : new TemplateResponseDto { Id = t.Id, Name = t.Name, Description = t.Description, ThumbnailUrl = t.ThumbnailUrl, Industry = t.Industry, Config = t.Config, IsPremium = t.IsPremium, CreatedAt = t.CreatedAt };
    }
}
