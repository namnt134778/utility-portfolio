using PortfolioBuilder.Application.DTOs.Block;
using PortfolioBuilder.Application.DTOs.Portfolio;
using PortfolioBuilder.Application.Interfaces;
using PortfolioBuilder.Domain.Entities;
using PortfolioBuilder.Domain.Enums;

namespace PortfolioBuilder.Application.Services;

public class PortfolioService : IPortfolioService
{
    private readonly IPortfolioRepository _portfolioRepo;
    private readonly IPortfolioBlockRepository _blockRepo;
    private readonly ITemplateRepository _templateRepo;

    public PortfolioService(IPortfolioRepository portfolioRepo, IPortfolioBlockRepository blockRepo, ITemplateRepository templateRepo)
    {
        _portfolioRepo = portfolioRepo;
        _blockRepo = blockRepo;
        _templateRepo = templateRepo;
    }

    public async Task<List<PortfolioResponseDto>> GetMyPortfoliosAsync(Guid userId, CancellationToken ct = default)
    {
        var list = await _portfolioRepo.GetByUserIdAsync(userId, ct);
        return list.Select(Map).ToList();
    }

    public async Task<PortfolioResponseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(id, userId, ct);
        return p == null ? null : Map(p);
    }

    public async Task<PortfolioResponseDto?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetBySlugAsync(slug, ct);
        return p == null ? null : Map(p);
    }

    public async Task<PortfolioResponseDto> CreateAsync(Guid userId, CreatePortfolioDto dto, CancellationToken ct = default)
    {
        var slug = await GenerateSlugAsync(userId, dto.Title, null, ct);
        var portfolio = new Portfolio
        {
            UserId = userId,
            TemplateId = dto.TemplateId,
            Title = dto.Title,
            Slug = slug,
            Status = PortfolioStatus.Draft
        };
        portfolio = await _portfolioRepo.CreateAsync(portfolio, ct);
        if (dto.TemplateId.HasValue)
        {
            var template = await _templateRepo.GetByIdAsync(dto.TemplateId.Value, ct);
            if (template != null && !string.IsNullOrEmpty(template.Config))
            {
                var blocks = System.Text.Json.JsonSerializer.Deserialize<List<BlockConfigItem>>(template.Config);
                if (blocks != null)
                    for (int i = 0; i < blocks.Count; i++)
                        await _blockRepo.CreateAsync(new PortfolioBlock { PortfolioId = portfolio.Id, BlockType = blocks[i].BlockType, SortOrder = i, Content = blocks[i].Content ?? "{}" }, ct);
            }
        }
        return Map(await _portfolioRepo.GetByIdAsync(portfolio.Id, userId, ct)!);
    }

    public async Task<PortfolioResponseDto?> UpdateAsync(Guid id, Guid userId, UpdatePortfolioDto dto, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(id, userId, ct);
        if (p == null) return null;
        if (dto.Title != null) p.Title = dto.Title;
        if (dto.ThemeConfig != null) p.ThemeConfig = dto.ThemeConfig;
        if (dto.SeoConfig != null) p.SeoConfig = dto.SeoConfig;
        if (dto.CustomDomain != null) p.CustomDomain = dto.CustomDomain;
        await _portfolioRepo.UpdateAsync(p, ct);
        return Map(await _portfolioRepo.GetByIdAsync(id, userId, ct)!);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(id, userId, ct);
        if (p == null) return false;
        await _portfolioRepo.DeleteAsync(p, ct);
        return true;
    }

    public async Task<bool> PublishAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(id, userId, ct);
        if (p == null) return false;
        p.Status = PortfolioStatus.Published;
        await _portfolioRepo.UpdateAsync(p, ct);
        return true;
    }

    public async Task<PortfolioResponseDto?> DuplicateAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(id, userId, ct);
        if (p == null) return null;
        var newSlug = await GenerateSlugAsync(userId, p.Title + " (Copy)", null, ct);
        var copy = new Portfolio
        {
            UserId = userId,
            TemplateId = p.TemplateId,
            Title = p.Title + " (Copy)",
            Slug = newSlug,
            Status = PortfolioStatus.Draft,
            ThemeConfig = p.ThemeConfig,
            SeoConfig = p.SeoConfig
        };
        copy = await _portfolioRepo.CreateAsync(copy, ct);
        foreach (var b in p.Blocks.OrderBy(x => x.SortOrder))
            await _blockRepo.CreateAsync(new PortfolioBlock { PortfolioId = copy.Id, BlockType = b.BlockType, SortOrder = b.SortOrder, IsVisible = b.IsVisible, Content = b.Content }, ct);
        return Map(await _portfolioRepo.GetByIdAsync(copy.Id, userId, ct)!);
    }

    public async Task<List<PortfolioBlockResponseDto>> GetBlocksAsync(Guid portfolioId, Guid userId, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(portfolioId, userId, ct);
        if (p == null) return new List<PortfolioBlockResponseDto>();
        return p.Blocks.OrderBy(b => b.SortOrder).Select(MapBlock).ToList();
    }

    public async Task<PortfolioBlockResponseDto?> AddBlockAsync(Guid portfolioId, Guid userId, CreateBlockDto dto, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(portfolioId, userId, ct);
        if (p == null) return null;
        var block = new PortfolioBlock { PortfolioId = portfolioId, BlockType = dto.BlockType, SortOrder = dto.SortOrder, Content = dto.Content };
        block = await _blockRepo.CreateAsync(block, ct);
        return MapBlock(block);
    }

    public async Task<PortfolioBlockResponseDto?> UpdateBlockAsync(Guid portfolioId, Guid userId, Guid blockId, UpdateBlockDto dto, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(portfolioId, userId, ct);
        if (p == null) return null;
        var block = await _blockRepo.GetByIdAsync(blockId, portfolioId, ct);
        if (block == null) return null;
        if (dto.SortOrder.HasValue) block.SortOrder = dto.SortOrder.Value;
        if (dto.IsVisible.HasValue) block.IsVisible = dto.IsVisible.Value;
        if (dto.Content != null) block.Content = dto.Content;
        await _blockRepo.UpdateAsync(block, ct);
        return MapBlock(block);
    }

    public async Task<bool> DeleteBlockAsync(Guid portfolioId, Guid userId, Guid blockId, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(portfolioId, userId, ct);
        if (p == null) return false;
        var block = await _blockRepo.GetByIdAsync(blockId, portfolioId, ct);
        if (block == null) return false;
        await _blockRepo.DeleteAsync(block, ct);
        return true;
    }

    public async Task<bool> ReorderBlocksAsync(Guid portfolioId, Guid userId, ReorderBlocksDto dto, CancellationToken ct = default)
    {
        var p = await _portfolioRepo.GetByIdAsync(portfolioId, userId, ct);
        if (p == null || dto.Items == null || dto.Items.Count == 0) return false;
        await _blockRepo.ReorderAsync(portfolioId, dto.Items.Select(x => (x.Id, x.SortOrder)).ToList(), ct);
        return true;
    }

    private static PortfolioBlockResponseDto MapBlock(PortfolioBlock b) => new() { Id = b.Id, PortfolioId = b.PortfolioId, BlockType = b.BlockType, SortOrder = b.SortOrder, IsVisible = b.IsVisible, Content = b.Content, CreatedAt = b.CreatedAt, UpdatedAt = b.UpdatedAt };

    private static PortfolioResponseDto Map(Portfolio p) => new()
    {
        Id = p.Id,
        UserId = p.UserId,
        TemplateId = p.TemplateId,
        Title = p.Title,
        Slug = p.Slug,
        Status = p.Status,
        CustomDomain = p.CustomDomain,
        ThemeConfig = p.ThemeConfig,
        SeoConfig = p.SeoConfig,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt,
        Blocks = p.Blocks?.Select(b => new PortfolioBlockResponseDto { Id = b.Id, PortfolioId = b.PortfolioId, BlockType = b.BlockType, SortOrder = b.SortOrder, IsVisible = b.IsVisible, Content = b.Content, CreatedAt = b.CreatedAt, UpdatedAt = b.UpdatedAt }).ToList()
    };

    private async Task<string> GenerateSlugAsync(Guid userId, string title, Guid? excludeId, CancellationToken ct)
    {
        var baseSlug = string.Join("-", title.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries)).Replace(".", "");
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = "portfolio";
        var slug = baseSlug;
        var i = 1;
        while (await _portfolioRepo.SlugExistsAsync(slug, excludeId, ct))
            slug = $"{baseSlug}-{i++}";
        return slug;
    }

    private class BlockConfigItem { public string BlockType { get; set; } = ""; public string? Content { get; set; } }
}
