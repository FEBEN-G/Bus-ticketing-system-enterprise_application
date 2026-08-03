using BusProvider.Application.Commands.BusProviders;
using FluentValidation;

namespace BusProvider.Application.Validators;

public sealed class RegisterBusProviderCommandValidator : AbstractValidator<RegisterBusProviderCommand>
{
    public RegisterBusProviderCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(c => c.PhoneNumber).NotEmpty().MaximumLength(50);
        RuleFor(c => c.Address).NotEmpty().MaximumLength(500);
    }
}

public sealed class UpdateBusProviderCommandValidator : AbstractValidator<UpdateBusProviderCommand>
{
    public UpdateBusProviderCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(c => c.PhoneNumber).NotEmpty().MaximumLength(50);
        RuleFor(c => c.Address).NotEmpty().MaximumLength(500);
    }
}
