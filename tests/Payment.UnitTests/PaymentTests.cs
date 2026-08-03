using Payment.Domain.Entities;
using Payment.Domain.Events;
using Payment.Domain.ValueObjects;
using Xunit;

namespace Payment.UnitTests;

public class PaymentTests
{
    [Fact]
    public void Constructor_ShouldSetStatusToPending()
    {
        var bookingId = Guid.NewGuid();
        var amount = new Money(250, "ETB");
        var method = PaymentMethod.Card;

        var payment = new PaymentEntity(bookingId, amount, method);

        Assert.Equal("Pending", payment.Status);
        Assert.Equal(bookingId, payment.BookingId);
        Assert.Empty(payment.GetDomainEvents());
    }

    [Fact]
    public void MarkAsSuccess_ShouldSetStatusToConfirmed_AndRaiseDomainEvent()
    {
        var payment = CreatePendingPayment();

        payment.MarkAsSuccess();

        Assert.Equal("Confirmed", payment.Status);
        Assert.Contains(payment.GetDomainEvents(), e => e is PaymentCompleted);
    }

    [Fact]
    public void MarkAsFailed_ShouldSetStatusToFailed_AndRaiseDomainEvent()
    {
        var payment = CreatePendingPayment();

        payment.MarkAsFailed("gateway timeout");

        Assert.Equal("Failed", payment.Status);
        Assert.Contains(payment.GetDomainEvents(), e => e is PaymentFailed);
    }

    [Fact]
    public void MarkAsFailed_ShouldIncludeFailureReasonInEvent()
    {
        var payment = CreatePendingPayment();

        payment.MarkAsFailed("insufficient funds");

        var failed = Assert.IsType<PaymentFailed>(
            payment.GetDomainEvents().Single(e => e is PaymentFailed));
        Assert.Equal("insufficient funds", failed.Reason);
    }

    private static PaymentEntity CreatePendingPayment()
    {
        return new PaymentEntity(
            Guid.NewGuid(),
            new Money(250, "ETB"),
            PaymentMethod.Cash);
    }
}
