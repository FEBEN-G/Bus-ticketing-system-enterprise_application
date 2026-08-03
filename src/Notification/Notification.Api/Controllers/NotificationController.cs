using BuildingBlocks.Web.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notification.Application.Commands;
using Notification.Domain;

namespace Notification.Api.Controllers;

[ApiController]
[Route("notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly INotificationRepository _repository;

    public NotificationsController(ISender sender, INotificationRepository repository)
    {
        _sender = sender;
        _repository = repository;
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    public async Task<IActionResult> Create([FromBody] CreateNotificationCommand command)
    {
        var id = await _sender.Send(command);
        return Ok(new { NotificationId = id });
    }

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    public async Task<IActionResult> GetAll()
    {
        var notifications = await _repository.GetAllAsync();
        return Ok(notifications);
    }

    [HttpGet("user/{userId:guid}")]
    [Authorize(Policy = AuthorizationPolicies.PassengerAccess)]
    public async Task<IActionResult> GetForUser(Guid userId)
    {
        var notifications = (await _repository.GetAllAsync())
            .Where(n => n.UserId == userId)
            .ToList();
        return Ok(notifications);
    }
}
