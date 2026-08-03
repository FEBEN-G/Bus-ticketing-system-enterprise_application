using BusProvider.Application.Commands.Routes;
using FluentValidation;

namespace BusProvider.Application.Validators;

public sealed class CreateRouteCommandValidator : AbstractValidator<CreateRouteCommand>
{
    public CreateRouteCommandValidator()
    {
        RuleFor(c => c.BusId).NotEmpty();
        RuleFor(c => c.Start).NotEmpty().MaximumLength(200);
        RuleFor(c => c.End).NotEmpty().MaximumLength(200);
        RuleFor(c => c.DistanceKm).GreaterThan(0);
    }
}

public sealed class UpdateRouteCommandValidator : AbstractValidator<UpdateRouteCommand>
{
    public UpdateRouteCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Start).NotEmpty().MaximumLength(200);
        RuleFor(c => c.End).NotEmpty().MaximumLength(200);
        RuleFor(c => c.DistanceKm).GreaterThan(0);
    }
}
