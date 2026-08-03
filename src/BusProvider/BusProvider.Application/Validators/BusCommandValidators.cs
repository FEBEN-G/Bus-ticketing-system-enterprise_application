using BusProvider.Application.Commands.Buses;
using FluentValidation;

namespace BusProvider.Application.Validators;

public sealed class CreateBusCommandValidator : AbstractValidator<CreateBusCommand>
{
    public CreateBusCommandValidator()
    {
        RuleFor(c => c.ProviderId).NotEmpty();
        RuleFor(c => c.BusNumber).NotEmpty().MaximumLength(32);
        RuleFor(c => c.BusType).NotEmpty().MaximumLength(64);
        RuleFor(c => c.SeatCapacity).GreaterThan(0);
    }
}

public sealed class UpdateBusCommandValidator : AbstractValidator<UpdateBusCommand>
{
    public UpdateBusCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.BusNumber).NotEmpty().MaximumLength(32);
        RuleFor(c => c.BusType).NotEmpty().MaximumLength(64);
        RuleFor(c => c.SeatCapacity).GreaterThan(0);
    }
}
