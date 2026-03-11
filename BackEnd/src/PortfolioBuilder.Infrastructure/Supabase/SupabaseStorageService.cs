using Microsoft.Extensions.Configuration;
using PortfolioBuilder.Application.Interfaces;

namespace PortfolioBuilder.Infrastructure.Supabase;

public class SupabaseStorageService : IStorageService
{
    private readonly string _supabaseUrl;
    private readonly string _serviceRoleKey;
    private readonly string _bucketName;

    public SupabaseStorageService(IConfiguration configuration)
    {
        _supabaseUrl = configuration["Supabase:Url"] ?? throw new ArgumentException("Supabase:Url");
        _serviceRoleKey = configuration["Supabase:ServiceRoleKey"] ?? throw new ArgumentException("Supabase:ServiceRoleKey");
        _bucketName = configuration["Supabase:BucketName"] ?? "uploads";
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, Guid userId, Guid? portfolioId, CancellationToken ct = default)
    {
        var path = $"users/{userId}/{portfolioId?.ToString() ?? "general"}/{Guid.NewGuid():N}_{fileName}";
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_serviceRoleKey}");
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_supabaseUrl}/storage/v1/object/{_bucketName}/{path}");
        var content = new StreamContent(fileStream);
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        request.Content = content;
        var response = await client.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        return $"{_supabaseUrl}/storage/v1/object/public/{_bucketName}/{path}";
    }

    public async Task DeleteAsync(string storagePath, CancellationToken ct = default)
    {
        var key = storagePath.Replace($"{_supabaseUrl}/storage/v1/object/public/{_bucketName}/", "");
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_serviceRoleKey}");
        var response = await client.DeleteAsync($"{_supabaseUrl}/storage/v1/object/{_bucketName}/{key}", ct);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Failed to delete: {response.StatusCode}");
    }
}
