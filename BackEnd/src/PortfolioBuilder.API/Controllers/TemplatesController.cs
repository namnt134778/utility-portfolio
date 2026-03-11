using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Application.Common;
using PortfolioBuilder.Application.DTOs.Template;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.API.Controllers;

[ApiController]
[Route("api/v1/templates")]
[AllowAnonymous]
public class TemplatesController : ControllerBase
{
    private readonly ITemplateService _templateService;

    public TemplatesController(ITemplateService templateService) => _templateService = templateService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TemplateResponseDto>>>> GetAll([FromQuery] string? industry, [FromQuery] bool? isPremium, CancellationToken ct)
    {
        var list = await _templateService.GetAllAsync(industry, isPremium, ct);
        return Ok(ApiResponse<List<TemplateResponseDto>>.Ok(list));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TemplateResponseDto>>> GetById(Guid id, CancellationToken ct)
    {
        var t = await _templateService.GetByIdAsync(id, ct);
        if (t == null) return Ok(ApiResponse<TemplateResponseDto>.Fail("Not found"));
        return Ok(ApiResponse<TemplateResponseDto>.Ok(t));
    }
}
