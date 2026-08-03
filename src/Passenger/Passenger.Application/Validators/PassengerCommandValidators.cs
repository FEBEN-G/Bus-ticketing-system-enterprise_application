using FluentValidation;
using Passenger.Application.Commands.RegisterPassenger;
using Passenger.Application.Commands.UpdatePassenger;
using Passenger.Application.Commands.DeletePassenger;

namespace Passenger.Application.Validators;

public sealed class RegisterPassengerCommandValidator : AbstractValidator<RegisterPassengerCommand>
{
    public RegisterPassengerCommandValidator()
    {
        RuleFor(c => c.PassengerId).NotNull();
        RuleFor(c => c.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(c => c.LastName).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.CountryCode).NotEmpty().MaximumLength(5);
        RuleFor(c => c.PhoneNumber).NotEmpty().MaximumLength(20);
    }
}

public sealed class UpdatePassengerCommandValidator : AbstractValidator<UpdatePassengerCommand>
{
    public UpdatePassengerCommandValidator()
    {
        RuleFor(c => c.PassengerId).NotNull();
        RuleFor(c => c.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(c => c.LastName).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.CountryCode).NotEmpty().MaximumLength(5);
        RuleFor(c => c.PhoneNumber).NotEmpty().MaximumLength(20);
    }
}

public sealed class DeletePassengerCommandValidator : AbstractValidator<DeletePassengerCommand>
{
    public DeletePassengerCommandValidator()
    {
        RuleFor(c => c.PassengerId).NotNull();
    }
}
