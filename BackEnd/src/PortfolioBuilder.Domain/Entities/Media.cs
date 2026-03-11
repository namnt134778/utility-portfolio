namespace PortfolioBuilder.Domain.Entities;

public class Media
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? PortfolioId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public string? MimeType { get; set; }
    public long? SizeBytes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
