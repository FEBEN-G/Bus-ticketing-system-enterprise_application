using MediatR;
using Payment.Application.DTOs;
using Payment.Application.Mapping;
using Payment.Domain.Repositories;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Commands.CreatePayment;

public class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, PaymentDto>
{
    private readonly IPaymentRepository _repository;

    public CreatePaymentHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByBookingIdAsync(request.BookingId);
        if (existing is not null)
        {
            return PaymentMapping.ToDto(existing);
        }

        var money = new Money(request.Amount, request.Currency);
        // Default until passenger chooses Bank / Telebirr on the payment page.
        var payment = new PaymentEntity(request.BookingId, money, PaymentMethod.MobileMoney);

        await _repository.AddAsync(payment);
        await _repository.SaveChangesAsync();

        return PaymentMapping.ToDto(payment);
    }
}
