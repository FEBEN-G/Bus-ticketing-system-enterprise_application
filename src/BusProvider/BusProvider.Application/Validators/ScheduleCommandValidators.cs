using BusProvider.Application.Commands.Schedules;
using FluentValidation;

namespace BusProvider.Application.Validators;

public sealed class CreateScheduleCommandValidator : AbstractValidator<CreateScheduleCommand>
{
    public CreateScheduleCommandValidator()
    {
        RuleFor(c => c.BusId).NotEmpty();
        RuleFor(c => c.RouteId).NotEmpty();
        RuleFor(c => c.TripDate).NotEmpty();
        RuleFor(c => c.SeatsAvailable).GreaterThan(0);
    }
}

public sealed class UpdateScheduleCommandValidator : AbstractValidator<UpdateScheduleCommand>
{
    public UpdateScheduleCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.TripDate).NotEmpty();
        RuleFor(c => c.SeatsAvailable).GreaterThan(0);
    }
}
