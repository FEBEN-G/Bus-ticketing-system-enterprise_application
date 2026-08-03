using MediatR;
using Payment.Application.DTOs;

namespace Payment.Application.Commands.SubmitReceipt;

public sealed record SubmitReceiptCommand(
    Guid PaymentId,
    Stream Content,
    string ContentType,
    string? FileName,
    string? Method = null,
    string? PayerAccount = null,
    string? PayerName = null) : IRequest<PaymentDto>;
