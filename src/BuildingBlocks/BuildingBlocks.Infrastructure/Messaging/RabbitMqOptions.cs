namespace BuildingBlocks.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    /// <summary>Enable for CloudAMQP / managed brokers (typically port 5671).</summary>
    public bool UseSsl { get; set; }
    public string? VirtualHost { get; set; }
}
