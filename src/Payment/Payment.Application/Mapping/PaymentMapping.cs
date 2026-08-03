using Payment.Application.DTOs;
using Payment.Domain.Entities;

namespace Payment.Application.Mapping;

internal static class PaymentMapping
{
    public static PaymentDto ToDto(PaymentEntity payment) => new()
    {
        Id = payment.Id,
        BookingId = payment.BookingId,
        Amount = payment.Amount.Amount,
        Currency = payment.Amount.Currency,
        Status = payment.Status,
        Method = payment.Method.ToString(),
        PayerAccount = payment.PayerAccount,
        PayerName = payment.PayerName,
        HasReceipt = payment.HasReceipt,
        ReceiptUploadedAtUtc = payment.ReceiptUploadedAtUtc,
        CreatedAt = payment.CreatedAt
    };
}
