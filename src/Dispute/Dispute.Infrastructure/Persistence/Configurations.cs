using Dispute.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dispute.Infrastructure.Persistence;

internal sealed class DisputeConfiguration : IEntityTypeConfiguration<Domain.Dispute>
{
    public void Configure(EntityTypeBuilder<Domain.Dispute> builder)
    {
        builder.ToTable("Disputes");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.BookingId).IsRequired();
        builder.Property(d => d.PassengerId).IsRequired();

        builder.OwnsOne(d => d.Status, statusBuilder =>
        {
            statusBuilder.Property(s => s.Code)
                .HasColumnName("Status")
                .HasColumnType("text")
                .IsRequired();
        });

        builder.OwnsOne(d => d.Reason, reasonBuilder =>
        {
            reasonBuilder.Property(r => r.ReasonCode)
                .HasColumnName("ReasonCode")
                .HasColumnType("text")
                .IsRequired();
            reasonBuilder.Property(r => r.Description)
                .HasColumnName("ReasonDescription")
                .HasColumnType("text");
        });

        builder.HasMany(d => d.Messages)
            .WithOne()
            .HasForeignKey(m => m.DisputeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(d => d.Messages)
            .HasField("_messages")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Match Npgsql concurrency token shape stored in the migration snapshot.
        builder.Property<uint>("Version")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}

internal sealed class DisputeMessageConfiguration : IEntityTypeConfiguration<DisputeMessage>
{
    public void Configure(EntityTypeBuilder<DisputeMessage> builder)
    {
        builder.ToTable("DisputeMessages");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.SenderRole).HasColumnType("text").IsRequired();
        builder.Property(m => m.MessageText).HasColumnType("text").IsRequired();
        builder.Property(m => m.SentAt).IsRequired();
    }
}
