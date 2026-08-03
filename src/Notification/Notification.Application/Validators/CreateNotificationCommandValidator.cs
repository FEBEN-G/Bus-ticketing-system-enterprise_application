using FluentValidation;
using Notification.Application.Commands;

namespace Notification.Application.Validators;

public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.Message).NotEmpty().MaximumLength(2000);
    }
}
