using Trip.Domain.Aggregates;
using Trip.Domain.Enums;
using Trip.Domain.Events;
using Trip.Domain.ValueObjects;
using Xunit;

namespace Trip.UnitTests;

public class TripTests
{
    [Fact]
    public void Constructor_ShouldCreateTrip_WhenValid()
    {
        var trip = CreateScheduledTrip(seatCapacity: 40);

        Assert.Equal(TripStatus.Scheduled, trip.Status);
        Assert.Equal(40, trip.Seats.Count);
    }

    [Fact]
    public void Constructor_ShouldThrowException_WhenArrivalIsBeforeDeparture()
    {
        var departure = new TravelDateTime(
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            TimeOnly.FromTimeSpan(TimeSpan.FromHours(14)));
        var arrival = new TravelDateTime(
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            TimeOnly.FromTimeSpan(TimeSpan.FromHours(10)));

        Assert.ThrowsAny<Exception>(() => new Trip.Domain.Aggregates.Trip(
            Guid.NewGuid(),
            departure,
            arrival,
            Guid.NewGuid(),
            Guid.NewGuid(),
            40,
            new TripPrice(150)));
    }

    [Fact]
    public void Complete_ShouldSetStatusToCompleted_AndRaiseDomainEvent()
    {
        var trip = CreateScheduledTrip();

        trip.Complete();

        Assert.Equal(TripStatus.Completed, trip.Status);
        Assert.Contains(trip.GetDomainEvents(), e => e is TripCompleted);
    }

    [Fact]
    public void Cancel_ShouldSetStatusToCancelled_AndRaiseDomainEvent()
    {
        var trip = CreateScheduledTrip();

        trip.Cancel();

        Assert.Equal(TripStatus.Cancelled, trip.Status);
        Assert.Contains(trip.GetDomainEvents(), e => e is TripCancelled);
    }

    [Fact]
    public void ReserveSeat_ShouldMarkSeatUnavailable()
    {
        var trip = CreateScheduledTrip(seatCapacity: 2);
        var seat = trip.Seats.First();

        trip.ReserveSeat(seat.SeatNumber);

        Assert.False(seat.IsAvailable);
        Assert.Contains(trip.GetDomainEvents(), e => e is TripSeatReserved);
    }

    private static Trip.Domain.Aggregates.Trip CreateScheduledTrip(int seatCapacity = 40)
    {
        return new Trip.Domain.Aggregates.Trip(
            Guid.NewGuid(),
            new TravelDateTime(
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                TimeOnly.FromTimeSpan(TimeSpan.FromHours(10))),
            new TravelDateTime(
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                TimeOnly.FromTimeSpan(TimeSpan.FromHours(14))),
            Guid.NewGuid(),
            Guid.NewGuid(),
            seatCapacity,
            new TripPrice(150));
    }
}
