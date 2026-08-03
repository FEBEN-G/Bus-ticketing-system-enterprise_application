using MediatR;
using Payment.Application.DTOs;
using Payment.Application.Mapping;
using Payment.Domain.Repositories;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Commands.SetPaymentDetails;

public sealed class SetPaymentDetailsHandler : IRequestHandler<SetPaymentDetailsCommand, PaymentDto>
{
    private readonly IPaymentRepository _repository;

    public SetPaymentDetailsHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentDto> Handle(SetPaymentDetailsCommand request, CancellationToken cancellationToken)
    {
        var payment = await _repository.GetByIdAsync(request.PaymentId)
            ?? throw new KeyNotFoundException("Payment not found.");

        var method = ParseMethod(request.Method);
        payment.SetPayerDetails(method, request.PayerAccount, request.PayerName);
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
