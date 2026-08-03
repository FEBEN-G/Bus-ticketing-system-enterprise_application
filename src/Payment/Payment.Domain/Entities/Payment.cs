using Payment.Domain.ValueObjects;
using Payment.Domain.Events;

namespace Payment.Domain.Entities;

public class PaymentEntity : IHasDomainEvents
{
    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }
    public Money Amount { get; private set; }
    public PaymentMethod Method { get; private set; }
    /// <summary>Pending → UnderReview → Confirmed | Failed</summary>
    public string Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string? ReceiptPath { get; private set; }
    public string? ReceiptContentType { get; private set; }
    public DateTime? ReceiptUploadedAtUtc { get; private set; }
    /// <summary>Bank account or Telebirr number the passenger used.</summary>
    public string? PayerAccount { get; private set; }
    public string? PayerName { get; private set; }

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> GetDomainEvents() => _domainEvents.ToList();
    public void ClearDomainEvents() => _domainEvents.Clear();

    private PaymentEntity() { }

    public PaymentEntity(Guid bookingId, Money amount, PaymentMethod method)
    {
        Id = Guid.NewGuid();
        BookingId = bookingId;
        Amount = amount;
        Method = method;
        Status = "Pending";
        CreatedAt = DateTime.UtcNow;
    }

    public bool HasReceipt => !string.IsNullOrWhiteSpace(ReceiptPath);
    public bool HasPayerDetails => !string.IsNullOrWhiteSpace(PayerAccount);

    public void SetPayerDetails(PaymentMethod method, string payerAccount, string? payerName)
    {
        if (Status is "Confirmed")
        {
            throw new InvalidOperationException("Cannot change details on a confirmed payment.");
        }

        if (method is not (PaymentMethod.MobileMoney or PaymentMethod.BankTransfer))
        {
            throw new ArgumentException("Choose Bank transfer or Telebirr.", nameof(method));
        }

        if (string.IsNullOrWhiteSpace(payerAccount))
        {
            throw new ArgumentException("Enter the bank account or Telebirr number used.", nameof(payerAccount));
        }

        var account = payerAccount.Trim();
        if (account.Length is < 5 or > 80)
        {
            throw new ArgumentException("Account / Telebirr number looks invalid.", nameof(payerAccount));
        }

        Method = method;
        PayerAccount = account;
        PayerName = string.IsNullOrWhiteSpace(payerName) ? null : payerName.Trim();
        if (Status == "Failed") Status = "Pending";
    }

    public void SubmitReceipt(string relativePath, string contentType)
    {
        if (Status is "Confirmed")
        {
            throw new InvalidOperationException("Cannot upload a receipt for a confirmed payment.");
        }

        if (!HasPayerDetails)
        {
            throw new InvalidOperationException("Add bank or Telebirr details before uploading a receipt.");
        }

        if (string.IsNullOrWhiteSpace(relativePath))
        {
            throw new ArgumentException("Receipt path is required.", nameof(relativePath));
        }

        ReceiptPath = relativePath;
        ReceiptContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType;
        ReceiptUploadedAtUtc = DateTime.UtcNow;
        Status = "UnderReview";
    }

    public void MarkAsSuccess()
    {
        if (Status == "Confirmed") return;
        if (Status is not ("Pending" or "UnderReview"))
        {
            throw new InvalidOperationException($"Cannot approve a payment in status {Status}.");
        }

        Status = "Confirmed";
        _domainEvents.Add(new PaymentCompleted(Id, BookingId, Amount.Amount, Amount.Currency));
    }

    public void MarkAsFailed(string reason = "Payment rejected by admin")
    {
        if (Status == "Failed") return;
        if (Status is "Confirmed")
        {
            throw new InvalidOperationException("Cannot reject a confirmed payment.");
        }

        Status = "Failed";
        _domainEvents.Add(new PaymentFailed(Id, BookingId, reason));
    }
}
