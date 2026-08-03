using MediatR;
using Payment.Application.DTOs;
using Payment.Application.Mapping;
using Payment.Domain.Repositories;

namespace Payment.Application.Queries.GetPaymentById;

public class GetPaymentByIdHandler
    : IRequestHandler<GetPaymentByIdQuery, PaymentDto?>
{
    private readonly IPaymentRepository _repository;

    public GetPaymentByIdHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentDto?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        var payment = await _repository.GetByIdAsync(request.PaymentId);
        return payment is null ? null : PaymentMapping.ToDto(payment);
    }
}
