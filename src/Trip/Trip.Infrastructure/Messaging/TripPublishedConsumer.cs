using BuildingBlocks.Infrastructure.Messaging;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Trip.Application.Commands.CreateTrip;

namespace Trip.Infrastructure.Messaging;

/// <summary>
/// Turns BusProvider schedule publications into bookable trips passengers can see.
/// </summary>
internal sealed class TripPublishedConsumer : RabbitMqConsumerService
{
    public TripPublishedConsumer(
        IServiceProvider serviceProvider,
        IRabbitMqConnectionAccessor connectionAccessor,
        ILogger<TripPublishedConsumer> logger)
        : base(serviceProvider, connectionAccessor, new RabbitMqConsumerOptions
        {
            Exchange = MessagingConventions.Exchanges.BusProvider,
            Queue = "trip.busprovider-trip-published",
            RoutingKeys = [MessagingConventions.RoutingKeys.TripPublished]
        }, logger)
    {
    }

    protected override async Task HandleMessageAsync(
        string messageJson,
        IServiceProvider scopedServices,
        CancellationToken cancellationToken)
    {
        var root = JsonConvert.DeserializeObject<JObject>(messageJson)
            ?? throw new InvalidOperationException("Malformed busprovider.trip-published message payload.");

        var scheduleId = ReadGuid(root, "ScheduleId", "scheduleId");
        var busId = ReadGuid(root, "BusId", "busId");
        var routeId = ReadGuid(root, "RouteId", "routeId");
        var seats = ReadInt(root, "SeatsAvailable", "seatsAvailable") ?? 40;

        if (scheduleId == Guid.Empty || busId == Guid.Empty || routeId == Guid.Empty)
        {
            throw new InvalidOperationException("Malformed busprovider.trip-published message payload.");
        }

        var tripDate = ParseDateOnly(root["TripDate"] ?? root["tripDate"])
            ?? throw new InvalidOperationException("TripPublished message has invalid TripDate.");
        var departure = ParseTimeOnly(root["Departure"] ?? root["departure"])
            ?? throw new InvalidOperationException("TripPublished message has invalid Departure.");
        var arrival = ParseTimeOnly(root["Arrival"] ?? root["arrival"])
            ?? throw new InvalidOperationException("TripPublished message has invalid Arrival.");

        var arrivalDate = arrival > departure ? tripDate : tripDate.AddDays(1);
        if (seats < 1) seats = 40;

        var configuration = scopedServices.GetRequiredService<IConfiguration>();
        var defaultPrice = configuration.GetValue("TripDefaults:Price", 25.50m);

        var sender = scopedServices.GetRequiredService<ISender>();
        await sender.Send(
            new CreateTripFromScheduleCommand(
                scheduleId,
                busId,
                routeId,
                tripDate,
                departure,
                arrivalDate,
                arrival,
                seats,
                defaultPrice),
            cancellationToken);
    }

    private static Guid ReadGuid(JObject root, params string[] names)
    {
        foreach (var name in names)
        {
            var token = root[name];
            if (token is null || token.Type == JTokenType.Null) continue;
            if (Guid.TryParse(token.ToString(), out var id)) return id;
        }

        return Guid.Empty;
    }

    private static int? ReadInt(JObject root, params string[] names)
    {
        foreach (var name in names)
        {
            var token = root[name];
            if (token is null || token.Type == JTokenType.Null) continue;
            if (int.TryParse(token.ToString(), out var value)) return value;
        }

        return null;
    }

    private static DateOnly? ParseDateOnly(JToken? token)
    {
        if (token is null || token.Type == JTokenType.Null) return null;

        if (token.Type == JTokenType.String &&
            DateOnly.TryParse(token.ToString(), out var fromString))
        {
            return fromString;
        }

        if (token.Type == JTokenType.Date)
        {
            return DateOnly.FromDateTime(token.ToObject<DateTime>());
        }

        if (token is JObject obj)
        {
            var year = obj.Value<int?>("Year") ?? obj.Value<int?>("year");
            var month = obj.Value<int?>("Month") ?? obj.Value<int?>("month");
            var day = obj.Value<int?>("Day") ?? obj.Value<int?>("day");
            if (year is int y && month is int m && day is int d)
            {
                return new DateOnly(y, m, d);
            }
        }

        return null;
    }

    private static TimeOnly? ParseTimeOnly(JToken? token)
    {
        if (token is null || token.Type == JTokenType.Null) return null;

        if (token.Type == JTokenType.String &&
            TimeOnly.TryParse(token.ToString(), out var fromString))
        {
            return fromString;
        }

        if (token is JObject obj)
        {
            var hour = obj.Value<int?>("Hour") ?? obj.Value<int?>("hour");
            var minute = obj.Value<int?>("Minute") ?? obj.Value<int?>("minute");
            var second = obj.Value<int?>("Second") ?? obj.Value<int?>("second") ?? 0;
            if (hour is int h && minute is int m)
            {
                return new TimeOnly(h, m, second);
            }
        }

        return null;
    }
}
