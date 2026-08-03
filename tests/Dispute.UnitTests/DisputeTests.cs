using Dispute.Domain;
using Xunit;

namespace Dispute.UnitTests;

public class DisputeTests
{
    [Fact]
    public void Open_Should_InitializeDisputeCorrectly()
    {
        var bookingId = Guid.NewGuid();
        var passengerId = Guid.NewGuid();
        var reason = new DisputeReason("LateBus", "The bus was late by 2 hours.");
        var initialMessage = "I want a refund.";

        var dispute = Domain.Dispute.Open(bookingId, passengerId, reason, initialMessage);

        Assert.NotEqual(Guid.Empty, dispute.Id);
        Assert.Equal(bookingId, dispute.BookingId);
        Assert.Equal(passengerId, dispute.PassengerId);
        Assert.Equal(reason, dispute.Reason);
        Assert.Equal(DisputeStatus.Opened, dispute.Status);
        Assert.Single(dispute.Messages);
        Assert.Equal("Passenger", dispute.Messages.First().SenderRole);
        Assert.Equal(initialMessage, dispute.Messages.First().MessageText);
        Assert.Single(dispute.GetDomainEvents());
        Assert.IsType<DisputeOpenedDomainEvent>(dispute.GetDomainEvents().First());
    }

    [Fact]
    public void AddMessage_Should_AddMessage_When_DisputeIsOpened()
    {
        var dispute = CreateDispute();

        dispute.AddMessage("Support", "We are looking into it.");

        Assert.Equal(2, dispute.Messages.Count);
        Assert.Equal("Support", dispute.Messages.Last().SenderRole);
    }

    [Fact]
    public void AddMessage_Should_Throw_When_DisputeIsClosed()
    {
        var dispute = CreateDispute();
        dispute.ChangeStatus(DisputeStatus.Resolved);

        Assert.Throws<InvalidOperationException>(() => dispute.AddMessage("Passenger", "Thanks."));
    }

    [Fact]
    public void ChangeStatus_Should_UpdateStatus()
    {
        var dispute = CreateDispute();

        dispute.ChangeStatus(DisputeStatus.InReview);

        Assert.Equal(DisputeStatus.InReview, dispute.Status);
    }

    [Fact]
    public void ChangeStatus_Should_SetResolvedAt_When_Resolved()
    {
        var dispute = CreateDispute();

        dispute.ChangeStatus(DisputeStatus.Resolved);

        Assert.Equal(DisputeStatus.Resolved, dispute.Status);
        Assert.NotNull(dispute.ResolvedAt);
    }

    [Fact]
    public void ChangeStatus_Should_Throw_When_AlreadyClosed()
    {
        var dispute = CreateDispute();
        dispute.ChangeStatus(DisputeStatus.Rejected);

        Assert.Throws<InvalidOperationException>(() =>
            dispute.ChangeStatus(DisputeStatus.InReview));
    }

    private static Domain.Dispute CreateDispute()
    {
        return Domain.Dispute.Open(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DisputeReason("Test", "Test"),
            "Initial message");
    }
}
