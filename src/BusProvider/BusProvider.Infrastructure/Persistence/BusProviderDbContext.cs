using BusProvider.Domain.Aggregates;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace BusProvider.Infrastructure.Persistence;

public sealed class BusProviderDbContext : DbContext
{
    public BusProviderDbContext(DbContextOptions<BusProviderDbContext> options) : base(options)
    {
    }

    public DbSet<BusProviderAggregate> Providers => Set<BusProviderAggregate>();
    public DbSet<BusAggregate> Buses => Set<BusAggregate>();
    public DbSet<RouteAggregate> Routes => Set<RouteAggregate>();
    public DbSet<ScheduleAggregate> Schedules => Set<ScheduleAggregate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BusProviderDbContext).Assembly);
        modelBuilder.ApplyMessagingConfigurations();

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        this.AddDomainEventsToOutbox();
        return base.SaveChangesAsync(cancellationToken);
    }
}
