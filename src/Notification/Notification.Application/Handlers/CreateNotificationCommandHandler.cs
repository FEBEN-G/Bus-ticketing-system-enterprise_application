using MediatR;
using Notification.Domain;
using Notification.Domain.Entities;

namespace Notification.Application.Handlers;

public sealed class CreateNotificationCommandHandler : IRequestHandler<Commands.CreateNotificationCommand, Guid>
{
    private readonly INotificationRepository _repository;

    public CreateNotificationCommandHandler(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(Commands.CreateNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = new NotificationEntity
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Message = request.Message,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await _repository.AddAsync(notification);

        return notification.Id;
    }
}
