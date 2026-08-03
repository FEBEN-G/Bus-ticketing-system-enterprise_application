namespace BuildingBlocks.Infrastructure.Inbox;

/// <summary>
/// Records a processed incoming integration event per consumer so redelivered
/// messages (at-least-once semantics) are not handled twice.
/// </summary>
public sealed class InboxMessage
{
    public required string MessageId { get; init; }
    public required string Consumer { get; init; }
    public DateTime ProcessedOnUtc { get; init; }
}
