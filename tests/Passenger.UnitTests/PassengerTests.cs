using Passenger.Domain.Aggregates;
using Passenger.Domain.Entities;
using Passenger.Domain.Exceptions;
using Passenger.Domain.ValueObjects;
using Xunit;

namespace Passenger.UnitTests;

public class PassengerTests
{
    [Fact]
    public void Register_ShouldCreatePassenger_WhenValid()
    {
        var id = PassengerId.New();
        var name = Name.Create("John", "Doe");
        var email = Email.Create("john.doe@example.com");
        var phoneNumber = PhoneNumber.Create("+1", "555123456");
        var utcNow = DateTime.UtcNow;

        var passenger = Passenger.Domain.Aggregates.Passenger.Register(
            id, name, email, phoneNumber, true, utcNow);

        Assert.Equal(id, passenger.Id);
        Assert.Equal(name, passenger.Name);
        Assert.Equal(email, passenger.Email);
        Assert.Equal(phoneNumber, passenger.PhoneNumber);
        Assert.Single(passenger.GetDomainEvents());
    }

    [Fact]
    public void Email_Create_ShouldRejectInvalidEmail()
    {
        Assert.ThrowsAny<Exception>(() => Email.Create("not-an-email"));
    }

    [Fact]
    public void SoftDelete_ShouldPreventFurtherUpdates()
    {
        var passenger = CreatePassenger();
        passenger.SoftDelete(DateTime.UtcNow);

        Assert.Throws<PassengerDeletedException>(() =>
            passenger.UpdateProfile(
                Name.Create("Jane", "Doe"),
                Email.Create("jane@example.com"),
                PhoneNumber.Create("+1", "555999999"),
                emailIsUniqueIfChanged: true,
                DateTime.UtcNow));
    }

    [Fact]
    public void Suspend_ShouldMarkPassengerSuspended()
    {
        var passenger = CreatePassenger();
        passenger.Suspend(DateTime.UtcNow);

        Assert.Equal(PassengerStatus.Suspended, passenger.Status);
    }

    private static Passenger.Domain.Aggregates.Passenger CreatePassenger()
    {
        return Passenger.Domain.Aggregates.Passenger.Register(
            PassengerId.New(),
            Name.Create("John", "Doe"),
            Email.Create("john.doe@example.com"),
            PhoneNumber.Create("+1", "555123456"),
            true,
            DateTime.UtcNow);
    }
}
