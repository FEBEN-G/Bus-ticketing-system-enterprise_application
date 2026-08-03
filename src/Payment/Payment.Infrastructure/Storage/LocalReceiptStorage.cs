using Microsoft.Extensions.Hosting;
using Payment.Application.Abstractions;

namespace Payment.Infrastructure.Storage;

public sealed class LocalReceiptStorage : IReceiptStorage
{
    private readonly string _root;

    public LocalReceiptStorage(IHostEnvironment environment)
    {
        // Prefer an explicit path; fall back to a writable location under the app (or /tmp in containers).
        var configured = Environment.GetEnvironmentVariable("RECEIPT_STORAGE_PATH");
        _root = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(environment.ContentRootPath, "data", "receipts")
            : configured;
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(
        Guid paymentId,
        Stream content,
        string contentType,
        string? originalFileName,
        CancellationToken cancellationToken = default)
    {
        var ext = ResolveExtension(contentType, originalFileName);
        var fileName = $"{paymentId:N}{ext}";
        var absolute = Path.Combine(_root, fileName);

        await using var file = File.Create(absolute);
        await content.CopyToAsync(file, cancellationToken);

        return Path.Combine("receipts", fileName).Replace('\\', '/');
    }

    public Task<(Stream Stream, string ContentType)?> OpenReadAsync(
        string relativePath,
        string? contentType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return Task.FromResult<(Stream, string)?>(null);

        var safeName = Path.GetFileName(relativePath);
        var absolute = Path.Combine(_root, safeName);
        if (!File.Exists(absolute)) return Task.FromResult<(Stream, string)?>(null);

        Stream stream = File.OpenRead(absolute);
        var type = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType;
        return Task.FromResult<(Stream, string)?>((stream, type));
    }

    private static string ResolveExtension(string contentType, string? originalFileName)
    {
        var fromName = Path.GetExtension(originalFileName ?? string.Empty);
        if (!string.IsNullOrWhiteSpace(fromName) && fromName.Length <= 10) return fromName.ToLowerInvariant();

        return contentType.ToLowerInvariant() switch
        {
            "image/jpeg" or "image/jpg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "application/pdf" => ".pdf",
            _ => ".bin"
        };
    }
}
