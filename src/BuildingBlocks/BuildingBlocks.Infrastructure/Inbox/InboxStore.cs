using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure.Inbox;

public sealed class InboxStore<TDbContext> : IInboxStore where TDbContext : DbContext
{
    private readonly TDbContext _dbContext;

    public InboxStore(TDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> HasProcessedAsync(string messageId, string consumer, CancellationToken cancellationToken = default)
    {
        return _dbContext.Set<InboxMessage>()
            .AnyAsync(m => m.MessageId == messageId && m.Consumer == consumer, cancellationToken);
    }

    public async Task MarkProcessedAsync(string messageId, string consumer, CancellationToken cancellationToken = default)
    {
        _dbContext.Set<InboxMessage>().Add(new InboxMessage
        {
            MessageId = messageId,
            Consumer = consumer,
            ProcessedOnUtc = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
