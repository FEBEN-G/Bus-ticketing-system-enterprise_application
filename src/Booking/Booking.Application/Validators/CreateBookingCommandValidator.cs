using FluentValidation;

namespace Booking.Application.Validators;

public sealed class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(c => c.PassengerId).NotEmpty();
        RuleFor(c => c.TripId).NotEmpty();
        RuleFor(c => c.TotalAmount).GreaterThan(0);
        RuleFor(c => c.Currency).NotEmpty().Length(3);
        RuleFor(c => c.TravelDate)
            .Must(date => date >= DateOnly.FromDateTime(DateTime.UtcNow.Date))
            .WithMessage("Travel date cannot be in the past.");
        RuleFor(c => c.SeatNumbers)
            .NotEmpty().WithMessage("At least one seat must be selected.")
            .Must(seats => seats.Distinct().Count() == seats.Count)
            .WithMessage("Duplicate seat numbers are not allowed.");
        RuleForEach(c => c.SeatNumbers).NotEmpty();
    }
}
