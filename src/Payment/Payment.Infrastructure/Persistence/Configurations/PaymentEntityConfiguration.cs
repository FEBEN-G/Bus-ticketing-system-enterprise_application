using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class PaymentEntityConfiguration : IEntityTypeConfiguration<PaymentEntity>
{
    public void Configure(EntityTypeBuilder<PaymentEntity> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.BookingId).IsRequired();

        builder.OwnsOne(p => p.Amount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("Amount")
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(p => p.Status).IsRequired();
        builder.Property(p => p.CreatedAt).IsRequired();

        builder.Property(p => p.ReceiptPath).HasMaxLength(500);
        builder.Property(p => p.ReceiptContentType).HasMaxLength(100);
        builder.Property(p => p.ReceiptUploadedAtUtc);
        builder.Property(p => p.PayerAccount).HasMaxLength(80);
        builder.Property(p => p.PayerName).HasMaxLength(120);

        builder.HasIndex(p => p.BookingId);
        builder.HasIndex(p => p.Status);
    }
}
