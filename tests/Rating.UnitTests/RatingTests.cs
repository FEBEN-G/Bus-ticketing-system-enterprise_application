using Rating.Domain.Aggregates;
using Rating.Domain.ValueObjects;
using Xunit;

namespace Rating.UnitTests;

public class RatingTests
{
    [Fact]
    public void Constructor_ShouldCreateRating_WhenValid()
    {
        var id = Guid.NewGuid();
        var tripId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var targetId = Guid.NewGuid();
        var stars = new Score(5);
        var comment = "Excellent!";

        var rating = new Rating.Domain.Aggregates.Rating(id, tripId, userId, targetId, stars, comment);

        Assert.Equal(id, rating.Id);
        Assert.Equal(tripId, rating.TripId);
        Assert.Equal(stars, rating.Stars);
        Assert.Equal(comment, rating.Comment);
    }

    [Fact]
    public void Constructor_ShouldThrowException_WhenTripIdIsEmpty()
    {
        Assert.Throws<InvalidOperationException>(() => new Rating.Domain.Aggregates.Rating(
            Guid.NewGuid(),
            Guid.Empty,
            Guid.NewGuid(),
            Guid.NewGuid(),
            new Score(5),
            "Comment"));
    }

    [Fact]
    public void Constructor_ShouldThrowException_WhenUserIdIsEmpty()
    {
        Assert.Throws<InvalidOperationException>(() => new Rating.Domain.Aggregates.Rating(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.Empty,
            Guid.NewGuid(),
            new Score(5),
            "Comment"));
    }

    [Fact]
    public void Score_ShouldRejectOutOfRangeValues()
    {
        Assert.ThrowsAny<Exception>(() => new Score(0));
        Assert.ThrowsAny<Exception>(() => new Score(6));
    }

    [Fact]
    public void Score_ShouldAcceptBoundaryValues()
    {
        Assert.Equal(1, new Score(1).Value);
        Assert.Equal(5, new Score(5).Value);
    }
}
