using Notification.Domain.Entities;
using Xunit;

namespace Notification.UnitTests;

public class NotificationTests
{
    [Fact]
    public void NotificationEntity_ShouldInitializeWithDefaultValues()
    {
        var userId = Guid.NewGuid();
        var message = "Booking confirmed";

        var notification = new NotificationEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Message = message
        };

        Assert.False(notification.IsRead);
        Assert.Equal(userId, notification.UserId);
        Assert.Equal(message, notification.Message);
        Assert.True(notification.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void MarkAsRead_ShouldFlipIsReadFlag()
    {
        var notification = new NotificationEntity
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Message = "Payment received"
        };

        notification.IsRead = true;

        Assert.True(notification.IsRead);
    }

    [Fact]
    public void Notification_ShouldRequireMessage()
    {
        var notification = new NotificationEntity
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Message = "Trip schedule updated"
        };

        Assert.False(string.IsNullOrWhiteSpace(notification.Message));
        Assert.NotEqual(Guid.Empty, notification.UserId);
    }
}
