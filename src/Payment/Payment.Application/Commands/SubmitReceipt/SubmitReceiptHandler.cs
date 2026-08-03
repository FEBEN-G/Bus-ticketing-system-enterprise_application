using MediatR;
using Payment.Application.Abstractions;
using Payment.Application.DTOs;
using Payment.Application.Mapping;
using Payment.Domain.Repositories;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Commands.SubmitReceipt;

public sealed class SubmitReceiptHandler : IRequestHandler<SubmitReceiptCommand, PaymentDto>
{
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/jpg",
        "image/png",
        "image/webp",
        "application/pdf"
    };

    private readonly IPaymentRepository _repository;
    private readonly IReceiptStorage _storage;

    public SubmitReceiptHandler(IPaymentRepository repository, IReceiptStorage storage)
    {
        _repository = repository;
        _storage = storage;
    }

    public async Task<PaymentDto> Handle(SubmitReceiptCommand request, CancellationToken cancellationToken)
    {
        var payment = await _repository.GetByIdAsync(request.PaymentId)
            ?? throw new KeyNotFoundException("Payment not found.");

        if (!string.IsNullOrWhiteSpace(request.PayerAccount) || !string.IsNullOrWhiteSpace(request.Method))
        {
            var method = ParseMethod(request.Method);
            payment.SetPayerDetails(method, request.PayerAccount ?? payment.PayerAccount ?? string.Empty, request.PayerName);
        }

        var contentType = string.IsNullOrWhiteSpace(request.ContentType)
            ? "application/octet-stream"
            : request.ContentType;

        if (!AllowedTypes.Contains(contentType))
        {
            throw new ArgumentException("Receipt must be a JPG, PNG, WebP image or a PDF.");
        }

        if (request.Content.CanSeek)
        {
            var length = request.Content.Length;
            if (length <= 0) throw new ArgumentException("Receipt file is empty.");
            if (length > 5 * 1024 * 1024) throw new ArgumentException("Receipt must be 5 MB or smaller.");
        }

        var path = await _storage.SaveAsync(
            payment.Id,
            request.Content,
            contentType,
            request.FileName,
            cancellationToken);

        payment.SubmitReceipt(path, contentType);
        await _repository.SaveChangesAsync();

        return PaymentMapping.ToDto(payment);
    }

    private static PaymentMethod ParseMethod(string? method)
    {
        if (string.IsNullOrWhiteSpace(method))
        {
            throw new ArgumentException("Choose Bank transfer or Telebirr.");
        }

        return method.Trim().ToLowerInvariant() switch
        {
            "telebirr" or "mobilemoney" or "mobile_money" or "mobile-money" => PaymentMethod.MobileMoney,
            "bank" or "banktransfer" or "bank_transfer" or "bank-transfer" => PaymentMethod.BankTransfer,
            _ => throw new ArgumentException("Choose Bank transfer or Telebirr.")
        };
    }
}
