using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Passenger.Infrastructure.Persistence.DbContext;

public sealed class PassengerDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public PassengerDbContext(DbContextOptions<PassengerDbContext> options) : base(options)
    {
    }

    public DbSet<Passenger.Domain.Aggregates.Passenger> Passengers => Set<Passenger.Domain.Aggregates.Passenger>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PassengerDbContext).Assembly);
        modelBuilder.ApplyMessagingConfigurations();

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        this.AddDomainEventsToOutbox();
        return base.SaveChangesAsync(cancellationToken);
    }
}
