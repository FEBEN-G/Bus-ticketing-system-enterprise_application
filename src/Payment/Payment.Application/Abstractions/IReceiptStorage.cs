namespace Payment.Application.Abstractions;

public interface IReceiptStorage
{
    Task<string> SaveAsync(
        Guid paymentId,
        Stream content,
        string contentType,
        string? originalFileName,
        CancellationToken cancellationToken = default);

    Task<(Stream Stream, string ContentType)?> OpenReadAsync(
        string relativePath,
        string? contentType,
        CancellationToken cancellationToken = default);
}
