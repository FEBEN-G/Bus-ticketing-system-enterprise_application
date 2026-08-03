using MediatR;

namespace Payment.Application.Commands.FailPayment;

public record FailPaymentCommand(Guid PaymentId, string? Reason = null) : IRequest<bool>;
