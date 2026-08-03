using FluentValidation;

namespace Dispute.Application.Validators;

public sealed class OpenDisputeCommandValidator : AbstractValidator<OpenDisputeCommand>
{
    public OpenDisputeCommandValidator()
    {
        RuleFor(c => c.BookingId).NotEmpty();
        RuleFor(c => c.PassengerId).NotEmpty();
        RuleFor(c => c.ReasonCode).NotEmpty().MaximumLength(50);
        RuleFor(c => c.Description).NotEmpty().MaximumLength(1000);
        RuleFor(c => c.InitialMessage).NotEmpty().MaximumLength(2000);
    }
}

public sealed class AddDisputeMessageCommandValidator : AbstractValidator<AddDisputeMessageCommand>
{
    public AddDisputeMessageCommandValidator()
    {
        RuleFor(c => c.DisputeId).NotEmpty();
        RuleFor(c => c.SenderRole).NotEmpty().MaximumLength(50);
        RuleFor(c => c.MessageText).NotEmpty().MaximumLength(2000);
    }
}

public sealed class ChangeDisputeStatusCommandValidator : AbstractValidator<ChangeDisputeStatusCommand>
{
    public ChangeDisputeStatusCommandValidator()
    {
        RuleFor(c => c.DisputeId).NotEmpty();
        RuleFor(c => c.Status).NotEmpty();
    }
}
