using MediatR;
using Payment.Application.DTOs;
using Payment.Application.Mapping;
using Payment.Domain.Repositories;

namespace Payment.Application.Queries.GetPaymentByBookingId;

public sealed class GetPaymentByBookingIdHandler
    : IRequestHandler<GetPaymentByBookingIdQuery, PaymentDto?>
{
    private readonly IPaymentRepository _repository;

    public GetPaymentByBookingIdHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentDto?> Handle(
        GetPaymentByBookingIdQuery request,
        CancellationToken cancellationToken)
    {
        var payment = await _repository.GetByBookingIdAsync(request.BookingId);
        return payment is null ? null : PaymentMapping.ToDto(payment);
    }
}
