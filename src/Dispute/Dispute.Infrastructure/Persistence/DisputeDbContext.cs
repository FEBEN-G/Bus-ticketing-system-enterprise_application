using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Outbox;
using Dispute.Domain;
using Microsoft.EntityFrameworkCore;

namespace Dispute.Infrastructure.Persistence;

public sealed class DisputeDbContext : DbContext, IUnitOfWork
{
    public DisputeDbContext(DbContextOptions<DisputeDbContext> options) : base(options)
    {
    }

    public DbSet<Domain.Dispute> Disputes => Set<Domain.Dispute>();
    public DbSet<DisputeMessage> DisputeMessages => Set<DisputeMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DisputeDbContext).Assembly);
        modelBuilder.ApplyMessagingConfigurations();

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        this.AddDomainEventsToOutbox();
        return base.SaveChangesAsync(cancellationToken);
    }
}
