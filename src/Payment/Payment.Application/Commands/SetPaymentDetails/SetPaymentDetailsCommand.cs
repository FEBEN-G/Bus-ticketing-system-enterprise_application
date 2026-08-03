using MediatR;
using Payment.Application.DTOs;

namespace Payment.Application.Commands.SetPaymentDetails;

public sealed record SetPaymentDetailsCommand(
    Guid PaymentId,
    string Method,
    string PayerAccount,
    string? PayerName) : IRequest<PaymentDto>;
