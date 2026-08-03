using MediatR;
using Payment.Application.DTOs;

namespace Payment.Application.Queries.GetPaymentByBookingId;

public sealed record GetPaymentByBookingIdQuery(Guid BookingId) : IRequest<PaymentDto?>;
