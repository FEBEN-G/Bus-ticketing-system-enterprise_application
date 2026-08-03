using FluentValidation;
using Trip.Application.Commands.CreateTrip;
using Trip.Application.Commands.UpdateTrip;
using Trip.Application.Commands.ReserveSeat;
using Trip.Application.Commands.CancelTrip;
using Trip.Application.Commands.CompleteTrip;

namespace Trip.Application.Validators;

public sealed class CreateTripCommandValidator : AbstractValidator<CreateTripCommand>
{
    public CreateTripCommandValidator()
    {
        RuleFor(c => c.TripId).NotEmpty();
        RuleFor(c => c.BusId).NotEmpty();
        RuleFor(c => c.RouteId).NotEmpty();
        RuleFor(c => c.DepartureTime).NotNull();
        RuleFor(c => c.ArrivalTime).NotNull();
        RuleFor(c => c.Price).NotNull();
        RuleFor(c => c.Price.Amount).GreaterThan(0).When(c => c.Price is not null);
    }
}

public sealed class UpdateTripCommandValidator : AbstractValidator<UpdateTripCommand>
{
    public UpdateTripCommandValidator()
    {
        RuleFor(c => c.TripId).NotEmpty();
        RuleFor(c => c.NewDepartureTime).NotNull();
        RuleFor(c => c.NewArrivalTime).NotNull();
        RuleFor(c => c.NewPrice).NotNull();
        RuleFor(c => c.NewPrice.Amount).GreaterThan(0).When(c => c.NewPrice is not null);
    }
}

public sealed class ReserveSeatCommandValidator : AbstractValidator<ReserveSeatCommand>
{
    public ReserveSeatCommandValidator()
    {
        RuleFor(c => c.TripId).NotEmpty();
        RuleFor(c => c.SeatNumber).NotNull();
    }
}

public sealed class CancelTripCommandValidator : AbstractValidator<CancelTripCommand>
{
    public CancelTripCommandValidator()
    {
        RuleFor(c => c.TripId).NotEmpty();
    }
}

public sealed class CompleteTripCommandValidator : AbstractValidator<CompleteTripCommand>
{
    public CompleteTripCommandValidator()
    {
        RuleFor(c => c.TripId).NotEmpty();
    }
}
