using MediatR;
using Payment.Application.DTOs;
using Payment.Application.Mapping;
using Payment.Domain.Repositories;

namespace Payment.Application.Queries.ListPaymentsByStatus;

public sealed class ListPaymentsByStatusHandler
    : IRequestHandler<ListPaymentsByStatusQuery, IReadOnlyList<PaymentDto>>
{
    private readonly IPaymentRepository _repository;

    public ListPaymentsByStatusHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<PaymentDto>> Handle(
        ListPaymentsByStatusQuery request,
        CancellationToken cancellationToken)
    {
        var items = await _repository.ListByStatusAsync(request.Status);
        return items.Select(PaymentMapping.ToDto).ToList();
    }
}
