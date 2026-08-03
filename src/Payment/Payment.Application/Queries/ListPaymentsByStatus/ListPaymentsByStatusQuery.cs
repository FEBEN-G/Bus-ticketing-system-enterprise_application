using MediatR;
using Payment.Application.DTOs;

namespace Payment.Application.Queries.ListPaymentsByStatus;

public sealed record ListPaymentsByStatusQuery(string Status) : IRequest<IReadOnlyList<PaymentDto>>;
