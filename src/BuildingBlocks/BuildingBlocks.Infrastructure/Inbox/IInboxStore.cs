namespace BuildingBlocks.Infrastructure.Inbox;

public interface IInboxStore
{
    Task<bool> HasProcessedAsync(string messageId, string consumer, CancellationToken cancellationToken = default);

    Task MarkProcessedAsync(string messageId, string consumer, CancellationToken cancellationToken = default);
}
