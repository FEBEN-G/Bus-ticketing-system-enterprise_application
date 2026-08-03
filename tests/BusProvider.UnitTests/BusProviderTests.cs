using BusProvider.Domain.Aggregates;
using Xunit;

namespace BusProvider.UnitTests;

public class BusProviderTests
{
    [Fact]
    public void Create_ShouldCreateBusAggregate_WhenValid()
    {
        var providerId = Guid.NewGuid();
        var bus = BusAggregate.Create(providerId, "BUS-123", "Luxury", 50);

        Assert.Equal(providerId, bus.ProviderId);
        Assert.Equal("BUS-123", bus.BusNumber.Value);
        Assert.Equal("Luxury", bus.BusType.Value);
        Assert.Equal(50, bus.SeatCapacity.Value);
    }

    [Fact]
    public void Create_ShouldThrowException_WhenProviderIdIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => BusAggregate.Create(
            Guid.Empty,
            "BUS-123",
            "Luxury",
            50));
    }

    [Fact]
    public void Register_ShouldCreateProvider_WhenValid()
    {
        var provider = BusProviderAggregate.Register(
            "Sky Bus",
            "ops@skybus.example",
            "0911223344",
            "Addis Ababa");

        Assert.Equal("Sky Bus", provider.Name);
        Assert.Equal("ops@skybus.example", provider.Email.Value);
        Assert.NotEqual(Guid.Empty, provider.Id);
        Assert.NotEmpty(provider.GetDomainEvents());
    }

    [Fact]
    public void Register_ShouldRejectEmptyName()
    {
        Assert.Throws<ArgumentException>(() =>
            BusProviderAggregate.Register("", "ops@skybus.example", "0911223344", "Addis Ababa"));
    }

    [Fact]
    public void Route_Create_ShouldSetEndpoints()
    {
        var busId = Guid.NewGuid();
        var route = RouteAggregate.Create(busId, "Addis", "Bahir Dar", 560);

        Assert.Equal("Addis", route.Start.Value);
        Assert.Equal("Bahir Dar", route.End.Value);
        Assert.Equal(560, route.Distance.Kilometers);
    }
}
