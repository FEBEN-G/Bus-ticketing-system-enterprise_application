using FluentValidation;
using Rating.Application.Commands.CreateRating;

namespace Rating.Application.Validators;

public sealed class CreateRatingCommandValidator : AbstractValidator<CreateRatingCommand>
{
    public CreateRatingCommandValidator()
    {
        RuleFor(c => c.TripId).NotEmpty();
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.TargetId).NotEmpty();
        RuleFor(c => c.Stars).InclusiveBetween(1, 5);
        RuleFor(c => c.Comment).MaximumLength(500).When(c => c.Comment is not null);
    }
}
