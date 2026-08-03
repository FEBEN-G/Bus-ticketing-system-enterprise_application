using BuildingBlocks.Infrastructure.Inbox;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure;

public static class ModelBuilderExtensions
{
    /// <summary>
    /// Adds the shared <c>outbox_messages</c> and <c>inbox_messages</c> tables to the model.
    /// Call from every service's <c>OnModelCreating</c>.
    /// </summary>
    public static ModelBuilder ApplyMessagingConfigurations(this ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        return modelBuilder;
    }
}
