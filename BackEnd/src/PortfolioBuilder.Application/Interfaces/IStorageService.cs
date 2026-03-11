namespace PortfolioBuilder.Application.Interfaces;

public interface IStorageService
{
    Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, Guid userId, Guid? portfolioId, CancellationToken ct = default);
    Task DeleteAsync(string storagePath, CancellationToken ct = default);
}
