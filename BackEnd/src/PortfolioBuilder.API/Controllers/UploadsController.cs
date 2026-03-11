using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Application.Common;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.API.Controllers;

[ApiController]
[Route("api/v1/uploads")]
[Authorize]
public class UploadsController : ControllerBase
{
    private readonly IStorageService _storage;

    public UploadsController(IStorageService storage) => _storage = storage;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException());

    [HttpPost("image")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<ApiResponse<UploadResult>>> UploadImage(IFormFile file, [FromQuery] Guid? portfolioId, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return Ok(ApiResponse<UploadResult>.Fail("No file"));
        var contentType = file.ContentType ?? "image/jpeg";
        var url = await _storage.UploadAsync(file.OpenReadStream(), file.FileName, contentType, UserId, portfolioId, ct);
        return Ok(ApiResponse<UploadResult>.Ok(new UploadResult { Url = url }));
    }

    [HttpDelete("{mediaId:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid mediaId, [FromQuery] string storagePath, CancellationToken ct)
    {
        await _storage.DeleteAsync(storagePath, ct);
        return Ok(ApiResponse<object>.Ok(null!));
    }
}

public class UploadResult { public string Url { get; set; } = ""; }
