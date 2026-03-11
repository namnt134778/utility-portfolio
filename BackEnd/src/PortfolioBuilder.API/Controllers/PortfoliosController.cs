using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Application.Common;
using PortfolioBuilder.Application.DTOs.Block;
using PortfolioBuilder.Application.DTOs.Portfolio;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.API.Controllers;

[ApiController]
[Route("api/v1/portfolios")]
[Authorize]
public class PortfoliosController : ControllerBase
{
    private readonly IPortfolioService _portfolioService;

    public PortfoliosController(IPortfolioService portfolioService) => _portfolioService = portfolioService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PortfolioResponseDto>>>> GetMyPortfolios(CancellationToken ct)
    {
        var list = await _portfolioService.GetMyPortfoliosAsync(UserId, ct);
        return Ok(ApiResponse<List<PortfolioResponseDto>>.Ok(list));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PortfolioResponseDto>>> Create([FromBody] CreatePortfolioDto dto, CancellationToken ct)
    {
        var result = await _portfolioService.CreateAsync(UserId, dto, ct);
        return Ok(ApiResponse<PortfolioResponseDto>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PortfolioResponseDto>>> GetById(Guid id, CancellationToken ct)
    {
        var p = await _portfolioService.GetByIdAsync(id, UserId, ct);
        if (p == null) return Ok(ApiResponse<PortfolioResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<PortfolioResponseDto>.Ok(p));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PortfolioResponseDto>>> Update(Guid id, [FromBody] UpdatePortfolioDto dto, CancellationToken ct)
    {
        var p = await _portfolioService.UpdateAsync(id, UserId, dto, ct);
        if (p == null) return Ok(ApiResponse<PortfolioResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<PortfolioResponseDto>.Ok(p));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var ok = await _portfolioService.DeleteAsync(id, UserId, ct);
        return Ok(ok ? ApiResponse<object>.Ok(null!) : ApiResponse<object>.Fail("Not found"));
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<ActionResult<ApiResponse<object>>> Publish(Guid id, CancellationToken ct)
    {
        var ok = await _portfolioService.PublishAsync(id, UserId, ct);
        return Ok(ok ? ApiResponse<object>.Ok(null!) : ApiResponse<object>.Fail("Not found"));
    }

    [HttpPost("{id:guid}/duplicate")]
    public async Task<ActionResult<ApiResponse<PortfolioResponseDto>>> Duplicate(Guid id, CancellationToken ct)
    {
        var p = await _portfolioService.DuplicateAsync(id, UserId, ct);
        if (p == null) return Ok(ApiResponse<PortfolioResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<PortfolioResponseDto>.Ok(p));
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<PortfolioResponseDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        var p = await _portfolioService.GetBySlugAsync(slug, ct);
        if (p == null) return Ok(ApiResponse<PortfolioResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<PortfolioResponseDto>.Ok(p));
    }

    [HttpGet("{id:guid}/blocks")]
    public async Task<ActionResult<ApiResponse<List<PortfolioBlockResponseDto>>>> GetBlocks(Guid id, CancellationToken ct)
    {
        var list = await _portfolioService.GetBlocksAsync(id, UserId, ct);
        return Ok(ApiResponse<List<PortfolioBlockResponseDto>>.Ok(list));
    }

    [HttpPost("{id:guid}/blocks")]
    public async Task<ActionResult<ApiResponse<PortfolioBlockResponseDto>>> AddBlock(Guid id, [FromBody] CreateBlockDto dto, CancellationToken ct)
    {
        var block = await _portfolioService.AddBlockAsync(id, UserId, dto, ct);
        if (block == null) return Ok(ApiResponse<PortfolioBlockResponseDto>.Fail("Portfolio not found"));
        return Ok(ApiResponse<PortfolioBlockResponseDto>.Ok(block));
    }

    [HttpPut("{id:guid}/blocks/{blockId:guid}")]
    public async Task<ActionResult<ApiResponse<PortfolioBlockResponseDto>>> UpdateBlock(Guid id, Guid blockId, [FromBody] UpdateBlockDto dto, CancellationToken ct)
    {
        var block = await _portfolioService.UpdateBlockAsync(id, UserId, blockId, dto, ct);
        if (block == null) return Ok(ApiResponse<PortfolioBlockResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<PortfolioBlockResponseDto>.Ok(block));
    }

    [HttpDelete("{id:guid}/blocks/{blockId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteBlock(Guid id, Guid blockId, CancellationToken ct)
    {
        var ok = await _portfolioService.DeleteBlockAsync(id, UserId, blockId, ct);
        return Ok(ok ? ApiResponse<object>.Ok(null!) : ApiResponse<object>.Fail("Not found"));
    }

    [HttpPut("{id:guid}/blocks/reorder")]
    public async Task<ActionResult<ApiResponse<object>>> ReorderBlocks(Guid id, [FromBody] ReorderBlocksDto dto, CancellationToken ct)
    {
        var ok = await _portfolioService.ReorderBlocksAsync(id, UserId, dto, ct);
        return Ok(ok ? ApiResponse<object>.Ok(null!) : ApiResponse<object>.Fail("Not found"));
    }
}
