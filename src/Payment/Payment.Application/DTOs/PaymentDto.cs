namespace Payment.Application.DTOs;

public class PaymentDto
{
    public Guid? Id { get; set; }
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string? Status { get; set; }
    public string? Method { get; set; }
    public string? PayerAccount { get; set; }
    public string? PayerName { get; set; }
    public bool HasReceipt { get; set; }
    public DateTime? ReceiptUploadedAtUtc { get; set; }
    public DateTime CreatedAt { get; set; }
}
